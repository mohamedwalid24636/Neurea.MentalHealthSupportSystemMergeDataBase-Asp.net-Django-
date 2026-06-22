using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace Shared.MailDtos
{
    public static class EmailService
    {
        public static void SendEmail(SendEmailDto emailDto)
        {

            // Email Service Requirnments (Google Gmail Service);
            // - SMTP Host => smtp.gmail.com                اختيار ال سيرفر الللي هتستخدمه في ارسال الايميلات
            //- STMP Port => 587                             
            //- Encryption => TLS                           التشفير
            // - Sender Email =>                            الايميل  الرسمي اللي هتبعت منه
            // Sender Password =>                            الباسوورذ بتاع الايميل ذه اللي بتبعت منه



            var Client = new SmtpClient("smtp.gmail.com" , 587);
            Client.EnableSsl = true;
            Client.Credentials = new NetworkCredential("Mewalid24636w@gmail.com", "ychmvoaudcfpxnjq");
            Client.Send("Mewalid24636w@gmail.com", emailDto.To, emailDto.Subject, emailDto.Body);




        }
    }
}

// Enable Two Factor Authentication  + Enter App Password    بذل ما تستخذم ال باسوورذ الاساسي بتاعك 
// Chek You Enbox => https://mail.google.com/mail/u/0/#inbox