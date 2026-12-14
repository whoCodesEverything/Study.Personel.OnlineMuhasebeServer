
using AutoMapper;
using OnlineMuhasebeServer.Application.Features.CompanyFeatures.UCAFFeatures.Commands.CreateUCAF;
using OnlineMuhasebeServer.Application.Services.CompanyServices;
using OnlineMuhasebeServer.Domain;
using OnlineMuhasebeServer.Domain.AppEntities.CompanyEntities;
using OnlineMuhasebeServer.Domain.Repositories.UCAFRepositories;
using OnlineMuhasebeServer.Domain.UnitOfWorks;
using OnlineMuhasebeServer.Persistance.Context;

namespace OnlineMuhasebeServer.Persistance.Services.CompanyServices
{
	public sealed class UCAFService : IUCAFService
	{
		private readonly IUCAFCommandRepository _commandRepository;
		private readonly IUCAFQueryRepository _queryRepository;
		private readonly IContextService _contextService;
		private readonly ICompanyDbUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;
		private CompanyDbContext _context;

		public UCAFService(
			IUCAFCommandRepository commandRepository,
			IUCAFQueryRepository queryRepository,
			IContextService contextService,
			ICompanyDbUnitOfWork unitOfWork,
			IMapper mapper)
		{
			_commandRepository = commandRepository;
			_queryRepository = queryRepository;
			_contextService = contextService;
			_unitOfWork = unitOfWork;
			_mapper = mapper;
		}

		public async Task CreateUcafAsync(CreateUCAFCommand request, CancellationToken cancellationToken)
		{
			_context = (CompanyDbContext)_contextService.CreateDbContextInstance(request.CompanyId.ToString());
			_commandRepository.SetDbContextInstance(_context);
			_unitOfWork.SetDbContextInstance(_context);

			UniformChartOfAccount uniformChartOfAccount = _mapper.Map<UniformChartOfAccount>(request);
			uniformChartOfAccount.Id = Guid.NewGuid();

			await _commandRepository.AddAsync(uniformChartOfAccount, cancellationToken);
			await _unitOfWork.SaveChangesAsync(cancellationToken);
		}

		public async Task<UniformChartOfAccount> GetByCode(string code)
		{
			return await _queryRepository.GetFirstByExpression(p => p.Code == code);
		}
	}
}