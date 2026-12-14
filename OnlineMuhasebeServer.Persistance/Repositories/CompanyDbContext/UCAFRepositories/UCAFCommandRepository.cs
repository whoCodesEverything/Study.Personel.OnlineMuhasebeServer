using OnlineMuhasebeServer.Domain.AppEntities.CompanyEntities;
using OnlineMuhasebeServer.Domain.Repositories.UCAFRepositories;
using OnlineMuhasebeServer.Persistance.Repositories.GenericRepositories.CompanyDbContext;

namespace OnlineMuhasebeServer.Persistance.Repositories.CompanyDbContext.UCAFRepositories
{
	public sealed class UCAFCommandRepository : CompanyDbCommandRepository<UniformChartOfAccount>, IUCAFCommandRepository
	{
	}

}
