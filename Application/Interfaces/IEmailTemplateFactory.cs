using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces;

public interface IEmailTemplateFactory
{
    string RenderAdminPasswordSetupEmail(string firstName, string setupUrl);
    string RenderUserInvitationEmail(string inviteUrl);
    string RenderWelcomeEmail(string firstName, string email);
}