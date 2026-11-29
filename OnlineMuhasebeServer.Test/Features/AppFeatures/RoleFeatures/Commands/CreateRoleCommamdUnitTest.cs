using Moq;
using OnlineMuhasebeServer.Application.Features.AppFeatures.RoleFeatures.Commands.CreateRole;
using OnlineMuhasebeServer.Application.Services.AppServices;
using OnlineMuhasebeServer.Domain.AppEntities.Identity;
using Shouldly;

namespace OnlineMuhasebeServer.Test.Features.AppFeatures.RoleFeatures.Commands
{
	public sealed class CreateRoleCommamdUnitTest
	{
		private readonly Mock<IRoleServices> _roleServiceMock;

		public CreateRoleCommamdUnitTest()
		{
			_roleServiceMock = new();
		}
		[Fact]
		public async Task AppRoleShouldBeNull()
		{
			AppRole appRole = await _roleServiceMock.Object.GetByCode("UCAF.Create");
			appRole.ShouldBeNull();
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
	}
}
