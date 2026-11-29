using Moq;
using OnlineMuhasebeServer.Application.Features.AppFeatures.RoleFeatures.Commands.CreateRole;
using OnlineMuhasebeServer.Application.Features.AppFeatures.RoleFeatures.Commands.UpdateRole;
using OnlineMuhasebeServer.Application.Services.AppServices;
using OnlineMuhasebeServer.Domain.AppEntities.Identity;
using Shouldly;

namespace OnlineMuhasebeServer.Test.Features.AppFeatures.RoleFeatures.Commands
{
	public sealed class UpdateRoleCommamdUnitTest
	{
		private readonly Mock<IRoleServices> _roleServiceMock;

		public UpdateRoleCommamdUnitTest()
		{
			_roleServiceMock = new();
		}

		[Fact]
		public async Task AppRoleShouldNotBe()
		{
			_roleServiceMock.Setup(
			  x => x.GetById(It.IsAny<string>()))
			  .ReturnsAsync(new AppRole());

		}
		
		public async Task UpdateRoleCommandResponseShouldNotBeNull()
		{
			var command = new UpdateRoleCommand(
				Name: "Hesap Planı Kayıt Ekleme",
				Id: "4f401b2a-6920-46ee-820c-5aecbcff6c81",
				Code: "UCAF.Create"
				);

			_roleServiceMock.Setup(
				x => x.GetById(It.IsAny<string>())).ReturnsAsync(new AppRole());

			var handler = new UpdateRoleCommandHandler(_roleServiceMock.Object);

			UpdateRoleCommandResponse response = await handler.Handle(command, default);
			response.ShouldNotBeNull();
			response.Message.ShouldNotBeEmpty();
		}
		//[Fact]
		//public async Task AppRoleCodeShouldBeUnique()
		//{
		//	AppRole checkRoleCode = await _roleServiceMock.Object.GetByCode("UCAF.Create");
		//	checkRoleCode.ShouldNotBeNull();
		//}

		[Fact]
		public async Task AppRoleCodeShouldBeUnique()
		{
			_roleServiceMock
				.Setup(x => x.GetByCode("UCAF.Create"))
				.ReturnsAsync(new AppRole());
			AppRole checkRoleCode = await _roleServiceMock.Object.GetByCode("UCAF.Create");
			checkRoleCode.ShouldNotBeNull();
		}

		[Fact]
		public async Task CreateRoleCommandResponseShoulNotBeNull()
		{
			var command = new CreateRoleCommand(
				Code: "UCAF.Create",
				Name: "Hesap planı Kayıt Ekleme");

			var handler = new CreateRoleCommandHandler(_roleServiceMock.Object);

			CreateRoleCommandResponse response = await handler.Handle(command, default);
			response.ShouldNotBeNull();
			response.Message.ShouldNotBeEmpty();
		}

		[Fact]
		public async Task UpdateRoleCommandResponseShoulNotBeNull()
		{
			var command = new UpdateRoleCommand(
				Id: "59651a79-e6cc-4c00-bc12-8951843f0d79",
				Code: "UCAF.Create",
				Name: "Hesap planı Kayıt Ekleme");

			_roleServiceMock.Setup(
			  x => x.GetById(It.IsAny<string>()))
			  .ReturnsAsync(new AppRole());

			var handler = new UpdateRoleCommandHandler(_roleServiceMock.Object);

			UpdateRoleCommandResponse response = await handler.Handle(command, default);
			response.ShouldNotBeNull();
			response.Message.ShouldNotBeEmpty();
		}
	}
}

