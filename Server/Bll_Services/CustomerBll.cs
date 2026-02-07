using Dto_Common_Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Bll_Services
{
    public class CustomerBll : Ibll_IRepository.IBllCustomer
    {

        IDal_IRepository.IDalCustomer c;
        public CustomerBll(IDal_IRepository.IDalCustomer c)
        {
            this.c = c;
        }

        // הפונקציה שבודקת האם הבן אדם קיים
        public async Task<Dto_Common_Enteties.CustomerDTO1> exists(string userEmail)
        {
            var result = await c.exists(userEmail);
            
                return  result;

        }


        public async Task<Dto_Common_Enteties.CustomerDTO1> newCustomer(CustomerDTO1 customer)
        {
            // בדיקת שם - חובה + אותיות בלבד
            if (string.IsNullOrWhiteSpace(customer.FullName) ||
                !Regex.IsMatch(customer.FullName, @"^[A-Za-z\u0590-\u05FF\s]+$"))
            {
                throw new ArgumentException("שם לא תקין: חייב להכיל אותיות בלבד");
            }

            // בדיקת אימייל - חובה + פורמט תקין
            if (string.IsNullOrWhiteSpace(customer.Email) ||
                !System.Net.Mail.MailAddress.TryCreate(customer.Email, out _))
            {
                throw new ArgumentException("אימייל לא תקין");
            }

            // בדיקת טלפון - חובה + 7–15 ספרות
            if (string.IsNullOrWhiteSpace(customer.Phone) ||
                !Regex.IsMatch(customer.Phone, @"^[0-9]{7,15}$"))
            {
                throw new ArgumentException("טלפון לא תקין: חייב להכיל 7–15 ספרות בלבד");
            }

            // בדיקת תאריך לידה - חובה + תאריך תקין
            if (customer.BirthDate == null)
            {
                throw new ArgumentException("תאריך לידה חובה");
            }

            if (customer.BirthDate > DateOnly.FromDateTime(DateTime.Now))
            {
                throw new ArgumentException("תאריך לידה לא יכול להיות בעתיד");
            }

            // אם כל הבדיקות עברו, ממשיכים לקריאה ל-DAL
            return await c.newCustomer(customer);
        }


        //public async Task<Dto_Common_Enteties.CustomerDTO1> newCustomer(string userName, string userEmail,
        //    string userPhone, string userBirthDate)
        //{
        //    // 1️⃣ בדיקת שם - חובה + אותיות בלבד
        //    if (string.IsNullOrWhiteSpace(userName) ||
        //        !Regex.IsMatch(userName, @"^[A-Za-z\u0590-\u05FF\s]+$"))
        //    {
        //        throw new ArgumentException("שם לא תקין: חייב להכיל אותיות בלבד");
        //    }

        //    // 2️⃣ בדיקת אימייל - חובה + פורמט תקין
        //    if (string.IsNullOrWhiteSpace(userEmail) ||
        //        !System.Net.Mail.MailAddress.TryCreate(userEmail, out _))
        //    {
        //        throw new ArgumentException("אימייל לא תקין");
        //    }

        //    // 3️⃣ בדיקת טלפון - חובה + 7–15 ספרות
        //    if (string.IsNullOrWhiteSpace(userPhone) ||
        //        !Regex.IsMatch(userPhone, @"^[0-9]{7,15}$"))
        //    {
        //        throw new ArgumentException("טלפון לא תקין: חייב להכיל 7–15 ספרות בלבד");
        //    }

        //    // 4️⃣ בדיקת תאריך לידה - חובה + תאריך תקין
        //    if (!DateTime.TryParse(userBirthDate, out DateTime birthDate))
        //    {
        //        throw new ArgumentException("תאריך לידה לא תקין");
        //    }
        //    if (birthDate > DateTime.Now)
        //    {
        //        throw new ArgumentException("תאריך לידה לא יכול להיות בעתיד");
        //    }

        //    // אם כל הבדיקות עברו, ממשיכים לקריאה לסרוויס/DB
        //    return await c.newCustomer(userName, userEmail, userPhone, userBirthDate);
        //}


    }
}