using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Windows.Forms;
using System.Threading.Tasks;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Encodings;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.OpenSsl;
using Org.BouncyCastle.Crypto.Digests;
using Newtonsoft.Json;
using System.Security.Cryptography;
using System.Linq;
using System.Net.Http.Headers;

namespace BilanApiUsageSampleCode
{
    public partial class Form1 : Form
    {
        // Socket Exhaustion (خالی شدن پورت‌ها)
        // استفاده از یک شیء به صورت استاتیک برای جلوگیری از بروز مشکل (خالی شدن پورت‌ها) در هنگام
        // ارسال درخواست‌های متعدد به سمت سرور. اگر این شیء داخل متد ارسال درخــواست ایجاد شود، با
        // هر بار فراخوانی متد، یک پورت جدید اشغـال می‌شود و اگر تعداد کاربران زیاد باشند، به سرعت
        //    همه پورت‌های سرور اشغال می‌گردد. لذا حتما باید یک بار در طول برنامه این شیء ساخته شود
        private static readonly HttpClient client = new HttpClient();

        public Form1()
        {
            InitializeComponent();
        }

        #region Event methods
        private void Form1_Load(object sender, EventArgs e)
        {
            FrmLoad();
        }

        private void button_RequestForAesKey_Click(object sender, EventArgs e)
        {
            RequestForAesKeyAsync();
        }

        private void button_Submit_Click(object sender, EventArgs e)
        {
            SubmitAsync();
        }

        private void button_VerifyJwtToken_Click(object sender, EventArgs e)
        {
            VerifyJwtTokenAsync();
        }

        #endregion

        #region Event helper methode

        private void FrmLoad()
        {
            textBox_PrivateKey.Text = "-----BEGIN PRIVATE KEY-----\r\nMIIEvAIBADANBgkqhkiG9w0BAQEFAASCBKYwggSiAgEAAoIBAQCOMFCEd8D3x63f\r\nPiF5XK6vMhsjKlz9v7f2gj76TTXiLTL5Fs9gKTStgRmtrmb7OYaWA7mZTM47NYfw\r\n87n1aPSz0AESDroaCxG6XM6CNieiJNl01/ljPENWSgLvNaTt2Rqa5OOfkYtPXBTg\r\ncMgk7haJDr01gn5bxaaJ9CJyVH0iLXn7t8Lr1FTm41GZBDyoABo6U0U0UhhG333O\r\ngfuph9eLVUhoO/niQpD3mELtyJgM9dLr6MBahr6eMlCXkete79Ghi3mdlu1XMe0T\r\nU1Qzk0wXkgH9BBtojBnPwueiB3e9hTmUPEC4x+/zWyc2BGv4WTFYURZKfhrp+lm4\r\nPHaoQgzJAgMBAAECggEAPnyLFfwOyJVvGtmSGmSZvBJ4DJc0cKtNbD7G8Hb4BCK6\r\n8O6OSgMxzEIdB8/KIAOi2tBeQzmWtDyNNl3VzjzGtTLnFYl1Tbapns3kTyL/felV\r\ny1ySk4LLUOOLsJZRmdk8MO///IMYxtJ/tja6LkiXjLn2esqTPz94Nc4dSUNKDrdn\r\nzUwi9ced4bNj0II7U7pPMxhh03Ecw1vFpJ8a7RaUyswnT60ydg65W5yEX82CjY6M\r\ndHSNGJcdD7TR+okY5BrSpD+vDBxR+Qf5B8qH3Mw+25OlTXzQMmPKq0VIZ/PxNk54\r\nVchpZVKV7ehx1WKxFjW2PWoSq01FOgi/YaJUklmalQKBgQC5NABA8G0xzHYwzZcH\r\n1jn46NbujH24xVDul952Ayr9oN8Z6CtnWAk3XjfgTiwOyUOjW3x/3tHZvhGnKkm2\r\nKNo1VjmpVoo4vWS3x1W8fOCfcW2ZPXXDvObENLghaCBGVPaM9uItMbmMQzNJR5Yj\r\ng+3bt7tjlCRvn4CkoHJREV2NXwKBgQDEiutjWk0Wc7NlijFg9eHxcx+xivpRDI+E\r\n9h5pJHgoc7XwPwN6cxpp/t4PnnvQbQJenILi3hDXMpRAcNGswsjHpu5o8xpEycha\r\nvxxJuOtMN+bNsdcEr1Wu7SoC/IY8In3Q2eTsVxWvR/XhPUtkInosplnFQmrEGumw\r\n4FhhS/7u1wKBgDVzHoefW8Q9f/bBvs7SMtT1TeJ2xWnn+F2Dkv54F5YvMXQmnzAq\r\nJi7GkFW5+dkimNSyeJHm2qV+x1V5TOC3lZJDGk0W3rlVX5Xyf3nwiFs7vye0pyIg\r\niHEjzehGRtpFdwpjzg7BBQ3H7ys878W8M49vzTMF9CYK4HOioptm6Zr9AoGALIXD\r\nuOf12oYvN2tMsEhC/K01msR+2+lagaY3UV4fkhpUNq4vnYeBjk1cBHHEXnyzMreF\r\nttrTOcyNZOOpu9cMIJ4iF8gqRTbomhX81H59XvCy6hnFOZx2bn/vKmoGBo1RrwQN\r\nJbS8hs5oVrPJ5k8hGgg9AcB/6xilo5nOq4vJnlUCgYBVNWspweZj1xW3kuFbSxjq\r\nJdypyRiqTsX+AaJiRZmwlROwk8AfdcJhdUx9cGa/FmxtUnVZ3OTS5KczzADU0eoJ\r\nljxGYKGcANRhNReHBAUroGJP1obGFx63BO/CCjOwt1yDNQxRyaCFJvHCJ/bO9rer\r\nyn9B4IcneAErL3u4vzwC+w==\r\n-----END PRIVATE KEY-----\r\n";
            textBox_ApiUrl.Text = @"http://localhost:5104/api/v1/Auth";
            textBox_UserName.Text = "Taherian";
            textBox_Password.Text = "1234";

        }

        private async Task RequestForAesKeyAsync()
        {
            try
            {
                // آدرس دریافت کلید (ای‌ایی‌اس) از سرور
                string url = textBox_ApiUrl.Text + @"/getaeskey";

                // ارسال درخواست به سرور بدون توکن هدر و بدون بدنه (پی‌لود) و دریافت پاسخ از سرور
                ResultModel<string> rm = await SendRequest<string>(url, string.Empty, null);

                if (rm != null && rm.Code == 0)
                {

                    // برداشتن کلید رمزنگاری شده (ای‌ایی‌اس) از داده دریافتی از سمت سرور
                    byte[] encryptedBytes = Convert.FromBase64String(rm.Data);

                    // کلید خصوصی وارد شده توسط کاربر
                    string privateKeyPem = textBox_PrivateKey.Text;

                    // رمزگشایی کلید (ای‌ایی‌اس) با کلید خصوصی کاربر
                    string decryptedAesKey = DecryptBase64WithPrivateKey(encryptedBytes, privateKeyPem);

                    // نمایش در جعبه متن مربوطه
                    textBox_AESKey.Text = decryptedAesKey;
                }
                else
                {
                    textBox_AESKey.Text = "عملیات ناموفق" + rm?.Message;
                }

            }
            catch (Exception ex)
            {
                textBox_AESKey.Text = "عملیات ناموفق";
                MessageBox.Show("خطا:\n" + ex.Message, "خطا در دریافت کلید", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task SubmitAsync()
        {
            try
            {
                // آدرس دریافت کلید (ای‌ایی‌اس) از سرور
                string url = textBox_ApiUrl.Text + @"/Login";

                byte[] aesKey = Convert.FromBase64String(textBox_AESKey.Text.Trim());

                if (aesKey == null || aesKey.Length != 32)
                {
                    MessageBox.Show("خطا: طول کلید (ای‌ایی‌اس) مناسب نیست");
                    return;
                }

                var loginData = new
                {
                    Name = textBox_UserName.Text.Trim(),
                    Password = textBox_Password.Text,
                    OfficeSerial = 1
                };

                // تبدیل شیء به رشته جیسون همچنین به فرمت دهی محتوای جیسون دقت شود
                string json = JsonConvert.SerializeObject(loginData, Formatting.Indented);

                // رمزنگاری رشته جیسون
                string encryptedData = EncryptAes(json, aesKey);

                // ارسال درخواست به سرور بدون توکن هدر و به همواه بدنه (پی‌لود) دریافت پاسخ از سرور
                ResultModel<string> rm = await SendRequest<string>(url, encryptedData, null);

                if (rm != null && rm.Code == 0)
                {
                    // نمایش در جعبه متن مربوطه
                    textBox_JwtToken.Text = rm.Data;
                }
                else
                {
                    textBox_JwtToken.Text = "عملیات ناموفق" + rm?.Message;
                }
            }
            catch (Exception ex)
            {
                textBox_JwtToken.Text = "عملیات ناموفق";
                MessageBox.Show("خطا:\n" + ex.Message, "خطا در ارسال نام کاربری و رمز ورود", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task VerifyJwtTokenAsync()
        {
            try
            {
                // آدرس اعتبارسنجي توکن در سرور
                string url = textBox_ApiUrl.Text + @"/Verify";

                // توکن (جی‌دبلیو‌تی) را از جعبه متن مي خوانيم
                string token = textBox_JwtToken.Text;

                if (string.IsNullOrEmpty(token))
                {
                    MessageBox.Show("توکن JWT خالي است.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    textBox_VerifiedData.Text = string.Empty;
                    return;
                }

                // ارسال بدنه (پی‌لود) به همراه توکن هدر به سرور و دريافت پاسخ
                ResultModel<object> rm = await SendRequest<object>(url, token, textBox_JwtToken.Text);

                if (rm != null && rm.Code == 0)
                {
                    // تبدیل شیء دریافتی به یک رشته JSON برای نمایش بهتر
                    string verifiedDataJson = JsonConvert.SerializeObject(rm.Data, Formatting.Indented);

                    textBox_VerifiedData.Text = verifiedDataJson.Replace(System.Environment.NewLine, " ");

                }
                else
                {
                    MessageBox.Show($"توکن نامعتبر است: {rm?.Message}", "اعتبارسنجي ناموفق", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا:\n{ex.Message}", "خطا در اعتبارسنجي توکن", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Functional methods

        public static async Task<ResultModel<T>> SendRequest<T>(string url, string data, string jwtToken)
        {
            try
            {
                // هر بار قبل از ارسال درخواست، هدر آن را پاک مي کنيم
                // اين کار براي جلوگيري از ارسال توکن هاي قديمي يا اشتباه در درخواست هاي مختلف است.
                client.DefaultRequestHeaders.Authorization = null;

                // اگر توکن (جی‌دبلیو‌تی) وجود داشت، آن را به هدر درخواست اضافه مي کنيم
                if (!string.IsNullOrEmpty(jwtToken))
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", jwtToken);
                }

                HttpResponseMessage response;
                // برای درخواست‌هایی که بدنه (پی‌لود) دارند
                if (!string.IsNullOrEmpty(data))
                {
                    // داده را به عنوان یک جیسون معتبر ارسال می‌کنیم. یعنی یک رشته در داخل کوتیشن
                    string jsonPayload = JsonConvert.SerializeObject(data);
                    var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");
                    response = await client.PostAsync(url, content);
                }
                // برای درخواست‌هایی که بدنه (پی‌لود) ندارند
                else
                {
                    response = await client.PostAsync(url, null);
                }

                // بررسي کد وضعيت پاسخ
                response.EnsureSuccessStatusCode();

                string responseBody = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<ResultModel<T>>(responseBody);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"General Error: {ex.Message}", "خطا در درخواست", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public static string DecryptBase64WithPrivateKey(byte[] encryptedBytes, string privateKeyPem)
        {
            try
            {
                // استخراج کلید خصوصی
                AsymmetricKeyParameter privateKey;
                using (var reader = new StringReader(privateKeyPem))
                {
                    var pemReader = new PemReader(reader);
                    var keyObject = pemReader.ReadObject();

                    // اگه از نوع کلید جفتی نبود، یعنی فقط کلید خصوصیه
                    if (keyObject is AsymmetricKeyParameter singleKey)
                    {
                        privateKey = singleKey;
                    }
                    else if (keyObject is AsymmetricCipherKeyPair keyPair)
                    {
                        privateKey = keyPair.Private;
                    }
                    else
                    {
                        throw new Exception("نوع کلید ناشناخته است.");
                    }
                }

                // آماده‌سازی رمزگشایی
                var engine = new OaepEncoding(
                    new RsaEngine(),
                    new Sha256Digest(),         // Digest for main hash (SHA-256)
                    new Sha256Digest(),         // Digest for MGF1
                    null                        // optional label (null is default)
                );

                engine.Init(false, privateKey); // false = decrypt


                int maxInputBlockSize = engine.GetInputBlockSize();
                if (encryptedBytes.Length > maxInputBlockSize)
                {
                    throw new Exception($"طول داده برای رمزگشایی زیاد است. حداکثر مجاز: {maxInputBlockSize}، ورودی: {encryptedBytes.Length}");
                }

                // رمزگشایی
                byte[] decryptedBytes = engine.ProcessBlock(encryptedBytes, 0, encryptedBytes.Length);

                // تبديل به رشته متني
                return Convert.ToBase64String(decryptedBytes); // یا Encoding.UTF8.GetString(...) اگر متن باشد
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطا:\n" + ex.Message, "خطا در رمزگشایی داده", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        /// <summary>
        /// این متد از سرور برداشته شده است
        /// </summary>
        public static string EncryptAes(string plainText, byte[] key)
        {
            var aes = Aes.Create(); // ایجاد شی AES
            aes.KeySize = 256; // تعیین اندازه کلید مورد انتظار
            aes.Key = key; // تنظیم کلید
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;
            aes.GenerateIV(); // تولید مقدار_اولیه تصادفی

            var encryptor = aes.CreateEncryptor(); // ایجاد شی رمزنگار
            var inputBytes = Encoding.UTF8.GetBytes(plainText); // تبدیل متن به بایت
            var encrypted = encryptor.TransformFinalBlock(inputBytes, 0, inputBytes.Length); // رمزنگاری

            // ترکیب مقدار_اولیه و متن رمزنگاری‌شده و تبدیل به بیس_64
            var result = aes.IV.Concat(encrypted).ToArray();
            return Convert.ToBase64String(result);
        }

        #endregion

    }

    public class ResultModel<T>
    {
        #region variable Definition
        /// <summary>
        /// کد وضعیت پاسخ
        /// </summary>
        public int Code { get; set; }

        /// <summary>
        /// پیام توضیحی
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// داده بازگشتی از درخواست - در صورت نیاز
        /// </summary>
        public T Data { get; set; }
        #endregion
    }


}
