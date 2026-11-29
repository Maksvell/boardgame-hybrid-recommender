using RazorLight;
using BusinessLogicLayer.Interfaces.IEmailServices;
using FluentEmail.Core;
using FluentEmail.Core.Models;
using BusinessLogicLayer.DTOs.Email;
using AutoMapper;

namespace BusinessLogicLayer.Services.EmailServices;

public class EmailService(IRazorLightEngine engine, IFluentEmail fluentEmail, IMapper mapper) : IEmailService
{
    public async Task SendEmailAsync<TViewModel>(string toEmail, TViewModel viewModel, string templateName, string subject, IEnumerable<EmailAttachmentFileDto>? emailAttachmentFile = null)
    {
        string letter;

        var cacheResult = engine.Handler.Cache.RetrieveTemplate(templateName);
        if(cacheResult.Success)
        {
            var templatePage = cacheResult.Template.TemplatePageFactory();
            letter = await engine.RenderTemplateAsync(templatePage, viewModel);
        }
        else
        {
            letter = await engine.CompileRenderAsync(templateName, viewModel);
        }

        letter = PreMailer.Net.PreMailer.MoveCssInline(letter, removeStyleElements: true).Html;

        var attachments = mapper.Map<List<Attachment>>(emailAttachmentFile);

        var logoBytes = await File.ReadAllBytesAsync("../BusinessLogicLayer/Assets/BGSLogo.jpg");

        var res = await fluentEmail
            .To(toEmail)
            .Subject(subject)
            .Body(letter, true)
            .Attach(new Attachment
            {
                Data = new MemoryStream(logoBytes),
                Filename = "BGS",
                ContentType = "image/jpg",
                ContentId = "LogoImage",
                IsInline = true
            })
            .Attach(attachments)
            .PlaintextAlternativeBody(letter)
            .SendAsync();
    }
}