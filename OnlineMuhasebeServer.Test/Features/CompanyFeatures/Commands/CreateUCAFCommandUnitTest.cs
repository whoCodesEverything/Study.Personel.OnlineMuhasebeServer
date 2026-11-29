using Moq;
using OnlineMuhasebeServer.Application.Features.CompanyFeatures.UCAFFeatures.Commands.CreateUCAF;
using OnlineMuhasebeServer.Application.Services.CompanyServices;
using OnlineMuhasebeServer.Domain.AppEntities.CompanyEntities;
using Shouldly;

namespace OnlineMuhasebeServer.Test.Features.CompanyFeatures.Commands
{
	public sealed class CreateUCAFCommandUnitTest
	{
		private readonly Mock<IUCAFService> _ucafService;

		public CreateUCAFCommandUnitTest()
		{
			_ucafService = new();
		}
		[Fact]
		public async Task UCAFShouldBeNull() {

			UniformChartOfAccount ucaf = await _ucafService.Object.GetByCode("100.01.001");
			ucaf.ShouldBeNull();
		}

	
	[Fact]
		public async Task CreateUCAFCommandResponseShouldNotBeNull()
		{

			var command = new CreateUCAFCommand(
				Code: "100.01.001",
				Name: "TL Kasa",
				Type: "M",
				CompanyId: "1470079a-7b2f-45d7-bf27-106071697b0e");
			var handler = new CreateUCAFCommandHandler(_ucafService.Object);
			CreateUCAFCommandResponse response = await handler.Handle(command, default);
			response.ShouldNotBeNull();
			response.Message.ShouldNotBeEmpty();
		}
	}

}
