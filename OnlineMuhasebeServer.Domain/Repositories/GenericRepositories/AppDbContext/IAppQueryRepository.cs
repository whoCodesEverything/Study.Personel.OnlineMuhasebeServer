using OnlineMuhasebeServer.Domain.Abstractions;

namespace OnlineMuhasebeServer.Domain.Repositories.GenericRepositories.AppDbContext;

	public interface IAppQueryRepository<T>:IQueryGenericRepository<T> where T:Entity
	{

	}

