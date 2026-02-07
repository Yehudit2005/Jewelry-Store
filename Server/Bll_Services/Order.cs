using Ibll_IRepository;
using IDal_IRepository;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace Bll_Services
{
    public class Order : Ibll_IRepository.IBllOrder
    {
        IDal_IRepository.IDallPurchase p1;
        IDal_IRepository.IDalPurchaseDetail p2;
        private readonly IConfiguration _configuration;

        // מאגר זמני לנתוני רכישה
        private static ConcurrentDictionary<int, Dictionary<string, object>> purchaseData =
            new ConcurrentDictionary<int, Dictionary<string, object>>();

        // מאגר זמני לרשימת מוצרים לכל לקוח
        private static ConcurrentDictionary<int, List<string>> productsPerCustomer =
            new ConcurrentDictionary<int, List<string>>();

        public Order(IDallPurchase p1, IDal_IRepository.IDalPurchaseDetail p2, IConfiguration configuration)
        {
            this.p1 = p1;
            this.p2 = p2;
            this._configuration = configuration;
        }

        // שמירת נתוני הלקוח והסכום
        public Task sendEmail(Dictionary<string, object> whoAmI, int totalAmount, int customerId)
        {
            var data = new Dictionary<string, object>
            {
                ["customerName"] = whoAmI["Name"],
                ["customerEmail"] = whoAmI["Email"],
                ["totalAmount"] = totalAmount
            };

            purchaseData[customerId] = data;
            productsPerCustomer[customerId] = new List<string>(); // אתחול רשימת מוצרים

            return Task.CompletedTask;
        }

        // הוספת מוצר לרשימת המוצרים
        public Task sendEmail2(Dictionary<string, object> PurchaseDetail, int Quantity, int customerId)
        {
            if (productsPerCustomer.ContainsKey(customerId))
            {
                string productLine = $"{PurchaseDetail["ProductName"]} - כמות: {Quantity}";
                productsPerCustomer[customerId].Add(productLine);
            }
            return Task.CompletedTask;
        }

        // קריאה בסיום כדי לשלוח את המייל הסופי
        public async Task SendFinalEmail(int customerId)
        {
            if (purchaseData.ContainsKey(customerId))
            {
                var customerData = purchaseData[customerId];

                // הוספת רשימת המוצרים למייל
                if (productsPerCustomer.ContainsKey(customerId))
                {
                    var productsList = string.Join("\n", productsPerCustomer[customerId]);
                    customerData["products"] = productsList;
                }

                await SendEmailWithData(customerData);

                // ניקוי הנתונים לאחר שליחה
                purchaseData.TryRemove(customerId, out _);
                productsPerCustomer.TryRemove(customerId, out _);
            }
        }

        // פונקציה לשליחת מייל עם הנתונים
        private async Task SendEmailWithData(Dictionary<string, object> emailData)
        {
            try
            {
                Console.WriteLine("SendEmailWithData התחיל...");

                var smtpServer = _configuration["EmailSettings:SmtpServer"];
                var smtpPort = int.Parse(_configuration["EmailSettings:SmtpPort"]);
                var senderEmail = _configuration["EmailSettings:SenderEmail"];
                var senderName = _configuration["EmailSettings:SenderName"];
                var password = _configuration["EmailSettings:Password"];
                var enableSsl = bool.Parse(_configuration["EmailSettings:EnableSsl"]);

                StringBuilder emailBody = new StringBuilder();
                emailBody.AppendLine("<html dir='rtl'>");
                emailBody.AppendLine("<body style='direction: rtl; text-align: right; font-family: Arial, sans-serif;'>");
                emailBody.AppendLine($"<p>שלום {emailData["customerName"]},</p>");
                emailBody.AppendLine("<p>תודה על הרכישה!</p>");
                emailBody.AppendLine("<p>===============</p>");

                // הצגת רשימת המוצרים אם קיימת
                if (emailData.ContainsKey("products"))
                {
                    emailBody.AppendLine("<p><strong>המוצרים שרכשת:</strong></p>");
                    emailBody.AppendLine("<p>" + emailData["products"].ToString().Replace("\n", "<br/>") + "</p>");
                }

                emailBody.AppendLine($"<p><strong>סה\"כ לתשלום: {emailData["totalAmount"]} ₪</strong></p>");
                emailBody.AppendLine("<p>נשמח לראותך שוב!</p>");
                emailBody.AppendLine("<p>RYxo</p>");
                emailBody.AppendLine("</body>");
                emailBody.AppendLine("</html>");
                Console.WriteLine("תוכן המייל:");
                Console.WriteLine(emailBody.ToString());

                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(senderEmail, senderName);
                mail.To.Add(emailData["customerEmail"].ToString());
                mail.Subject = "פרטי רכישה חדשה - Jewelry Store";
                mail.Body = emailBody.ToString();
                mail.IsBodyHtml = true;
                mail.BodyEncoding = Encoding.UTF8;
                mail.SubjectEncoding = Encoding.UTF8;

                SmtpClient smtp = new SmtpClient(smtpServer);
                smtp.Port = smtpPort;
                smtp.Credentials = new NetworkCredential(senderEmail, password);
                smtp.EnableSsl = enableSsl;

                Console.WriteLine("שולח מייל...");
                smtp.Send(mail);

                Console.WriteLine("המייל נשלח בהצלחה!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"שגיאה בשליחת המייל: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
            }
        }
    }
}