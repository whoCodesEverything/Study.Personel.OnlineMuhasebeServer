using OnlineMuhasebeServer.Domain.AppEntities.CompanyEntities;
using OnlineMuhasebeServer.Domain.Repositories.GenericRepositories.CompanyDbContext;

namespace OnlineMuhasebeServer.Domain.Repositories.UCAFRepositories
{
	public interface IUCAFCommandRepository:ICompanyDbCommandRepository<UniformChartOfAccount>
	{
	}
}
