namespace ASPTrainingAttendance.Services
{
    public interface IEmailService
    {
        Task<bool> SendPasswordResetEmailAsync(string toEmail, string resetLink, string userName);
        Task<bool> SendEmailAsync(string toEmail, string subject, string body);
    }

    public class EmailService : IEmailService
    {
        private readonly ILogger<EmailService> _logger;
        private readonly IConfiguration _configuration;

     public EmailService(ILogger<EmailService> logger, IConfiguration configuration)
        {
            _logger = logger;
          _configuration = configuration;
        }

     public async Task<bool> SendPasswordResetEmailAsync(string toEmail, string resetLink, string userName)
        {
  var subject = "Password Reset Request - ASP Training Attendance";
   
        var body = $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
.container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: white; padding: 30px; text-align: center; border-radius: 10px 10px 0 0; }}
        .content {{ background: #f9fafb; padding: 30px; border-radius: 0 0 10px 10px; }}
        .button {{ display: inline-block; padding: 14px 28px; background: #6366f1; color: white; text-decoration: none; border-radius: 8px; font-weight: 600; margin: 20px 0; }}
        .footer {{ margin-top: 30px; padding-top: 20px; border-top: 1px solid #e5e7eb; text-align: center; color: #6b7280; font-size: 14px; }}
        .warning {{ background: #fef2f2; border-left: 4px solid #ef4444; padding: 12px; margin: 20px 0; color: #991b1b; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>?? Password Reset Request</h1>
        </div>
        <div class='content'>
    <p>Hello <strong>{userName}</strong>,</p>
            
 <p>We received a request to reset your password for your ASP Training Attendance account.</p>
  
            <p>Click the button below to reset your password:</p>
        
            <p style='text-align: center;'>
     <a href='{resetLink}' class='button'>Reset Password</a>
          </p>
            
  <p>Or copy and paste this link into your browser:</p>
            <p style='word-break: break-all; background: white; padding: 10px; border-radius: 5px; font-size: 12px;'>{resetLink}</p>
          
<div class='warning'>
     <strong>?? Important:</strong> This link will expire in 30 minutes for security reasons.
            </div>
            
      <p>If you didn't request this password reset, please ignore this email or contact support if you have concerns.</p>
         
            <p>Best regards,<br>
  <strong>ASP Training Attendance Team</strong></p>
        </div>
        <div class='footer'>
 <p>This is an automated message, please do not reply to this email.</p>
     <p>&copy; 2024 ASP Training Attendance System. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";

        return await SendEmailAsync(toEmail, subject, body);
        }

        public async Task<bool> SendEmailAsync(string toEmail, string subject, string body)
        {
            try
            {
                // TODO: Implement actual email sending using SMTP, SendGrid, or other email service
                // For now, we'll log the email content for development purposes

          _logger.LogInformation("===== EMAIL SENT =====");
          _logger.LogInformation($"To: {toEmail}");
                _logger.LogInformation($"Subject: {subject}");
       _logger.LogInformation($"Body Length: {body.Length} characters");
                _logger.LogInformation("====================");

           // In production, implement actual email sending here
// Example with SMTP:
       /*
      using var smtpClient = new SmtpClient(_configuration["Email:SmtpServer"])
                {
           Port = int.Parse(_configuration["Email:SmtpPort"]),
         Credentials = new NetworkCredential(
       _configuration["Email:Username"], 
     _configuration["Email:Password"]),
             EnableSsl = true,
                };

                var mailMessage = new MailMessage
             {
  From = new MailAddress(_configuration["Email:FromAddress"], _configuration["Email:FromName"]),
                Subject = subject,
      Body = body,
        IsBodyHtml = true,
   };
              mailMessage.To.Add(toEmail);

 await smtpClient.SendMailAsync(mailMessage);
       */

           // Simulate async operation
                await Task.Delay(100);

   return true;
         }
       catch (Exception ex)
   {
    _logger.LogError(ex, $"Failed to send email to {toEmail}");
   return false;
     }
      }
    }
}
