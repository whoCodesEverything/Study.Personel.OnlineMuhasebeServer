using Moq;
using OnlineMuhasebeServer.Application.Features.AppFeatures.CompanyFeatures.Commands.CreateCompany;
using OnlineMuhasebeServer.Application.Services.AppServices;
using OnlineMuhasebeServer.Domain.AppEntities;
using Shouldly;

namespace OnlineMuhasebeServer.Test.Features.AppFeatures.CompanyFeatures.Comments
{
	public class CreateCompanyCommandUnitTest
	{

		private readonly Mock<ICompanyService> _companyService;

		public CreateCompanyCommandUnitTest()
		{
			_companyService = new();
		}

		[Fact]
		public async Task CompanyShouldBeNull()
		{
			Company company = await _companyService.Object.GetCompanyByName("Elvan Ltd Şti");
			company.ShouldBeNull();
		}

		[Fact]
		public async Task CreateCompanyCommandResponseShouldNotBeNull()
		{
			var command = new CreateCompanyCommand(
				Name: "Atakan Ltd Şti",
				ServerName: "localhost",
				DatabaseName: "AtakanMuhaseDb",
				UserId: "",
				Password: ""
				);
			var handler=new CreateCompanyCommandHandler(_companyService.Object);
			CreateCompanyCommandResponse response = await handler.Handle(command,default);
			response.ShouldNotBeNull();
			response.Message.ShouldNotBeEmpty();


		}
	}
}
