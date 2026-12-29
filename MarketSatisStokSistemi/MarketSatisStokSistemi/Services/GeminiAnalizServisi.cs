using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;

namespace MarketSatisStokSistemi.Services
{
    public class SktIndirimOnerisi
    {
        public int UrunID { get; set; }
        public int IndirimYuzdesi { get; set; }
        public string Gerekce { get; set; }
    }

    public class GeminiAnalizServisi
    {
        private readonly string _anahtarDosyaYolu =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "gemini_api_key.txt");

        public string KayitliApiAnahtariniGetir()
        {
            string envKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
            if (!string.IsNullOrWhiteSpace(envKey))
                return envKey.Trim();

            if (File.Exists(_anahtarDosyaYolu))
                return File.ReadAllText(_anahtarDosyaYolu, Encoding.UTF8).Trim();

            return string.Empty;
        }

        public void ApiAnahtariniKaydet(string apiKey)
        {
            if (string.IsNullOrWhiteSpace(apiKey))
                return;

            File.WriteAllText(_anahtarDosyaYolu, apiKey.Trim(), Encoding.UTF8);
        }

        private List<string> UygunModelleriBul(string apiKey)
        {
            List<string> oncelikliFlash = new List<string>();
            List<string> digerFlash = new List<string>();
            List<string> digerModeller = new List<string>();

            string listUrl = $"https://generativelanguage.googleapis.com/v1beta/models?key={apiKey.Trim()}";
            HttpWebRequest req = (HttpWebRequest)WebRequest.Create(listUrl);
            req.Method = "GET";
            req.Timeout = 25000;

            using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
            using (StreamReader reader = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
            {
                string json = reader.ReadToEnd();
                int aramaIndex = 0;

                while (true)
                {
                    int nameKeyIndex = json.IndexOf("\"name\"", aramaIndex, StringComparison.Ordinal);
                    if (nameKeyIndex < 0) break;

                    int colonIndex = json.IndexOf(':', nameKeyIndex + 6);
                    int startQuote = json.IndexOf('"', colonIndex + 1);
                    int endQuote = json.IndexOf('"', startQuote + 1);
                    if (startQuote < 0 || endQuote < 0) break;

                    string modelName = json.Substring(startQuote + 1, endQuote - startQuote - 1);
                    aramaIndex = endQuote + 1;

                    int nextNameIndex = json.IndexOf("\"name\"", aramaIndex, StringComparison.Ordinal);
                    string blok = nextNameIndex > 0
                        ? json.Substring(aramaIndex, nextNameIndex - aramaIndex)
                        : json.Substring(aramaIndex);

                    if (modelName.StartsWith("models/gemini-", StringComparison.OrdinalIgnoreCase)
                        && blok.IndexOf("\"generateContent\"", StringComparison.Ordinal) >= 0)
                    {
                        string kucukAd = modelName.ToLowerInvariant();
                        if (kucukAd.Contains("embedding") || kucukAd.Contains("tts") || kucukAd.Contains("image") || kucukAd.Contains("audio"))
                            continue;

                        if (kucukAd.Contains("flash") && !kucukAd.Contains("latest"))
                            oncelikliFlash.Add(modelName);
                        else if (kucukAd.Contains("flash"))
                            digerFlash.Add(modelName);
                        else
                            digerModeller.Add(modelName);
                    }
                }
            }

            List<string> siraliModeller = new List<string>();
            siraliModeller.AddRange(oncelikliFlash);
            siraliModeller.AddRange(digerFlash);
            siraliModeller.AddRange(digerModeller);

            if (siraliModeller.Count == 0)
                throw new Exception("API anahtarı için kullanılabilir bir Gemini modeli bulunamadı.");

            if (siraliModeller.Count > 6)
                siraliModeller = siraliModeller.GetRange(0, 6);

            return siraliModeller;
        }

        private string GeminiyeSor(string apiKey, string prompt)
        {
            if (string.IsNullOrWhiteSpace(apiKey))
                throw new ArgumentException("Lütfen geçerli bir Gemini API anahtarı girin.");

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            List<string> adayModeller = UygunModelleriBul(apiKey);

            string jsonBody = "{\"contents\":[{\"parts\":[{\"text\":\"" + JsonMetinKacis(prompt) + "\"}]}]}";
            byte[] bodyBytes = Encoding.UTF8.GetBytes(jsonBody);
            string sonHata = string.Empty;

            foreach (string model in adayModeller)
            {
                try
                {
                    string url = $"https://generativelanguage.googleapis.com/v1beta/{model}:generateContent?key={apiKey.Trim()}";
                    HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                    request.Method = "POST";
                    request.ContentType = "application/json; charset=utf-8";
                    request.Timeout = 60000;
                    request.ReadWriteTimeout = 60000;
                    request.ContentLength = bodyBytes.Length;

                    using (Stream reqStream = request.GetRequestStream())
                    {
                        reqStream.Write(bodyBytes, 0, bodyBytes.Length);
                    }

                    using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                    using (StreamReader reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
                    {
                        string responseJson = reader.ReadToEnd();
                        string analizMetni = JsonIcindenTextCikar(responseJson);

                        if (!string.IsNullOrWhiteSpace(analizMetni))
                            return analizMetni;
                    }
                }
                catch (WebException ex)
                {
                    int durumKodu = 0;
                    if (ex.Response is HttpWebResponse httpResp)
                        durumKodu = (int)httpResp.StatusCode;

                    string hataDetay = ex.Message;
                    if (ex.Response != null)
                    {
                        using (StreamReader errReader = new StreamReader(ex.Response.GetResponseStream(), Encoding.UTF8))
                        {
                            hataDetay = errReader.ReadToEnd();
                        }
                    }

                    sonHata = $"[{model}] {hataDetay}";

                    if (ex.Status == WebExceptionStatus.Timeout
                        || durumKodu == 0
                        || durumKodu == 404
                        || durumKodu == 429
                        || durumKodu >= 500)
                    {
                        Thread.Sleep(500);
                        continue;
                    }

                    throw new Exception("Gemini API bağlantı hatası:\n" + sonHata);
                }
            }

            throw new Exception("Uygun Gemini modelleri şu an yanıt vermedi:\n" + sonHata);
        }

        public string PazarVeStokAnaliziYap(string apiKey, string marketVeriOzeti)
        {
            string prompt =
                "Sen deneyimli bir perakende ve market stok yönetimi danışmanısın. " +
                "Aşağıda C# ve SQL Server tabanlı Market Satış ve Stok Sisteminden alınan anlık veriler yer alıyor. " +
                "Bu verilere dayanarak Türkçe, net, maddeler halinde ve doğrudan uygulanabilir bir yönetici analizi hazırla. " +
                "Markdown yıldızları (**) kullanmadan temiz düz metin başlıklar kullan.\n\n" +
                "Raporu şu 4 başlık altında yapılandır:\n" +
                "1. ACİL STOK SİPARİŞ ÖNERİLERİ (Kritik seviyedeki ürünler için öncelik ve miktar tavsiyesi)\n" +
                "2. SKT VE FİRE ÖNLEME KAMPANYALARI (Son kullanma tarihi yaklaşan/geçen gıdalar için aksiyon)\n" +
                "3. EN ÇOK SATANLAR VE KÂRLILIK YORUMU (Satış hızı yüksek ürünlerin stok planlaması)\n" +
                "4. GENEL YÖNETİCİ ÖZETİ\n\n" +
                "--- MARKET ANLIK VERİLERİ ---\n" +
                marketVeriOzeti;

            return GeminiyeSor(apiKey, prompt);
        }

        public List<SktIndirimOnerisi> SktIndirimOnerisiAl(string apiKey, string sktUrunListesi)
        {
            string prompt =
                "Sen bir market fire (zayi) önleme ve dinamik fiyatlandırma uzmanısın. " +
                "Aşağıda son kullanma tarihi (SKT) geçmiş veya yaklaşan ürünlerin listesi var (Format: UrunID|UrunAdi|Fiyat|Stok|KalanGun).\n" +
                "Kurallar:\n" +
                "- Eğer KalanGun < 0 ise ürünün SKT'si geçmiştir; indirim yüzdesini kesinlikle 0 yaz ve gerekçeye 'SKT geçmiş, raftan kaldırılmalı' yaz.\n" +
                "- Eğer KalanGun >= 0 ise kalan güne ve stok miktarına göre fireyi önleyecek 10 ile 50 arasında mantıklı bir indirim yüzdesi belirle (ör. 1-3 gün kaldıysa %35-%50, 4-10 gün kaldıysa %20-%30, 11-30 gün kaldıysa %10-%15).\n" +
                "- Yanıtında SADECE her ürün için tek satır olacak şekilde şu formatı kullan, başka hiçbir açıklama veya başlık yazma:\n" +
                "UrunID|IndirimYuzdesi|KisaTurkceGerekce\n\n" +
                "--- ÜRÜNLER ---\n" +
                sktUrunListesi;

            string hamYanit = GeminiyeSor(apiKey, prompt);
            List<SktIndirimOnerisi> liste = new List<SktIndirimOnerisi>();

            string[] satirlar = hamYanit.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string satir in satirlar)
            {
                string temiz = satir.Trim().TrimStart('-', '*', ' ');
                string[] parcalar = temiz.Split('|');
                if (parcalar.Length < 3) continue;

                if (int.TryParse(parcalar[0].Trim(), out int urunId) &&
                    int.TryParse(parcalar[1].Trim().Replace("%", ""), out int yuzde))
                {
                    if (yuzde < 0) yuzde = 0;
                    if (yuzde > 50) yuzde = 50;

                    liste.Add(new SktIndirimOnerisi
                    {
                        UrunID = urunId,
                        IndirimYuzdesi = yuzde,
                        Gerekce = parcalar[2].Trim()
                    });
                }
            }

            return liste;
        }

        private string JsonMetinKacis(string metin)
        {
            if (string.IsNullOrEmpty(metin)) return string.Empty;

            StringBuilder sb = new StringBuilder(metin.Length + 32);
            foreach (char c in metin)
            {
                switch (c)
                {
                    case '\\': sb.Append("\\\\"); break;
                    case '\"': sb.Append("\\\""); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\t': sb.Append("\\t"); break;
                    default:
                        if (c < 32)
                            sb.AppendFormat("\\u{0:X4}", (int)c);
                        else
                            sb.Append(c);
                        break;
                }
            }
            return sb.ToString();
        }

        private string JsonIcindenTextCikar(string json)
        {
            int anahtarIndex = json.IndexOf("\"text\"", StringComparison.Ordinal);
            if (anahtarIndex < 0) return string.Empty;

            int ikiNoktaIndex = json.IndexOf(':', anahtarIndex + 6);
            if (ikiNoktaIndex < 0) return string.Empty;

            int baslangicTirnak = json.IndexOf('"', ikiNoktaIndex + 1);
            if (baslangicTirnak < 0) return string.Empty;

            StringBuilder sonuc = new StringBuilder();
            bool kacisAktif = false;

            for (int i = baslangicTirnak + 1; i < json.Length; i++)
            {
                char c = json[i];
                if (kacisAktif)
                {
                    switch (c)
                    {
                        case '"': sonuc.Append('"'); break;
                        case '\\': sonuc.Append('\\'); break;
                        case '/': sonuc.Append('/'); break;
                        case 'b': sonuc.Append('\b'); break;
                        case 'f': sonuc.Append('\f'); break;
                        case 'n': sonuc.Append(Environment.NewLine); break;
                        case 'r': break;
                        case 't': sonuc.Append('\t'); break;
                        case 'u':
                            if (i + 4 < json.Length)
                            {
                                string hex = json.Substring(i + 1, 4);
                                if (int.TryParse(hex, System.Globalization.NumberStyles.HexNumber, null, out int kod))
                                {
                                    sonuc.Append((char)kod);
                                    i += 4;
                                }
                            }
                            break;
                        default:
                            sonuc.Append(c);
                            break;
                    }
                    kacisAktif = false;
                }
                else if (c == '\\')
                {
                    kacisAktif = true;
                }
                else if (c == '"')
                {
                    break;
                }
                else
                {
                    sonuc.Append(c);
                }
            }

            return sonuc.ToString();
        }
    }
}