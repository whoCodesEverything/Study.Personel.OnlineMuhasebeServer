using OnlineMuhasebeServer.Domain.Abstractions;
using OnlineMuhasebeServer.Domain.Repositories.GenericRepositories.CompanyDbContext;
using System.Linq.Expressions;

namespace OnlineMuhasebeServer.Domain.Repositories.GenericRepositories
{
	public interface IQueryGenericRepository<T> :ICompanyDbRepository<T> where T : Entity
	{
		IQueryable<T> GetAll(bool isTracking=true);
		IQueryable<T> GetWhere(Expression<Func<T,bool>> expression, bool isTracking = true);
		Task<T> GetById(string id, bool isTracking = true);
		Task<T> GetFirstByExpression(Expression<Func<T,bool>>expression, bool isTracking = true);
		Task<T> GetFirst(bool isTracking = true);

	}
}
