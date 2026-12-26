using System.Net;
using System.Net.Mail;

namespace LocalLoop.Web.Services.ServiceHelper;

public class MailService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<MailService> _logger;

    public MailService(IConfiguration configuration, ILogger<MailService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task SendMail(string destinataire, string sujet, string texte)
    {
        var serveur = _configuration["Mail:Serveur"];

        if (string.IsNullOrWhiteSpace(serveur))
        {
            _logger.LogInformation("Mail pour {Destinataire} : {Sujet} - {Texte}", destinataire, sujet, texte);
            return;
        }

        try
        {
            using var client = new SmtpClient(serveur, _configuration.GetValue("Mail:Port", 587))
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(_configuration["Mail:Utilisateur"], _configuration["Mail:MotDePasse"])
            };

            await client.SendMailAsync(_configuration["Mail:Utilisateur"]!, destinataire, sujet, texte);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Le mail pour {Destinataire} n'a pas pu etre envoye.", destinataire);
        }
    }
}
