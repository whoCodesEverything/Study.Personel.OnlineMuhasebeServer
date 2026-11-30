using OnlineMuhasebeServer.Domain.Abstractions;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineMuhasebeServer.Domain.AppEntities;

public sealed class MainRole:Entity
{
	public string Title { get; set; }
	public bool IsRoleCreateByAdmin { get; set; }


	[ForeignKey("Company")]
	public Guid CompanyId { get; set; }

	public Company? Company { get; set; }

}
