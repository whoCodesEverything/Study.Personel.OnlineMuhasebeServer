using AutoMapper;
using Microsoft.EntityFrameworkCore;
using OnlineMuhasebeServer.Application.Features.AppFeatures.CompanyFeatures.Commands.CreateCompany;
using OnlineMuhasebeServer.Application.Services.AppServices;
using OnlineMuhasebeServer.Domain.AppEntities;
using OnlineMuhasebeServer.Domain.Repositories.AppDbContext.CompanyRepositories;
using OnlineMuhasebeServer.Domain.UnitOfWorks;
using OnlineMuhasebeServer.Persistance.Context;

namespace OnlineMuhasebeServer.Persistance.Services.AppServices
{
	public sealed class CompanyService : ICompanyService
	{

		//private static readonly Func<AppDbContext, string, Task<Company?>> GetCompanyByNameCompiled = EF.CompileAsyncQuery((AppDbContext context, string name) => context.Set<Company>().FirstOrDefault(p => p.Name == name));

		//private readonly AppDbContext _context;
		private readonly ICompanyCommandRepository _companyCommandRepository;
		private readonly ICompanyQueryRepository _companyQueryRepository;
		private readonly IAppUnitOfWork _appUnitOfWork;
		private readonly IMapper _mapper;

		public CompanyService(ICompanyCommandRepository companyCommandRepository, ICompanyQueryRepository companyQueryRepository, IAppUnitOfWork appUnitOfWork,IMapper mapper)
		{
			_companyCommandRepository = companyCommandRepository;
			_companyQueryRepository = companyQueryRepository;
			_appUnitOfWork = appUnitOfWork;
			_mapper = mapper;
		}

		//public CompanyService(AppDbContext context, IMapper mapper)
		//{
		//	_context = context;
		//	_mapper = mapper;
		//}

		public async Task CreateCompany(CreateCompanyCommand request, CancellationToken cancellationToken = default)
		{
			Company company = _mapper.Map<Company>(request);
			company.Id = Guid.NewGuid();

			company.Address ??= string.Empty;
			company.IdentityNumber ??= string.Empty;
			company.TaxDepartment ??= string.Empty;
			company.Tel ??= string.Empty;
			company.Email ??= string.Empty;

			await _companyCommandRepository.AddAsync(company, cancellationToken); // İsteğe bağlı olarak eklenebilir
			await _appUnitOfWork.SaveChangesAsync(cancellationToken);
		}

		public async Task<Company?> GetCompanyByName(string name)
		{
			return await _companyQueryRepository.GetFirstByExpression(p=>p.Name==name);
		}

		//public async Task MigrateCompanyDatabases()
		//{
		//	var companies = await _context.Set<Company>().ToListAsync();

		//	foreach (var company in companies)
		//	{
		//		// İsimlendirilmiş parametre kullanarak doğrudan 'company' parametresine gönderiyoruz
		//		var db = new CompanyDbContext(company: company);
		//		db.Database.Migrate();
		//	}
		//}


		public async Task MigrateCompanyDatabases()
		{
			var companies = await _companyQueryRepository.GetAll().ToListAsync();

			foreach (var company in companies)
			{
				try
				{

					// Hangi şirket için işlem yapıldığını konsola yazdıralım
					Console.WriteLine($"Migrating database for company: {company.Name ?? company.Id.ToString()}");


					Console.WriteLine($"Şirket: {company.Name} - Sunucu Adı: '{company.ServerName}' - Veritabanı: '{company.DatabaseName}'");
					var db = new CompanyDbContext(company: company);

					// Eğer bağlantı dizesinin ne olduğunu görmek isterseniz:
					// Console.WriteLine($"Connection String: {db.Database.GetConnectionString()}");

					db.Database.Migrate();

					Console.WriteLine($"Successfully migrated for: {company.Name}");

					
				}
				catch (Exception ex)
				{
					// Hangi şirkette hata alındığını ve detayını net görebilmek için:
					Console.WriteLine($"ERROR: Could not connect or migrate for company {company.Name}. Details: {ex.Message}");

					
					throw;
				}
			}
		}


	}
}
