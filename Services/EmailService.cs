using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using projet_dotnet.Models;

namespace projet_dotnet.Services
{
    public interface IEmailService
    {
        Task SendClaimApprovedEmailAsync(string toEmail, string userName, string itemTitle, string stationInfo);
        Task SendClaimRejectedEmailAsync(string toEmail, string userName, string itemTitle);
        Task SendEmailAsync(string toEmail, string subject, string htmlBody);
    }

    public class EmailService : IEmailService
    {
        private readonly EmailSettings _emailSettings;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IOptions<EmailSettings> emailSettings, ILogger<EmailService> logger)
        {
            _emailSettings = emailSettings.Value;
            _logger = logger;
        }

        public async Task SendClaimApprovedEmailAsync(string toEmail, string userName, string itemTitle, string stationInfo)
        {
            var subject = "Your Claim Has Been Approved! 🎉";
            var htmlBody = GenerateApprovedEmailTemplate(userName, itemTitle, stationInfo);
            await SendEmailAsync(toEmail, subject, htmlBody);
        }

        public async Task SendClaimRejectedEmailAsync(string toEmail, string userName, string itemTitle)
        {
            var subject = "Your Claim Status Update";
            var htmlBody = GenerateRejectedEmailTemplate(userName, itemTitle);
            await SendEmailAsync(toEmail, subject, htmlBody);
        }

        public async Task SendEmailAsync(string toEmail, string subject, string htmlBody)
        {
            try
            {
                var email = new MimeMessage();
                email.From.Add(new MailboxAddress(_emailSettings.FromName, _emailSettings.FromEmail));
                email.To.Add(MailboxAddress.Parse(toEmail));
                email.Subject = subject;

                var builder = new BodyBuilder
                {
                    HtmlBody = htmlBody
                };

                email.Body = builder.ToMessageBody();

                using var smtp = new SmtpClient();
                await smtp.ConnectAsync(_emailSettings.SmtpServer, _emailSettings.SmtpPort, SecureSocketOptions.StartTls);
                await smtp.AuthenticateAsync(_emailSettings.SmtpUsername, _emailSettings.SmtpPassword);
                await smtp.SendAsync(email);
                await smtp.DisconnectAsync(true);

                _logger.LogInformation($"Email sent successfully to {toEmail}");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to send email to {toEmail}: {ex.Message}");
                throw;
            }
        }

        private string GenerateApprovedEmailTemplate(string userName, string itemTitle, string stationInfo)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <title>Claim Approved - LostFound</title>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background: linear-gradient(135deg, #1f8f4e, #3ccf91); color: white; padding: 30px; text-align: center; border-radius: 10px 10px 0 0; }}
        .content {{ background: #f9f9f9; padding: 30px; border-radius: 0 0 10px 10px; }}
        .button {{ display: inline-block; background: #28a745; color: white; padding: 12px 30px; text-decoration: none; border-radius: 25px; margin: 20px 0; }}
        .footer {{ text-align: center; margin-top: 30px; color: #666; font-size: 14px; }}
        .icon {{ font-size: 48px; margin-bottom: 20px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <div class='icon'>🎉</div>
            <h1>Great News!</h1>
            <p>Your Claim Has Been Approved</p>
        </div>
        <div class='content'>
            <h2>Dear {userName},</h2>
            <p>We're pleased to inform you that your claim for the item <strong>'{itemTitle}'</strong> has been approved!</p>
            
            <h3>📍 Next Steps:</h3>
            <p>Please proceed to the station to collect your item. Make sure to bring:</p>
            <ul>
                <li>A valid ID document</li>
                <li>This approval email (digital or printed)</li>
                <li>Any additional proof of ownership if available</li>
            </ul>
            
            <div style='background: #e8f5e8; padding: 15px; border-radius: 5px; margin: 20px 0;'>
                <h4>🚂 Station Information:</h4>
                <p><strong>{stationInfo}</strong></p>
                <p><em>Please collect your item within 7 days of approval.</em></p>
            </div>
            
            <p>If you have any questions or need assistance, please don't hesitate to contact us.</p>
            
            <div style='text-align: center; margin: 30px 0;'>
                <a href='mailto:support@lostfound.com' class='button'>Contact Support</a>
            </div>
        </div>
        <div class='footer'>
            <p>LostFound Railway System | Helping passengers reconnect with their belongings</p>
            <p>© 2024 LostFound. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";
        }

        private string GenerateRejectedEmailTemplate(string userName, string itemTitle)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <title>Claim Status Update - LostFound</title>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background: linear-gradient(135deg, #dc3545, #e35d5b); color: white; padding: 30px; text-align: center; border-radius: 10px 10px 0 0; }}
        .content {{ background: #f9f9f9; padding: 30px; border-radius: 0 0 10px 10px; }}
        .button {{ display: inline-block; background: #007bff; color: white; padding: 12px 30px; text-decoration: none; border-radius: 25px; margin: 20px 0; }}
        .footer {{ text-align: center; margin-top: 30px; color: #666; font-size: 14px; }}
        .icon {{ font-size: 48px; margin-bottom: 20px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <div class='icon'>📋</div>
            <h1>Claim Status Update</h1>
            <p>Your Claim Has Been Reviewed</p>
        </div>
        <div class='content'>
            <h2>Dear {userName},</h2>
            <p>We've reviewed your claim for the item <strong>'{itemTitle}'</strong>.</p>
            
            <div style='background: #f8d7da; padding: 15px; border-radius: 5px; margin: 20px 0; border-left: 4px solid #dc3545;'>
                <h4>❌ Claim Status: Rejected</h4>
                <p>Unfortunately, your claim could not be approved at this time.</p>
            </div>
            
            <h3>🤔 What to do next?</h3>
            <p>If you believe this is a mistake or have additional information that might help verify your claim, please contact us immediately.</p>
            
            <ul>
                <li>Provide additional proof of ownership</li>
                <li>Share more details about the item</li>
                <li>Explain any special circumstances</li>
            </ul>
            
            <p>Our team is here to help ensure fair and accurate claim processing.</p>
            
            <div style='text-align: center; margin: 30px 0;'>
                <a href='mailto:support@lostfound.com' class='button'>Contact Support</a>
            </div>
            
            <div style='background: #fff3cd; padding: 15px; border-radius: 5px; margin: 20px 0; border-left: 4px solid #ffc107;'>
                <h4>💡 Tip:</h4>
                <p>Keep checking our found items section regularly, as new items are reported daily.</p>
            </div>
        </div>
        <div class='footer'>
            <p>LostFound Railway System | Helping passengers reconnect with their belongings</p>
            <p>© 2024 LostFound. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";
        }
    }
}
