using BusinessLogicLayer.Helpers;
using BusinessLogicLayer.Interfaces.IEmailServices;
using BusinessLogicLayer.Services.EmailServices;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RazorLight;
using System.Net.Mail;
using System.Net;

namespace BusinessLogicLayer.Extensions;

public static class EmailExtensions
{
    public static IServiceCollection AddEmail(this IServiceCollection services, IConfiguration config)
    {
        string smtpServer = config["EmailSettings:SmtpServer"]!;
        int smtpPort = int.Parse(config["EmailSettings:SmtpPort"]!);
        string emailFrom = config["EmailSettings:EmailFrom"]!;
        string appPassword = config["EmailSettings:EmailPassword"]!;

        services.AddSingleton<IRazorLightEngine>(provider =>
        {
            var templatesFullPath = Directory.GetParent(Constants.EMAIL_HTML_TEMPLATES_PATH)!.FullName;

            return new RazorLightEngineBuilder()
                .UseFileSystemProject(templatesFullPath)
                .UseMemoryCachingProvider()
                .Build();
        });

        services.AddFluentEmail(emailFrom, Constants.EMAIL_FROM_NAME)
                .AddSmtpSender(new SmtpClient(smtpServer, smtpPort)
                 {
                     Credentials = new NetworkCredential(emailFrom, appPassword),
                     EnableSsl = true,
                 });

        services.AddScoped<IEmailService, EmailService>();

        services.AddRazorPages();

        return services;
    }
}