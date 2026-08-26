using Microsoft.Extensions.Configuration;
using SmartHospitalSystem.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace SmartHospitalSystem.Services.Services
{
    public class EmailSender : IEmailSender
    {
        private readonly IConfiguration configuration;

        public EmailSender(IConfiguration configuration)
        {
            this.configuration = configuration;
        }
        public  Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var SmtpServer = configuration["EmailSettings:SmtpServer"];
            var SmtpPort = int.Parse(configuration["EmailSettings:SmtpPort"]);
            var SmtpUser = configuration["EmailSettings:SmtpUser"];
            var SmtpPass = configuration["EmailSettings:SmtpPass"];
            var FromEmail = configuration["EmailSettings:From"];
            var Message = new MailMessage(FromEmail, toEmail, subject, body)
            {
                IsBodyHtml = true
            };
            var Client = new SmtpClient(SmtpServer, SmtpPort)
            {
                Credentials = new NetworkCredential(SmtpUser, SmtpPass),
                EnableSsl = true
            };

            return  Client.SendMailAsync(Message);
        }
    }
}
