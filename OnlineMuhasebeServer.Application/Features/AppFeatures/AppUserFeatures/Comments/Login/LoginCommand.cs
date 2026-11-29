using OnlineMuhasebeServer.Application.Messaging;

namespace OnlineMuhasebeServer.Application.Features.AppFeatures.AppUserFeatures.Comments.Login
{
	public sealed record LoginCommand(
		string EmailOrUserName,
		string Password):ICommand<LoginCommandResponse>;
	
	
}
