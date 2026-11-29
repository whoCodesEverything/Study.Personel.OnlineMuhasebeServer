using Moq;
using OnlineMuhasebeServer.Application.Features.AppFeatures.RoleFeatures.Commands.DeleteRole;
using OnlineMuhasebeServer.Application.Services.AppServices;
using OnlineMuhasebeServer.Domain.AppEntities.Identity;
using Shouldly;

namespace OnlineMuhasebeServer.Test.Features.AppFeatures.RoleFeatures.Commands
{
	public sealed class DeleteRoleCommandUnitTest
	{
		private readonly Mock<IRoleServices> _roleServicesMock;

		public DeleteRoleCommandUnitTest()
		{
			_roleServicesMock = new();
		}

		[Fact]
		public async Task AppRoleShouldNotBeNull()
		{
			_roleServicesMock.Setup(
				
				x=>x.GetById(It.IsAny<string>())).ReturnsAsync(new AppRole());
		}

		[Fact]
		public async Task DeleteRoleCommandResponseShouldNotBeNull()
		{
			var command = new DeleteRoleCommand(

				Id: "4f401b2a-6920-46ee-820c-5aecbcff6c81");

			_roleServicesMock.Setup(
				
				x=>x.GetById(It.IsAny<string>())).ReturnsAsync(new AppRole());

			var handler=new DeleteRoleCommandHandler(_roleServicesMock.Object);
			DeleteRoleCommandResponse response = await handler.Handle(command,default);
			response.ShouldNotBeNull();
			response.Message.ShouldNotBeEmpty();

		}
	}
}
