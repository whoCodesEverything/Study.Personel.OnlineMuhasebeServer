using Moq;
using OnlineMuhasebeServer.Application.Services.AppServices;
using OnlineMuhasebeServer.Domain.AppEntities.Identity;

namespace OnlineMuhasebeServer.Test.Features.AppFeatures.RoleFeatures.Queries
{
	public sealed class GetAllRolesQueryUnitTest
	{
		private readonly Mock<IRoleServices> _roleServiceMock;

		public GetAllRolesQueryUnitTest()
		{
			_roleServiceMock = new();
		}

		[Fact]

		public async Task GetAllRolesQueryResponseShouldNotBeNull()
		{
			_roleServiceMock.Setup(
				x => x.GetAllRolesAsync()).ReturnsAsync(new List<AppRole>());
			
		}
	}
}
