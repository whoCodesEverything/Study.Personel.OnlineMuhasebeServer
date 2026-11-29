using MediatR;

namespace OnlineMuhasebeServer.Application.Features.CompanyFeatures.UCAFFeatures.Commands.CreateCompany
{
	public sealed class CreateCompanyCommand:IRequest<CreateCompanyCommandResponse>
	{
		public string Name { get; set; }
		public string ServerName { get; set; }
		public string DatabaseName { get; set; }
		public string UserId { get; set; }
		public string Password { get; set; }
	}
}
