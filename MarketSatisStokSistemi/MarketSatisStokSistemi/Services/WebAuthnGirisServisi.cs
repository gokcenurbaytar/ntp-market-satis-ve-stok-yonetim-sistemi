using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using MarketSatisStokSistemi.Models;

namespace MarketSatisStokSistemi.Services
{
    public class BiyometrikOturumSonucu
    {
        public bool KayitMi { get; set; }
        public Kullanici Kullanici { get; set; }
        public string CihazNotu { get; set; }
    }

    public class WebAuthnGirisServisi : IDisposable
    {
        private int _port = 8765;

        private static readonly byte[] P256SpkiOnEki = new byte[]
        {
            0x30, 0x59, 0x30, 0x13, 0x06, 0x07, 0x2A, 0x86,
            0x48, 0xCE, 0x3D, 0x02, 0x01, 0x06, 0x08, 0x2A,
            0x86, 0x48, 0xCE, 0x3D, 0x03, 0x01, 0x07, 0x03,
            0x42, 0x00, 0x04
        };

        private class BekleyenOturum
        {
            public string Token { get; set; }
            public bool KayitMi { get; set; }
            public Kullanici Kullanici { get; set; }
            public string ChallengeB64u { get; set; }
            public List<string> IzinliCredentialIdler { get; set; }
            public DateTime BitisUtc { get; set; }
            public bool Tamamlandi { get; set; }
        }

        private readonly KullaniciServisi _kullaniciServisi;
        private readonly object _oturumKilidi = new object();
        private readonly object _tunelKilidi = new object();
        private readonly Dictionary<string, BekleyenOturum> _oturumlar = new Dictionary<string, BekleyenOturum>();

        private TcpListener _dinleyici;
        private Process _tunelSureci;
        private volatile bool _calisiyor;
        private string _aktifToken;

        public string PublicOrigin { get; private set; }
        public string RpId { get; private set; }
        public bool TunelHazir
        {
            get
            {
                try
                {
                    return _calisiyor
                        && _tunelSureci != null
                        && !_tunelSureci.HasExited
                        && !string.IsNullOrEmpty(PublicOrigin)
                        && !string.IsNullOrEmpty(RpId);
                }
                catch
                {
                    return false;
                }
            }
        }

        public event Action<BiyometrikOturumSonucu> OturumBasarili;

        public WebAuthnGirisServisi(KullaniciServisi kullaniciServisi)
        {
            _kullaniciServisi = kullaniciServisi;
        }

        public Task<string> TuneliBaslatAsync(bool zorlaYenile = false)
        {
            if (!zorlaYenile && TunelHazir)
                return Task.FromResult(PublicOrigin);

            Durdur();

            try
            {
                _dinleyici = new TcpListener(IPAddress.Loopback, 8765);
                _dinleyici.Start();
                _port = 8765;
            }
            catch (SocketException)
            {
                _dinleyici = new TcpListener(IPAddress.Loopback, 0);
                _dinleyici.Start();
                _port = ((IPEndPoint)_dinleyici.LocalEndpoint).Port;
            }

            _calisiyor = true;

            Task.Run(() => DinlemeDongusu());

            string sshYolu = SshYoluBul();
            TaskCompletionSource<string> urlTamamlama = new TaskCompletionSource<string>();
            Regex ansiRegex = new Regex(@"\x1B\[[0-9;]*[A-Za-z]");
            Regex urlRegex = new Regex(
                @"https://[a-zA-Z0-9-]+(?:\.[a-zA-Z0-9-]+)*\.(?:lhr\.life|lhr\.rocks|lhrtunnel\.link)",
                RegexOptions.IgnoreCase);
            Regex yedekDomainRegex = new Regex(
                @"\b([a-zA-Z0-9-]{6,}(?:\.app)?\.(?:lhr\.life|lhr\.rocks|lhrtunnel\.link))\b",
                RegexOptions.IgnoreCase);
            StringBuilder ciktiTampon = new StringBuilder();

            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = sshYolu,
                Arguments = $"-T -o BatchMode=yes -o StrictHostKeyChecking=accept-new -o ServerAliveInterval=30 -o ExitOnForwardFailure=yes -R 80:127.0.0.1:{_port} nokey@localhost.run",
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8
            };

            Process proc = new Process();
            proc.StartInfo = psi;
            proc.EnableRaisingEvents = true;

            DataReceivedEventHandler satirGeldi = (s, e) =>
            {
                if (string.IsNullOrEmpty(e.Data)) return;
                string temizSatir = ansiRegex.Replace(e.Data, "");

                lock (ciktiTampon)
                {
                    if (ciktiTampon.Length < 2000)
                        ciktiTampon.AppendLine(temizSatir);
                }

                string bulunanOrigin = null;
                Match m = urlRegex.Match(temizSatir);
                if (m.Success)
                {
                    bulunanOrigin = m.Value.TrimEnd('/').ToLowerInvariant();
                }
                else
                {
                    Match mYedek = yedekDomainRegex.Match(temizSatir);
                    if (mYedek.Success)
                        bulunanOrigin = "https://" + mYedek.Groups[1].Value.ToLowerInvariant();
                }

                if (string.IsNullOrEmpty(bulunanOrigin)) return;

                string secilenOrigin = null;
                lock (_tunelKilidi)
                {
                    if (!urlTamamlama.Task.IsCompleted)
                    {
                        Uri uri = new Uri(bulunanOrigin);
                        RpId = uri.Host.ToLowerInvariant();
                        PublicOrigin = "https://" + RpId;
                        secilenOrigin = PublicOrigin;
                    }
                }

                if (secilenOrigin != null)
                    urlTamamlama.TrySetResult(secilenOrigin);
            };

            proc.OutputDataReceived += satirGeldi;
            proc.ErrorDataReceived += satirGeldi;
            proc.Exited += (s, e) =>
            {
                if (_tunelSureci == proc)
                {
                    PublicOrigin = null;
                    RpId = null;
                }

                string detay;
                lock (ciktiTampon) { detay = ciktiTampon.ToString().Trim(); }
                urlTamamlama.TrySetException(new Exception(
                    "SSH tüneli (localhost.run) kapandı.\n" + detay));
            };

            try
            {
                proc.Start();
            }
            catch (Win32Exception)
            {
                Durdur();
                throw new Exception("Windows OpenSSH (ssh.exe) bulunamadı. Windows Ayarları → İsteğe Bağlı Özellikler altından OpenSSH İstemcisi'nin kurulu olduğunu kontrol edin.");
            }

            _tunelSureci = proc;
            proc.BeginOutputReadLine();
            proc.BeginErrorReadLine();

            return Task.Run(async () =>
            {
                Task zamanAsimi = Task.Delay(25000);
                Task biten = await Task.WhenAny(urlTamamlama.Task, zamanAsimi);
                if (biten == zamanAsimi)
                {
                    Durdur();
                    throw new TimeoutException("Tünel adresi (localhost.run) 25 saniyede alınamadı. İnternet bağlantısını veya telefon hotspot bağlantısını kontrol edin.");
                }
                return await urlTamamlama.Task;
            });
        }

        private static string SshYoluBul()
        {
            string[] adaylar = new string[]
            {
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), @"Sysnative\OpenSSH\ssh.exe"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), @"OpenSSH\ssh.exe")
            };

            foreach (string yol in adaylar)
            {
                if (File.Exists(yol))
                    return yol;
            }
            return "ssh";
        }

        public string KayitOturumuOlustur(Kullanici kullanici)
        {
            if (!TunelHazir)
                throw new InvalidOperationException("Önce 'Tüneli Başlat' butonuna basın.");

            List<BiyometrikAnahtar> mevcutAnahtarlar = _kullaniciServisi.AnahtarlariGetir(kullanici.KullaniciID, RpId);
            if (mevcutAnahtarlar.Count > 0)
                throw new InvalidOperationException(
                    "Bu hesapta mevcut tünel için zaten kayıtlı bir cihaz bulunuyor.\n" +
                    "Güvenlik gereği şifre ile ikinci bir cihaz eklenemez; doğrudan '2) Parmak İzi ile Giriş' yapabilirsiniz.");

            string token = RastgeleBase64Url(18);
            string challenge = RastgeleBase64Url(32);

            BekleyenOturum oturum = new BekleyenOturum
            {
                Token = token,
                KayitMi = true,
                Kullanici = kullanici,
                ChallengeB64u = challenge,
                IzinliCredentialIdler = new List<string>(),
                BitisUtc = DateTime.UtcNow.AddMinutes(2)
            };

            lock (_oturumKilidi)
            {
                _oturumlar.Clear();
                _oturumlar[token] = oturum;
                _aktifToken = token;
            }

            return $"{PublicOrigin}/kayit?t={token}";
        }

        public string GirisOturumuOlustur(Kullanici kullanici)
        {
            if (!TunelHazir)
                throw new InvalidOperationException("Önce 'Tüneli Başlat' butonuna basın.");

            List<BiyometrikAnahtar> anahtarlar = _kullaniciServisi.AnahtarlariGetir(kullanici.KullaniciID, RpId);
            if (anahtarlar.Count == 0)
                throw new InvalidOperationException("Bu tünel adresi için kayıtlı telefon anahtarı bulunamadı.\nÖnce şifrenizi girip '1) Cihaz / Parmak İzi Kaydet' ile telefonunuzu eşleyin.");

            List<string> izinli = new List<string>();
            foreach (BiyometrikAnahtar k in anahtarlar)
                izinli.Add(k.CredentialId);

            string token = RastgeleBase64Url(18);
            string challenge = RastgeleBase64Url(32);

            BekleyenOturum oturum = new BekleyenOturum
            {
                Token = token,
                KayitMi = false,
                Kullanici = kullanici,
                ChallengeB64u = challenge,
                IzinliCredentialIdler = izinli,
                BitisUtc = DateTime.UtcNow.AddMinutes(2)
            };

            lock (_oturumKilidi)
            {
                _oturumlar.Clear();
                _oturumlar[token] = oturum;
                _aktifToken = token;
            }

            return $"{PublicOrigin}/giris?t={token}";
        }

        public void AktifOturumuIptalEt()
        {
            lock (_oturumKilidi)
            {
                _oturumlar.Clear();
                _aktifToken = null;
            }
        }

        private void DinlemeDongusu()
        {
            while (_calisiyor)
            {
                try
                {
                    TcpClient client = _dinleyici.AcceptTcpClient();
                    Task.Run(() => IstegiIsle(client));
                }
                catch
                {
                    if (!_calisiyor) break;
                }
            }
        }

        private void IstegiIsle(TcpClient client)
        {
            using (client)
            {
                try
                {
                    client.ReceiveTimeout = 10000;
                    client.SendTimeout = 10000;
                    NetworkStream stream = client.GetStream();

                    string method;
                    string rawPath;
                    Dictionary<string, string> headers;
                    string body;
                    if (!HttpIstegiOku(stream, out method, out rawPath, out headers, out body))
                        return;

                    string path = rawPath;
                    string query = "";
                    int qIdx = rawPath.IndexOf('?');
                    if (qIdx >= 0)
                    {
                        path = rawPath.Substring(0, qIdx);
                        query = rawPath.Substring(qIdx + 1);
                    }

                    if (path == "/favicon.ico")
                    {
                        HttpYanitGonder(stream, 204, "No Content", "text/plain", "");
                        return;
                    }

                    if (method == "GET" && path == "/kayit")
                    {
                        Dictionary<string, string> qs = FormVerisiAyristir(query);
                        string token = DegerAl(qs, "t");
                        BekleyenOturum oturum = OturumGetir(token, true);
                        if (oturum == null)
                        {
                            HttpYanitGonder(stream, 400, "Bad Request", "text/html", MesajHtml("Oturum Geçersiz veya Süresi Dolmuş", "Lütfen bilgisayardan yeni bir QR kod oluşturun.", false));
                            return;
                        }
                        HttpYanitGonder(stream, 200, "OK", "text/html", WebAuthnKayitHtml(oturum));
                        return;
                    }

                    if (method == "GET" && path == "/giris")
                    {
                        Dictionary<string, string> qs = FormVerisiAyristir(query);
                        string token = DegerAl(qs, "t");
                        BekleyenOturum oturum = OturumGetir(token, false);
                        if (oturum == null)
                        {
                            HttpYanitGonder(stream, 400, "Bad Request", "text/html", MesajHtml("Oturum Geçersiz veya Süresi Dolmuş", "Lütfen bilgisayardan yeni bir QR kod oluşturun.", false));
                            return;
                        }
                        HttpYanitGonder(stream, 200, "OK", "text/html", WebAuthnGirisHtml(oturum));
                        return;
                    }

                    if (method == "POST" && path == "/api/kayit-tamamla")
                    {
                        string mesaj;
                        bool basarili = KayitIsteginiDogrula(FormVerisiAyristir(body), out mesaj);
                        HttpYanitGonder(stream, basarili ? 200 : 400, basarili ? "OK" : "Bad Request", "text/plain", (basarili ? "OK|" : "HATA|") + mesaj);
                        return;
                    }

                    if (method == "POST" && path == "/api/giris-dogrula")
                    {
                        string mesaj;
                        bool basarili = GirisIsteginiDogrula(FormVerisiAyristir(body), out mesaj);
                        HttpYanitGonder(stream, basarili ? 200 : 400, basarili ? "OK" : "Bad Request", "text/plain", (basarili ? "OK|" : "HATA|") + mesaj);
                        return;
                    }

                    HttpYanitGonder(stream, 200, "OK", "text/html", MesajHtml("Market Satış ve Stok Sistemi", "Biyometrik giriş servisi aktif. Bilgisayardaki QR kodu okutarak bağlanın.", true));
                }
                catch
                {
                }
            }
        }

        private BekleyenOturum OturumGetir(string token, bool kayitMi)
        {
            if (string.IsNullOrEmpty(token)) return null;
            lock (_oturumKilidi)
            {
                BekleyenOturum oturum;
                if (!_oturumlar.TryGetValue(token, out oturum)) return null;
                if (oturum.KayitMi != kayitMi) return null;
                if (oturum.Tamamlandi || oturum.BitisUtc < DateTime.UtcNow) return null;
                if (token != _aktifToken) return null;
                return oturum;
            }
        }

        private bool KayitIsteginiDogrula(Dictionary<string, string> form, out string mesaj)
        {
            try
            {
                string token = DegerAl(form, "token");
                BekleyenOturum oturum = OturumGetir(token, true);
                if (oturum == null)
                {
                    mesaj = "Kayıt oturumu geçersiz veya süresi dolmuş. Bilgisayardan yeni QR açın.";
                    return false;
                }

                string credentialId = DegerAl(form, "credentialId");
                string clientDataB64 = DegerAl(form, "clientDataJSON");
                string attestationB64 = DegerAl(form, "attestationObject");
                string spkiB64 = DegerAl(form, "spki");
                string cihazNotu = DegerAl(form, "cihazNotu");

                if (string.IsNullOrEmpty(credentialId) || string.IsNullOrEmpty(clientDataB64) || string.IsNullOrEmpty(attestationB64))
                {
                    mesaj = "Eksik doğrulama verisi alındı.";
                    return false;
                }

                byte[] clientDataBytes = Base64UrlCoz(clientDataB64);
                string clientDataJson = Encoding.UTF8.GetString(clientDataBytes);

                string tip = JsonMetinOku(clientDataJson, "type");
                string challenge = JsonMetinOku(clientDataJson, "challenge");
                string origin = JsonMetinOku(clientDataJson, "origin");

                if (tip != "webauthn.create")
                {
                    mesaj = "Geçersiz WebAuthn işlem türü.";
                    return false;
                }
                if (challenge != oturum.ChallengeB64u)
                {
                    mesaj = "Güvenlik kodu (challenge) eşleşmedi.";
                    return false;
                }
                if (!string.Equals(origin?.TrimEnd('/'), PublicOrigin, StringComparison.OrdinalIgnoreCase))
                {
                    mesaj = "Kaynak adres (origin) eşleşmedi: " + origin;
                    return false;
                }

                byte[] attBytes = Base64UrlCoz(attestationB64);
                int pos = 0;
                object attObj = CborOku(attBytes, ref pos);
                Dictionary<object, object> attMap = attObj as Dictionary<object, object>;
                if (attMap == null)
                {
                    mesaj = "Attestation verisi okunamadı.";
                    return false;
                }

                byte[] authData = MapByteDiziAl(attMap, "authData");
                if (authData == null || authData.Length < 55)
                {
                    mesaj = "Authenticator verisi eksik.";
                    return false;
                }

                byte[] beklenenRpHash = Sha256(Encoding.UTF8.GetBytes(RpId));
                if (!BaytEsitMi(authData, 0, beklenenRpHash, 0, 32))
                {
                    mesaj = "RP ID doğrulaması başarısız.";
                    return false;
                }

                byte flags = authData[32];
                if ((flags & 0x01) == 0 || (flags & 0x04) == 0 || (flags & 0x40) == 0)
                {
                    mesaj = "Biyometrik doğrulama bayrakları eksik (cihaz kilidi / parmak izi doğrulaması gerekir).";
                    return false;
                }

                long signCount = ((long)authData[33] << 24) | ((long)authData[34] << 16) | ((long)authData[35] << 8) | authData[36];
                int credLen = (authData[53] << 8) | authData[54];
                if (55 + credLen > authData.Length)
                {
                    mesaj = "Credential ID uzunluğu geçersiz.";
                    return false;
                }

                byte[] authCredId = new byte[credLen];
                Buffer.BlockCopy(authData, 55, authCredId, 0, credLen);
                string authCredIdB64u = Base64UrlKodla(authCredId);
                if (authCredIdB64u != credentialId)
                {
                    mesaj = "Credential ID uyuşmadı.";
                    return false;
                }

                byte[] xy = null;
                if (!string.IsNullOrEmpty(spkiB64))
                {
                    xy = SpkiP256Coz(Base64UrlCoz(spkiB64));
                }
                if (xy == null)
                {
                    int cosePos = 55 + credLen;
                    Dictionary<object, object> coseMap = CborOku(authData, ref cosePos) as Dictionary<object, object>;
                    xy = CoseP256Coz(coseMap);
                }
                if (xy == null || xy.Length != 64)
                {
                    mesaj = "Bu cihazın açık anahtarı (ES256 P-256) desteklenmiyor.";
                    return false;
                }

                lock (_oturumKilidi)
                {
                    if (oturum.Tamamlandi)
                    {
                        mesaj = "Bu oturum zaten kullanıldı.";
                        return false;
                    }
                    oturum.Tamamlandi = true;
                }

                _kullaniciServisi.BiyometrikAnahtarKaydet(
                    oturum.Kullanici.KullaniciID,
                    RpId,
                    credentialId,
                    Convert.ToBase64String(xy),
                    string.IsNullOrWhiteSpace(cihazNotu) ? "Telefon" : cihazNotu,
                    signCount);

                OturumBasarili?.Invoke(new BiyometrikOturumSonucu
                {
                    KayitMi = true,
                    Kullanici = oturum.Kullanici,
                    CihazNotu = string.IsNullOrWhiteSpace(cihazNotu) ? "Telefon" : cihazNotu
                });

                mesaj = "Cihaz başarıyla kaydedildi! Artık bilgisayardan şifresiz giriş yapabilirsiniz.";
                return true;
            }
            catch (Exception ex)
            {
                mesaj = "Kayıt doğrulama hatası: " + ex.Message;
                return false;
            }
        }

        private bool GirisIsteginiDogrula(Dictionary<string, string> form, out string mesaj)
        {
            try
            {
                string token = DegerAl(form, "token");
                BekleyenOturum oturum = OturumGetir(token, false);
                if (oturum == null)
                {
                    mesaj = "Giriş oturumu geçersiz veya süresi dolmuş. Bilgisayardan yeni QR açın.";
                    return false;
                }

                string credentialId = DegerAl(form, "credentialId");
                string clientDataB64 = DegerAl(form, "clientDataJSON");
                string authDataB64 = DegerAl(form, "authenticatorData");
                string signatureB64 = DegerAl(form, "signature");

                if (string.IsNullOrEmpty(credentialId) || string.IsNullOrEmpty(clientDataB64) ||
                    string.IsNullOrEmpty(authDataB64) || string.IsNullOrEmpty(signatureB64))
                {
                    mesaj = "Eksik giriş doğrulama verisi.";
                    return false;
                }

                BiyometrikAnahtar kayitli = _kullaniciServisi.AnahtarBul(oturum.Kullanici.KullaniciID, RpId, credentialId);
                if (kayitli == null)
                {
                    mesaj = "Bu cihaz mevcut kullanıcı/tünel için kayıtlı değil.";
                    return false;
                }

                byte[] clientDataBytes = Base64UrlCoz(clientDataB64);
                string clientDataJson = Encoding.UTF8.GetString(clientDataBytes);

                string tip = JsonMetinOku(clientDataJson, "type");
                string challenge = JsonMetinOku(clientDataJson, "challenge");
                string origin = JsonMetinOku(clientDataJson, "origin");

                if (tip != "webauthn.get")
                {
                    mesaj = "Geçersiz WebAuthn giriş türü.";
                    return false;
                }
                if (challenge != oturum.ChallengeB64u)
                {
                    mesaj = "Güvenlik kodu (challenge) eşleşmedi.";
                    return false;
                }
                if (!string.Equals(origin?.TrimEnd('/'), PublicOrigin, StringComparison.OrdinalIgnoreCase))
                {
                    mesaj = "Kaynak adres (origin) eşleşmedi.";
                    return false;
                }

                byte[] authData = Base64UrlCoz(authDataB64);
                if (authData.Length < 37)
                {
                    mesaj = "Authenticator verisi çok kısa.";
                    return false;
                }

                byte[] beklenenRpHash = Sha256(Encoding.UTF8.GetBytes(RpId));
                if (!BaytEsitMi(authData, 0, beklenenRpHash, 0, 32))
                {
                    mesaj = "RP ID doğrulaması başarısız.";
                    return false;
                }

                byte flags = authData[32];
                if ((flags & 0x01) == 0 || (flags & 0x04) == 0)
                {
                    mesaj = "Biyometrik kullanıcı doğrulaması yapılmadı.";
                    return false;
                }

                long yeniSignCount = ((long)authData[33] << 24) | ((long)authData[34] << 16) | ((long)authData[35] << 8) | authData[36];
                if ((kayitli.SignCount > 0 || yeniSignCount > 0) && yeniSignCount <= kayitli.SignCount)
                {
                    mesaj = "Güvenlik sayacı (SignCount) geçersiz — olası kopya anahtar.";
                    return false;
                }

                byte[] clientDataHash = Sha256(clientDataBytes);
                byte[] imzalananVeri = new byte[authData.Length + clientDataHash.Length];
                Buffer.BlockCopy(authData, 0, imzalananVeri, 0, authData.Length);
                Buffer.BlockCopy(clientDataHash, 0, imzalananVeri, authData.Length, clientDataHash.Length);

                byte[] xy = Convert.FromBase64String(kayitli.PublicKeyVerisi);
                byte[] derImza = Base64UrlCoz(signatureB64);
                byte[] p1363Imza = DerImzadanP1363e(derImza);

                if (!EcdsaP256Dogrula(xy, imzalananVeri, p1363Imza))
                {
                    mesaj = "Kriptografik imza doğrulanamadı!";
                    return false;
                }

                lock (_oturumKilidi)
                {
                    if (oturum.Tamamlandi)
                    {
                        mesaj = "Bu oturum zaten kullanıldı.";
                        return false;
                    }
                    oturum.Tamamlandi = true;
                }

                if (yeniSignCount > kayitli.SignCount)
                    _kullaniciServisi.SignCountGuncelle(kayitli.AnahtarID, yeniSignCount);

                OturumBasarili?.Invoke(new BiyometrikOturumSonucu
                {
                    KayitMi = false,
                    Kullanici = oturum.Kullanici,
                    CihazNotu = kayitli.CihazNotu
                });

                mesaj = "Doğrulandı! Bilgisayarda giriş tamamlanıyor...";
                return true;
            }
            catch (Exception ex)
            {
                mesaj = "Giriş doğrulama hatası: " + ex.Message;
                return false;
            }
        }

        private static bool EcdsaP256Dogrula(byte[] xy, byte[] veri, byte[] p1363Imza)
        {
            if (xy == null || xy.Length != 64 || p1363Imza == null || p1363Imza.Length != 64)
                return false;

            byte[] eccBlob = new byte[72];
            eccBlob[0] = 0x45; // E
            eccBlob[1] = 0x43; // C
            eccBlob[2] = 0x53; // S
            eccBlob[3] = 0x31; // 1 (BCRYPT_ECDSA_PUBLIC_P256_MAGIC)
            eccBlob[4] = 0x20; // cbKey = 32
            Buffer.BlockCopy(xy, 0, eccBlob, 8, 64);

            byte[] ozet = Sha256(veri);
            using (CngKey key = CngKey.Import(eccBlob, CngKeyBlobFormat.EccPublicBlob))
            using (ECDsaCng ecdsa = new ECDsaCng(key))
            {
                return ecdsa.VerifyHash(ozet, p1363Imza);
            }
        }

        private static byte[] SpkiP256Coz(byte[] spki)
        {
            if (spki == null || spki.Length != 91) return null;
            if (!BaytEsitMi(spki, 0, P256SpkiOnEki, 0, P256SpkiOnEki.Length)) return null;
            byte[] xy = new byte[64];
            Buffer.BlockCopy(spki, 27, xy, 0, 64);
            return xy;
        }

        private static byte[] CoseP256Coz(Dictionary<object, object> cose)
        {
            if (cose == null) return null;
            long kty = MapLongAl(cose, 1, 0);
            long alg = MapLongAl(cose, 3, 0);
            long crv = MapLongAl(cose, -1, 0);
            if (kty != 2 || alg != -7 || crv != 1) return null;

            byte[] x = MapIntByteDiziAl(cose, -2);
            byte[] y = MapIntByteDiziAl(cose, -3);
            if (x == null || y == null || x.Length != 32 || y.Length != 32) return null;

            byte[] xy = new byte[64];
            Buffer.BlockCopy(x, 0, xy, 0, 32);
            Buffer.BlockCopy(y, 0, xy, 32, 32);
            return xy;
        }

        private static byte[] DerImzadanP1363e(byte[] der)
        {
            if (der == null || der.Length < 8 || der[0] != 0x30)
                throw new ArgumentException("Geçersiz DER imza biçimi.");

            int idx = 1;
            int seqLen = DerUzunlukOku(der, ref idx);
            if (idx + seqLen != der.Length)
                throw new ArgumentException("DER imza uzunluğu uyuşmuyor.");

            byte[] r = DerTamsayiOku(der, ref idx);
            byte[] s = DerTamsayiOku(der, ref idx);
            if (idx != der.Length)
                throw new ArgumentException("DER imza sonunda fazla veri var.");

            byte[] sonuc = new byte[64];
            SagHizali32Kopyala(r, sonuc, 0);
            SagHizali32Kopyala(s, sonuc, 32);
            return sonuc;
        }

        private static int DerUzunlukOku(byte[] data, ref int idx)
        {
            int b = data[idx++];
            if (b < 0x80) return b;
            int byteSayisi = b & 0x7F;
            int uzunluk = 0;
            for (int i = 0; i < byteSayisi; i++)
                uzunluk = (uzunluk << 8) | data[idx++];
            return uzunluk;
        }

        private static byte[] DerTamsayiOku(byte[] data, ref int idx)
        {
            if (data[idx++] != 0x02)
                throw new ArgumentException("DER INTEGER etiketi bekleniyordu.");
            int len = DerUzunlukOku(data, ref idx);
            byte[] parca = new byte[len];
            Buffer.BlockCopy(data, idx, parca, 0, len);
            idx += len;
            return parca;
        }

        private static void SagHizali32Kopyala(byte[] kaynak, byte[] hedef, int hedefOffset)
        {
            int bas = 0;
            while (bas < kaynak.Length && kaynak[bas] == 0x00)
                bas++;
            int uzunluk = kaynak.Length - bas;
            if (uzunluk > 32)
                throw new ArgumentException("ECDSA koordinatı 32 baytı aşıyor.");
            Buffer.BlockCopy(kaynak, bas, hedef, hedefOffset + (32 - uzunluk), uzunluk);
        }

        private static object CborOku(byte[] data, ref int pos)
        {
            byte ilk = data[pos++];
            int major = ilk >> 5;
            int ai = ilk & 0x1F;

            ulong arg = 0;
            bool belirsiz = false;
            if (ai < 24)
            {
                arg = (ulong)ai;
            }
            else if (ai == 24)
            {
                arg = data[pos++];
            }
            else if (ai == 25)
            {
                arg = ((ulong)data[pos] << 8) | data[pos + 1];
                pos += 2;
            }
            else if (ai == 26)
            {
                arg = ((ulong)data[pos] << 24) | ((ulong)data[pos + 1] << 16) | ((ulong)data[pos + 2] << 8) | data[pos + 3];
                pos += 4;
            }
            else if (ai == 27)
            {
                for (int i = 0; i < 8; i++)
                    arg = (arg << 8) | data[pos++];
            }
            else if (ai == 31)
            {
                belirsiz = true;
            }

            switch (major)
            {
                case 0:
                    return unchecked((long)arg);
                case 1:
                    return -1L - unchecked((long)arg);
                case 2:
                    if (belirsiz)
                    {
                        using (MemoryStream ms = new MemoryStream())
                        {
                            while (data[pos] != 0xFF)
                            {
                                byte[] parca = CborOku(data, ref pos) as byte[];
                                if (parca != null) ms.Write(parca, 0, parca.Length);
                            }
                            pos++;
                            return ms.ToArray();
                        }
                    }
                    byte[] bytes = new byte[(int)arg];
                    Buffer.BlockCopy(data, pos, bytes, 0, (int)arg);
                    pos += (int)arg;
                    return bytes;
                case 3:
                    if (belirsiz)
                    {
                        StringBuilder sb = new StringBuilder();
                        while (data[pos] != 0xFF)
                            sb.Append(Convert.ToString(CborOku(data, ref pos)));
                        pos++;
                        return sb.ToString();
                    }
                    string metin = Encoding.UTF8.GetString(data, pos, (int)arg);
                    pos += (int)arg;
                    return metin;
                case 4:
                    List<object> liste = new List<object>();
                    if (belirsiz)
                    {
                        while (data[pos] != 0xFF)
                            liste.Add(CborOku(data, ref pos));
                        pos++;
                    }
                    else
                    {
                        for (ulong i = 0; i < arg; i++)
                            liste.Add(CborOku(data, ref pos));
                    }
                    return liste;
                case 5:
                    Dictionary<object, object> map = new Dictionary<object, object>();
                    if (belirsiz)
                    {
                        while (data[pos] != 0xFF)
                        {
                            object k = CborOku(data, ref pos);
                            object v = CborOku(data, ref pos);
                            map[k] = v;
                        }
                        pos++;
                    }
                    else
                    {
                        for (ulong i = 0; i < arg; i++)
                        {
                            object k = CborOku(data, ref pos);
                            object v = CborOku(data, ref pos);
                            map[k] = v;
                        }
                    }
                    return map;
                case 6:
                    return CborOku(data, ref pos);
                case 7:
                    if (ai == 20) return false;
                    if (ai == 21) return true;
                    return null;
                default:
                    throw new ArgumentException("Desteklenmeyen CBOR türü.");
            }
        }

        private static byte[] MapByteDiziAl(Dictionary<object, object> map, string anahtar)
        {
            foreach (var kvp in map)
            {
                if (kvp.Key is string && (string)kvp.Key == anahtar)
                    return kvp.Value as byte[];
            }
            return null;
        }

        private static byte[] MapIntByteDiziAl(Dictionary<object, object> map, long anahtar)
        {
            foreach (var kvp in map)
            {
                if (kvp.Key is long && (long)kvp.Key == anahtar)
                    return kvp.Value as byte[];
            }
            return null;
        }

        private static long MapLongAl(Dictionary<object, object> map, long anahtar, long varsayilan)
        {
            foreach (var kvp in map)
            {
                if (kvp.Key is long && (long)kvp.Key == anahtar && kvp.Value != null)
                    return Convert.ToInt64(kvp.Value);
            }
            return varsayilan;
        }

        private static string JsonMetinOku(string json, string anahtar)
        {
            Match m = Regex.Match(json, "\"" + Regex.Escape(anahtar) + "\"\\s*:\\s*\"((?:\\\\.|[^\"\\\\])*)\"");
            if (!m.Success) return null;

            string ham = m.Groups[1].Value;
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < ham.Length; i++)
            {
                if (ham[i] == '\\' && i + 1 < ham.Length)
                {
                    char sonraki = ham[++i];
                    if (sonraki == 'u' && i + 4 < ham.Length)
                    {
                        string hex = ham.Substring(i + 1, 4);
                        sb.Append((char)Convert.ToInt32(hex, 16));
                        i += 4;
                    }
                    else if (sonraki == '"') sb.Append('"');
                    else if (sonraki == '\\') sb.Append('\\');
                    else if (sonraki == '/') sb.Append('/');
                    else if (sonraki == 'n') sb.Append('\n');
                    else if (sonraki == 'r') sb.Append('\r');
                    else if (sonraki == 't') sb.Append('\t');
                    else sb.Append(sonraki);
                }
                else
                {
                    sb.Append(ham[i]);
                }
            }
            return sb.ToString();
        }

        private static bool HttpIstegiOku(NetworkStream stream, out string method, out string rawPath, out Dictionary<string, string> headers, out string body)
        {
            method = "";
            rawPath = "";
            headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            body = "";

            MemoryStream headerMs = new MemoryStream();
            int state = 0;
            while (headerMs.Length < 65536)
            {
                int b = stream.ReadByte();
                if (b < 0) return false;
                headerMs.WriteByte((byte)b);

                if (state == 0 && b == '\r') state = 1;
                else if (state == 1 && b == '\n') state = 2;
                else if (state == 2 && b == '\r') state = 3;
                else if (state == 3 && b == '\n') break;
                else state = (b == '\r') ? 1 : 0;
            }

            string headerText = Encoding.ASCII.GetString(headerMs.ToArray());
            string[] lines = headerText.Split(new string[] { "\r\n" }, StringSplitOptions.None);
            if (lines.Length == 0 || string.IsNullOrWhiteSpace(lines[0])) return false;

            string[] reqParts = lines[0].Split(' ');
            if (reqParts.Length < 2) return false;
            method = reqParts[0].Trim().ToUpperInvariant();
            rawPath = reqParts[1].Trim();

            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrEmpty(lines[i])) break;
                int colon = lines[i].IndexOf(':');
                if (colon > 0)
                    headers[lines[i].Substring(0, colon).Trim()] = lines[i].Substring(colon + 1).Trim();
            }

            int contentLength = 0;
            string clVal;
            if (headers.TryGetValue("Content-Length", out clVal))
                int.TryParse(clVal, out contentLength);

            if (contentLength > 0 && contentLength <= 262144)
            {
                byte[] buf = new byte[contentLength];
                int okunan = 0;
                while (okunan < contentLength)
                {
                    int n = stream.Read(buf, okunan, contentLength - okunan);
                    if (n <= 0) break;
                    okunan += n;
                }
                body = Encoding.UTF8.GetString(buf, 0, okunan);
            }
            return true;
        }

        private static void HttpYanitGonder(NetworkStream stream, int durumKodu, string durumMetni, string icerikTipi, string icerik)
        {
            byte[] bodyBytes = string.IsNullOrEmpty(icerik) ? new byte[0] : Encoding.UTF8.GetBytes(icerik);
            string header =
                $"HTTP/1.1 {durumKodu} {durumMetni}\r\n" +
                $"Content-Type: {icerikTipi}; charset=utf-8\r\n" +
                $"Content-Length: {bodyBytes.Length}\r\n" +
                "Cache-Control: no-store\r\n" +
                "Connection: close\r\n\r\n";

            byte[] headerBytes = Encoding.ASCII.GetBytes(header);
            stream.Write(headerBytes, 0, headerBytes.Length);
            if (bodyBytes.Length > 0)
                stream.Write(bodyBytes, 0, bodyBytes.Length);
            stream.Flush();
        }

        private static Dictionary<string, string> FormVerisiAyristir(string veri)
        {
            Dictionary<string, string> dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (string.IsNullOrEmpty(veri)) return dict;

            string[] parcalar = veri.Split('&');
            foreach (string parca in parcalar)
            {
                if (string.IsNullOrEmpty(parca)) continue;
                int eq = parca.IndexOf('=');
                if (eq < 0) continue;
                string k = Uri.UnescapeDataString(parca.Substring(0, eq).Replace("+", " "));
                string v = Uri.UnescapeDataString(parca.Substring(eq + 1).Replace("+", " "));
                dict[k] = v;
            }
            return dict;
        }

        private static string DegerAl(Dictionary<string, string> d, string k)
        {
            string v;
            return d.TryGetValue(k, out v) ? v : "";
        }

        private static string RastgeleBase64Url(int byteSayisi)
        {
            byte[] buf = new byte[byteSayisi];
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(buf);
            }
            return Base64UrlKodla(buf);
        }

        private static byte[] Sha256(byte[] data)
        {
            using (SHA256 sha = SHA256.Create())
            {
                return sha.ComputeHash(data);
            }
        }

        private static bool BaytEsitMi(byte[] a, int aOff, byte[] b, int bOff, int len)
        {
            for (int i = 0; i < len; i++)
                if (a[aOff + i] != b[bOff + i]) return false;
            return true;
        }

        private static string Base64UrlKodla(byte[] data)
        {
            return Convert.ToBase64String(data).TrimEnd('=').Replace('+', '-').Replace('/', '_');
        }

        private static byte[] Base64UrlCoz(string b64u)
        {
            string b64 = b64u.Replace('-', '+').Replace('_', '/');
            while (b64.Length % 4 != 0) b64 += "=";
            return Convert.FromBase64String(b64);
        }

        private static string HtmlKacis(string s)
        {
            return WebUtility.HtmlEncode(s ?? "");
        }

        private static string JsKacis(string s)
        {
            return (s ?? "")
                .Replace("\\", "\\\\")
                .Replace("\"", "\\\"")
                .Replace("'", "\\'")
                .Replace("\r", "")
                .Replace("\n", " ")
                .Replace("<", "\\u003c")
                .Replace(">", "\\u003e");
        }

        private string WebAuthnKayitHtml(BekleyenOturum oturum)
        {
            string userIdB64u = Base64UrlKodla(Encoding.UTF8.GetBytes("user-" + oturum.Kullanici.KullaniciID));
            string jsVeri =
                "var DATA={" +
                $"token:'{JsKacis(oturum.Token)}'," +
                $"challenge:'{JsKacis(oturum.ChallengeB64u)}'," +
                $"rpId:'{JsKacis(RpId)}'," +
                $"userId:'{JsKacis(userIdB64u)}'," +
                $"username:'{JsKacis(oturum.Kullanici.KullaniciAdi)}'," +
                $"displayName:'{JsKacis(oturum.Kullanici.AdSoyad)}'" +
                "};";

            return SayfaSablonu(
                "Biyometrik Cihaz Kaydı",
                oturum.Kullanici,
                "Bu telefonu hesabınıza bağlamak için aşağıdaki butona dokunup parmak izinizi / Face ID'nizi doğrulayın.",
                "Parmak İzi / Face ID Kaydet",
                "#0d6efd",
                jsVeri + @"
async function baslat(){
  var btn=document.getElementById('btnIslem');
  btn.disabled=true;
  durum('Cihaz doğrulama penceresi açılıyor...', 'info');
  try{
    if(!window.isSecureContext || !navigator.credentials){
      throw new Error('Bu tarayıcı HTTPS veya WebAuthn desteklemiyor.');
    }
    var opts={
      challenge:b64uToBytes(DATA.challenge),
      rp:{name:'Market Satış ve Stok Sistemi',id:DATA.rpId},
      user:{id:b64uToBytes(DATA.userId),name:DATA.username,displayName:DATA.displayName},
      pubKeyCredParams:[{type:'public-key',alg:-7}],
      authenticatorSelection:{authenticatorAttachment:'platform',userVerification:'required',residentKey:'preferred',requireResidentKey:false},
      timeout:60000,
      attestation:'none'
    };
    var cred=await navigator.credentials.create({publicKey:opts});
    var spki='';
    if(cred.response.getPublicKey){
      var pk=cred.response.getPublicKey();
      if(pk) spki=bytesToB64u(pk);
    }
    var form=new URLSearchParams();
    form.append('token',DATA.token);
    form.append('credentialId',bytesToB64u(cred.rawId));
    form.append('clientDataJSON',bytesToB64u(cred.response.clientDataJSON));
    form.append('attestationObject',bytesToB64u(cred.response.attestationObject));
    form.append('spki',spki);
    form.append('cihazNotu',cihazAdi());
    var r=await fetch('/api/kayit-tamamla',{method:'POST',headers:{'Content-Type':'application/x-www-form-urlencoded'},body:form.toString()});
    var txt=await r.text();
    if(r.ok && txt.indexOf('OK|')===0){
      durum('✓ '+txt.substring(3), 'ok');
      btn.innerText='Kayıt Tamamlandı';
    } else {
      durum('⚠ '+txt.replace('HATA|',''), 'err');
      btn.disabled=false;
    }
  }catch(e){
    durum('⚠ '+hataMesaji(e), 'err');
    btn.disabled=false;
  }
}");
        }

        private string WebAuthnGirisHtml(BekleyenOturum oturum)
        {
            StringBuilder allowSb = new StringBuilder("[");
            for (int i = 0; i < oturum.IzinliCredentialIdler.Count; i++)
            {
                if (i > 0) allowSb.Append(",");
                allowSb.Append("'").Append(JsKacis(oturum.IzinliCredentialIdler[i])).Append("'");
            }
            allowSb.Append("]");

            string jsVeri =
                "var DATA={" +
                $"token:'{JsKacis(oturum.Token)}'," +
                $"challenge:'{JsKacis(oturum.ChallengeB64u)}'," +
                $"rpId:'{JsKacis(RpId)}'," +
                $"allowIds:{allowSb}" +
                "};";

            return SayfaSablonu(
                "Parmak İzi ile Giriş",
                oturum.Kullanici,
                "Bilgisayardaki oturumu şifresiz açmak için parmak izinizi / Face ID'nizi doğrulayın.",
                "Parmak İzi / Face ID ile Giriş Yap",
                "#198754",
                jsVeri + @"
async function baslat(){
  var btn=document.getElementById('btnIslem');
  btn.disabled=true;
  durum('Doğrulama penceresi açılıyor...', 'info');
  try{
    if(!window.isSecureContext || !navigator.credentials){
      throw new Error('Bu tarayıcı HTTPS veya WebAuthn desteklemiyor.');
    }
    var opts={
      challenge:b64uToBytes(DATA.challenge),
      rpId:DATA.rpId,
      allowCredentials:DATA.allowIds.map(function(id){return {type:'public-key',id:b64uToBytes(id)};}),
      userVerification:'required',
      timeout:60000
    };
    var assertion=await navigator.credentials.get({publicKey:opts});
    var form=new URLSearchParams();
    form.append('token',DATA.token);
    form.append('credentialId',bytesToB64u(assertion.rawId));
    form.append('clientDataJSON',bytesToB64u(assertion.response.clientDataJSON));
    form.append('authenticatorData',bytesToB64u(assertion.response.authenticatorData));
    form.append('signature',bytesToB64u(assertion.response.signature));
    var r=await fetch('/api/giris-dogrula',{method:'POST',headers:{'Content-Type':'application/x-www-form-urlencoded'},body:form.toString()});
    var txt=await r.text();
    if(r.ok && txt.indexOf('OK|')===0){
      durum('✓ '+txt.substring(3), 'ok');
      btn.innerText='Giriş Onaylandı';
    } else {
      durum('⚠ '+txt.replace('HATA|',''), 'err');
      btn.disabled=false;
    }
  }catch(e){
    durum('⚠ '+hataMesaji(e), 'err');
    btn.disabled=false;
  }
}");
        }

        private static string SayfaSablonu(string baslik, Kullanici kullanici, string aciklama, string butonMetni, string renk, string islemJs)
        {
            return $@"<!DOCTYPE html>
<html lang='tr'>
<head>
<meta charset='utf-8'>
<meta name='viewport' content='width=device-width,initial-scale=1'>
<title>{HtmlKacis(baslik)}</title>
<style>
  body{{font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',Roboto,sans-serif;background:#0f172a;color:#f8fafc;margin:0;padding:24px;display:flex;align-items:center;justify-content:center;min-height:90vh;box-sizing:border-box;}}
  .card{{background:#1e293b;border-radius:18px;padding:28px 22px;max-width:400px;width:100%;text-align:center;box-shadow:0 16px 40px rgba(0,0,0,0.4);}}
  h1{{font-size:21px;margin:0 0 8px;}}
  .user{{background:#0f172a;border-radius:10px;padding:12px;margin:16px 0;font-size:15px;}}
  .user strong{{display:block;font-size:17px;color:#38bdf8;margin-bottom:2px;}}
  p{{font-size:14px;color:#cbd5e1;line-height:1.45;margin:0 0 20px;}}
  button{{background:{renk};color:#fff;border:none;border-radius:12px;padding:15px 20px;font-size:16px;font-weight:700;width:100%;cursor:pointer;}}
  button:disabled{{opacity:0.6;}}
  #durum{{margin-top:18px;padding:12px;border-radius:10px;font-size:14px;display:none;line-height:1.4;}}
  .info{{display:block!important;background:#1e3a8a;color:#dbeafe;}}
  .ok{{display:block!important;background:#14532d;color:#dcfce7;font-weight:700;}}
  .err{{display:block!important;background:#7f1d1d;color:#fee2e2;}}
</style>
</head>
<body>
<div class='card'>
  <h1>{HtmlKacis(baslik)}</h1>
  <div class='user'><strong>{HtmlKacis(kullanici.AdSoyad)}</strong>{HtmlKacis(kullanici.KullaniciAdi)} • {HtmlKacis(kullanici.Rol)}</div>
  <p>{HtmlKacis(aciklama)}</p>
  <button id='btnIslem' onclick='baslat()'>{HtmlKacis(butonMetni)}</button>
  <div id='durum'></div>
</div>
<script>
function b64uToBytes(s){{var b=s.replace(/-/g,'+').replace(/_/g,'/');while(b.length%4!==0)b+='=';var bin=atob(b),a=new Uint8Array(bin.length);for(var i=0;i<bin.length;i++)a[i]=bin.charCodeAt(i);return a;}}
function bytesToB64u(buf){{var a=new Uint8Array(buf),s='';for(var i=0;i<a.length;i++)s+=String.fromCharCode(a[i]);return btoa(s).replace(/\+/g,'-').replace(/\//g,'_').replace(/=+$/,'');}}
function cihazAdi(){{var u=navigator.userAgent||'';if(/iPhone/i.test(u))return 'iPhone (Safari)';if(/iPad/i.test(u))return 'iPad (Safari)';if(/Android/i.test(u))return 'Android Telefon (Chrome)';return 'Mobil Tarayıcı';}}
function durum(m,c){{var d=document.getElementById('durum');d.innerText=m;d.className=c;}}
function hataMesaji(e){{if(e.name==='NotAllowedError')return 'İşlem iptal edildi veya cihazda parmak izi/ekran kilidi kapalı.';if(e.name==='InvalidStateError')return 'Bu cihaz zaten kayıtlı görünüyor.';if(e.name==='SecurityError')return 'Güvenlik hatası (HTTPS adresini kontrol edin).';return e.message||String(e);}}
{islemJs}
</script>
</body>
</html>";
        }

        private static string MesajHtml(string baslik, string aciklama, bool basarili)
        {
            string renk = basarili ? "#38bdf8" : "#f87171";
            return $@"<!DOCTYPE html>
<html lang='tr'><head><meta charset='utf-8'><meta name='viewport' content='width=device-width,initial-scale=1'><title>{HtmlKacis(baslik)}</title>
<style>body{{font-family:-apple-system,Segoe UI,sans-serif;background:#0f172a;color:#f8fafc;display:flex;align-items:center;justify-content:center;min-height:90vh;margin:0;padding:24px;}}
.card{{background:#1e293b;border-radius:16px;padding:28px;max-width:380px;width:100%;text-align:center;}}h1{{color:{renk};font-size:20px;margin:0 0 10px;}}p{{color:#cbd5e1;font-size:14px;margin:0;}}</style></head>
<body><div class='card'><h1>{HtmlKacis(baslik)}</h1><p>{HtmlKacis(aciklama)}</p></div></body></html>";
        }

        public void Durdur()
        {
            _calisiyor = false;
            PublicOrigin = null;
            RpId = null;

            lock (_oturumKilidi)
            {
                _oturumlar.Clear();
                _aktifToken = null;
            }

            TcpListener d = _dinleyici;
            _dinleyici = null;
            if (d != null)
            {
                try { d.Stop(); } catch { }
            }

            Process p = _tunelSureci;
            _tunelSureci = null;
            if (p != null)
            {
                try
                {
                    if (!p.HasExited) p.Kill();
                }
                catch { }
                try { p.Dispose(); } catch { }
            }
        }

        public void Dispose()
        {
            Durdur();
        }
    }
}