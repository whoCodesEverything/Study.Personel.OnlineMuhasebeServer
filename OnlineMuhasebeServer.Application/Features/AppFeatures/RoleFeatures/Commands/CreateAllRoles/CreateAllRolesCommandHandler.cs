using OnlineMuhasebeServer.Application.Messaging;
using OnlineMuhasebeServer.Application.Services.AppServices;
using OnlineMuhasebeServer.Domain.AppEntities.Identity;
using OnlineMuhasebeServer.Domain.Roles;
using System.Collections;

namespace OnlineMuhasebeServer.Application.Features.AppFeatures.RoleFeatures.Commands.CreateAllRoles;

public sealed class CreateAllRolesCommandHandler : ICommandHandler<CreateAllRolesCommand, CreateAllRolesCommandResponse>
{

	private readonly IRoleServices _roleServices;

	public CreateAllRolesCommandHandler(IRoleServices roleServices)
	{
		_roleServices = roleServices;
	}

	public async Task<CreateAllRolesCommandResponse> Handle(CreateAllRolesCommand request, CancellationToken cancellationToken)
	{
		IList<AppRole> originalRoleList = RoleList.GetStaticRoles();

		IList<AppRole> newRoleList=new List<AppRole>();

		foreach (var role in originalRoleList)
		{
			AppRole checkRole = await _roleServices.GetById(role.Code);
			if (checkRole == null) newRoleList.Add(role);
		}
		await _roleServices.AddRangeAsync(newRoleList);
		return new();
	}
}
