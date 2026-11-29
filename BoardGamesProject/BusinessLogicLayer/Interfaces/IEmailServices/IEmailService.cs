using BusinessLogicLayer.DTOs.Email;
using DataAccessLayer.Entities;

namespace BusinessLogicLayer.Interfaces.IEmailServices;

public interface IEmailService
{
    public Task SendEmailAsync<TViewModel>(string toEmail, TViewModel viewModel, string templateName, string subject, IEnumerable<EmailAttachmentFileDto>? emailAttachmentFile = null);
}