
using Microsoft.EntityFrameworkCore;
using OnlineMuhasebeServer.Domain.Abstractions;
using OnlineMuhasebeServer.Domain.Repositories.GenericRepositories;
using System.Linq.Expressions;

namespace OnlineMuhasebeServer.Persistance.Repositories.GenericRepositories.CompanyDbContext
{
	public class CompanyDbQueryRepository<T> : IQueryGenericRepository<T> where T : Entity
	{
		private static readonly Func<Context.CompanyDbContext, Guid, bool, Task<T>>
			GetByIdCompiled = EF.CompileAsyncQuery((Context.CompanyDbContext context, Guid id, bool isTracking) =>
				isTracking == true
					? context.Set<T>().FirstOrDefault(p => p.Id == id)
					: context.Set<T>().AsNoTracking().FirstOrDefault(p => p.Id == id));

		private static readonly Func<Context.CompanyDbContext, bool, Task<T>>
			GetFirstCompiled = EF.CompileAsyncQuery((Context.CompanyDbContext context, bool isTracking) =>
				isTracking == true
					? context.Set<T>().FirstOrDefault()
					: context.Set<T>().AsNoTracking().FirstOrDefault());

		private static readonly Func<Context.CompanyDbContext, Expression<Func<T, bool>>, bool, Task<T>>
			GetFirstByExpressionCompiled = EF.CompileAsyncQuery((Context.CompanyDbContext context, Expression<Func<T, bool>> expression, bool isTracking) =>
				isTracking == true
					? context.Set<T>().FirstOrDefault(expression)
					: context.Set<T>().AsNoTracking().FirstOrDefault(expression));

		private Context.CompanyDbContext _context;
		public DbSet<T> Entity { get; set; }

		public void SetDbContextInstance(DbContext context)
		{
			_context = (Context.CompanyDbContext)context;
			Entity = _context.Set<T>();
		}

		public IQueryable<T> GetAll(bool isTracking = true)
		{
			var result = Entity.AsQueryable();
			if (!isTracking)
				result = result.AsNoTracking();
			return result;
		}

		//public async Task<T> GetById(Guid id, bool isTracking = true)
		//{
		//	// HATA DÜZELTİLDİ: Eksik olan istracking parametresi eklendi.
		//	return await GetByIdCompiled(_context, id, isTracking);
		//}

		public async Task<T> GetFirst(bool isTracking = true)
		{
			// isTracking parametresi compiled query'ye eklendi.
			return await GetFirstCompiled(_context, isTracking);
		}

		public async Task<T> GetFirstByExpression(Expression<Func<T, bool>> expression, bool isTracking = true)
		{
			// isTracking parametresi compiled query'ye eklendi.
			return await GetFirstByExpressionCompiled(_context, expression, isTracking);
		}

		public IQueryable<T> GetWhere(Expression<Func<T, bool>> expression, bool isTracking = true)
		{
			var result = Entity.Where(expression);
			if (!isTracking)
				result = result.AsNoTracking();
			return result;
		}

		public Task<T> GetById(string id, bool isTracking = true)
		{
			throw new NotImplementedException();
		}
	}
}