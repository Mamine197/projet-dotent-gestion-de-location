using System.Net;
using System.Net.Mail;
using gestionlocation.Models;
using Microsoft.Extensions.Options;

namespace gestionlocation.Services
{
    public class EmailService
    {
        private readonly EmailSettings _emailSettings;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IOptions<EmailSettings> emailSettings, ILogger<EmailService> logger)
        {
            _emailSettings = emailSettings.Value;
            _logger = logger;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body, byte[]? attachmentData = null, string? attachmentName = null)
        {
            try
            {
                using var smtpClient = new SmtpClient(_emailSettings.SmtpHost, _emailSettings.SmtpPort)
                {
                    EnableSsl = true,
                    Credentials = new NetworkCredential(_emailSettings.Username, _emailSettings.Password)
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(_emailSettings.SenderEmail, _emailSettings.SenderName),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };

                mailMessage.To.Add(toEmail);

                if (attachmentData != null && !string.IsNullOrEmpty(attachmentName))
                {
                    using (var ms = new MemoryStream(attachmentData))
                    {
                        var attachment = new Attachment(ms, attachmentName, "application/pdf");
                        mailMessage.Attachments.Add(attachment);

                        // Send requires stream to be open, so we await inside the using block
                        await smtpClient.SendMailAsync(mailMessage);
                    }
                }
                else
                {
                    await smtpClient.SendMailAsync(mailMessage);
                }
                
                _logger.LogInformation($"Email sent successfully to {toEmail}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error sending email to {toEmail}");
            }
        }

        public async Task SendLocationConfirmationAsync(Location location, byte[]? pdfContent = null)
        {
            if (location.Client == null || string.IsNullOrEmpty(location.Client.Email))
                return;

            var subject = $"Confirmation de réservation - LOC-{location.Id:D6}";
            
            var body = $@"
                <html>
                <body style='font-family: Arial, sans-serif;'>
                    <h2 style='color: #0066cc;'>Confirmation de Réservation</h2>
                    <p>Bonjour <strong>{location.Client.Nom} {location.Client.Prenom}</strong>,</p>
                    
                    <p>Votre réservation a été confirmée avec succès.</p>
                    
                    <div style='background-color: #f5f5f5; padding: 15px; border-radius: 5px; margin: 20px 0;'>
                        <h3 style='margin-top: 0;'>Détails de la réservation</h3>
                        <p><strong>Numéro:</strong> LOC-{location.Id:D6}</p>
                        <p><strong>Véhicule:</strong> {location.Vehicule?.Marque} {location.Vehicule?.Modele}</p>
                        <p><strong>Immatriculation:</strong> {location.Vehicule?.Immatriculation}</p>
                        <p><strong>Période:</strong> Du {location.DateDebut:dd/MM/yyyy} au {location.DateFin:dd/MM/yyyy}</p>
                        <p><strong>Prix total:</strong> {location.PrixTotal:C2}</p>
                    </div>
                    
                    <p>Vous trouverez votre contrat de location en pièce jointe.</p>

                    <p>Merci de votre confiance !</p>
                    
                    <p style='color: #666; font-size: 12px; margin-top: 30px;'>
                        Gestion Location<br/>
                        Cet email est envoyé automatiquement, merci de ne pas y répondre.
                    </p>
                </body>
                </html>";

            var targetEmail = location.Client.User?.Email ?? location.Client.Email;
            
            if (!string.IsNullOrEmpty(targetEmail))
            {
                var fileName = $"Contrat_LOC-{location.Id:D6}.pdf";
                await SendEmailAsync(targetEmail, subject, body, pdfContent, fileName);
            }
        }

        public async Task SendReminderAsync(Location location, string reminderType)
        {
            if (location.Client == null || string.IsNullOrEmpty(location.Client.Email))
                return;

            string subject;
            string message;

            if (reminderType == "start")
            {
                subject = "Rappel - Votre location commence demain";
                message = $@"
                    <html>
                    <body style='font-family: Arial, sans-serif;'>
                        <h2 style='color: #0066cc;'>Rappel de Location</h2>
                        <p>Bonjour <strong>{location.Client.Nom} {location.Client.Prenom}</strong>,</p>
                        
                        <p>Nous vous rappelons que votre location commence <strong>demain</strong>.</p>
                        
                        <div style='background-color: #fff3cd; padding: 15px; border-radius: 5px; margin: 20px 0;'>
                            <p><strong>Véhicule:</strong> {location.Vehicule?.Marque} {location.Vehicule?.Modele}</p>
                            <p><strong>Date de début:</strong> {location.DateDebut:dd/MM/yyyy}</p>
                            <p><strong>Heure de prise en charge:</strong> 9h00</p>
                        </div>
                        
                        <p>À bientôt !</p>
                        
                        <p style='color: #666; font-size: 12px; margin-top: 30px;'>Gestion Location</p>
                    </body>
                    </html>";
            }
            else // end reminder
            {
                subject = "Rappel - Votre location se termine demain";
                message = $@"
                    <html>
                    <body style='font-family: Arial, sans-serif;'>
                        <h2 style='color: #0066cc;'>Rappel de Retour</h2>
                        <p>Bonjour <strong>{location.Client.Nom} {location.Client.Prenom}</strong>,</p>
                        
                        <p>Nous vous rappelons que votre location se termine <strong>demain</strong>.</p>
                        
                        <div style='background-color: #fff3cd; padding: 15px; border-radius: 5px; margin: 20px 0;'>
                            <p><strong>Véhicule:</strong> {location.Vehicule?.Marque} {location.Vehicule?.Modele}</p>
                            <p><strong>Date de fin:</strong> {location.DateFin:dd/MM/yyyy}</p>
                            <p><strong>Heure de retour:</strong> Avant 18h00</p>
                        </div>
                        
                        <p>Merci de restituer le véhicule dans l'état dans lequel vous l'avez reçu.</p>
                        
                        <p style='color: #666; font-size: 12px; margin-top: 30px;'>Gestion Location</p>
                    </body>
                    </html>";
            }

            await SendEmailAsync(location.Client.Email, subject, message);
        }
    }
}
