using FitnessAPI.Application.Interfaces;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;

namespace FitnessAPI.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly IConfiguration _config;

    public EmailService(IConfiguration config) => _config = config;

    private async Task SendAsync(string toEmail, string toName, string subject, string htmlBody)
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(
            _config["Email:SenderName"] ?? "FitnessAPI",
            _config["Email:SenderEmail"] ?? "noreply@fitnessapi.com"));
        message.To.Add(new MailboxAddress(toName, toEmail));
        message.Subject = subject;

        var builder = new BodyBuilder { HtmlBody = htmlBody };
        message.Body = builder.ToMessageBody();

        using var client = new SmtpClient();
        await client.ConnectAsync(
            _config["Email:SmtpHost"],
            int.Parse(_config["Email:SmtpPort"] ?? "587"),
            SecureSocketOptions.StartTls);

        await client.AuthenticateAsync(
            _config["Email:Username"],
            _config["Email:Password"]);

        await client.SendAsync(message);
        await client.DisconnectAsync(true);
    }

    public async Task SendEmailVerificationAsync(string email, string name, string token)
    {
        var baseUrl = _config["App:BaseUrl"] ?? "https://fitnessapi.com";
        var link = $"{baseUrl}/verify-email?email={Uri.EscapeDataString(email)}&token={token}";

        await SendAsync(email, name, "Verify Your Email - FitnessAPI", $@"
        <html><body style='font-family:Arial,sans-serif;max-width:600px;margin:auto;'>
            <div style='background:#1a1a2e;padding:30px;border-radius:10px 10px 0 0;text-align:center;'>
                <h1 style='color:#e94560;margin:0;'>💪 FitnessAPI</h1>
            </div>
            <div style='background:#f9f9f9;padding:30px;border-radius:0 0 10px 10px;'>
                <h2>Hello {name}!</h2>
                <p>Thank you for registering. Please verify your email address by clicking the button below:</p>
                <div style='text-align:center;margin:30px 0;'>
                    <a href='{link}' style='background:#e94560;color:#fff;padding:15px 30px;border-radius:5px;text-decoration:none;font-weight:bold;'>
                        Verify Email
                    </a>
                </div>
                <p style='color:#666;font-size:13px;'>This link expires in 24 hours. If you did not register, please ignore this email.</p>
            </div>
        </body></html>");
    }

    public async Task SendPasswordResetAsync(string email, string name, string token)
    {
        var baseUrl = _config["App:BaseUrl"] ?? "https://fitnessapi.com";
        var link = $"{baseUrl}/reset-password?email={Uri.EscapeDataString(email)}&token={token}";

        await SendAsync(email, name, "Reset Your Password - FitnessAPI", $@"
        <html><body style='font-family:Arial,sans-serif;max-width:600px;margin:auto;'>
            <div style='background:#1a1a2e;padding:30px;border-radius:10px 10px 0 0;text-align:center;'>
                <h1 style='color:#e94560;margin:0;'>💪 FitnessAPI</h1>
            </div>
            <div style='background:#f9f9f9;padding:30px;border-radius:0 0 10px 10px;'>
                <h2>Password Reset Request</h2>
                <p>Hi {name}, we received a request to reset your password. Click the button below to proceed:</p>
                <div style='text-align:center;margin:30px 0;'>
                    <a href='{link}' style='background:#e94560;color:#fff;padding:15px 30px;border-radius:5px;text-decoration:none;font-weight:bold;'>
                        Reset Password
                    </a>
                </div>
                <p style='color:#666;font-size:13px;'>This link expires in 2 hours. If you did not request this, please ignore this email.</p>
            </div>
        </body></html>");
    }

    public async Task SendWelcomeEmailAsync(string email, string name)
    {
        await SendAsync(email, name, "Welcome to FitnessAPI! 🎉", $@"
        <html><body style='font-family:Arial,sans-serif;max-width:600px;margin:auto;'>
            <div style='background:#1a1a2e;padding:30px;border-radius:10px 10px 0 0;text-align:center;'>
                <h1 style='color:#e94560;margin:0;'>💪 FitnessAPI</h1>
            </div>
            <div style='background:#f9f9f9;padding:30px;border-radius:0 0 10px 10px;'>
                <h2>Welcome, {name}! 🎉</h2>
                <p>Your account has been created successfully. Start your fitness journey today!</p>
                <ul>
                    <li>📋 Create personalized workout plans</li>
                    <li>🥗 Track your nutrition</li>
                    <li>📊 Monitor your progress</li>
                    <li>🏆 Earn achievements</li>
                </ul>
                <p>We're excited to have you on board!</p>
            </div>
        </body></html>");
    }

    public async Task SendMembershipConfirmationAsync(string email, string name, string planName, DateTime endDate)
    {
        await SendAsync(email, name, "Membership Confirmed - FitnessAPI", $@"
        <html><body style='font-family:Arial,sans-serif;max-width:600px;margin:auto;'>
            <div style='background:#1a1a2e;padding:30px;border-radius:10px 10px 0 0;text-align:center;'>
                <h1 style='color:#e94560;margin:0;'>💪 FitnessAPI</h1>
            </div>
            <div style='background:#f9f9f9;padding:30px;border-radius:0 0 10px 10px;'>
                <h2>Membership Confirmed! ✅</h2>
                <p>Hi {name}, your <strong>{planName}</strong> membership has been activated.</p>
                <div style='background:#e8f5e9;padding:15px;border-radius:5px;border-left:4px solid #4caf50;'>
                    <p style='margin:0;'><strong>Plan:</strong> {planName}</p>
                    <p style='margin:0;'><strong>Valid Until:</strong> {endDate:MMMM dd, yyyy}</p>
                </div>
                <p>Enjoy all the benefits of your membership. Stay fit! 💪</p>
            </div>
        </body></html>");
    }
}
