namespace Salon.Infrastructure.Persistence.Repositories
{
    using AutoMapper;
    using AutoMapper.QueryableExtensions;
    using global::Salon.Application.Employees;
    using global::Salon.Application.Employees.Queries.Common;
    using global::Salon.Application.Employees.Queries.Details;
    using global::Salon.Application.Employees.Queries.EmployeeCertifications;
    using global::Salon.Application.Employees.Queries.EmployeeDropdown;
    using global::Salon.Application.Employees.Queries.GetEmployeesCertifications;
    using global::Salon.Application.Employees.Queries.GetEmployeeSkills;
    using global::Salon.Application.Employees.Queries.GetEmployeeSkillsById;
    using global::Salon.Application.Services.Queries.Common;
     
    using global::Salon.Domain.Factories.Employees.EmployeeSkillFactory;
    using global::Salon.Domain.Factories.EmployeeService;
    using global::Salon.Domain.Models.Employees;
    using global::Salon.Domain.Models.Portfolio;
 
    using global::Salon.Infrastructure.Persistence.Common;
    using Microsoft.EntityFrameworkCore;
  
    using SharedKernel.Models;
    using SharedKernel.Results; 
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    internal class EmployeeRepository : 
        DataRepository<SalonDbContext, Employee>, IEmployeeRepository
    {
        private readonly IEmployeeSkillFactory employeeSkillFactory;
        private readonly IMapper mapper;  
        public EmployeeRepository(
            SalonDbContext db,
            IEmployeeSkillFactory employeeSkillFactory,
            IMapper mapper) : base(db)
        {
            this.mapper = mapper;
            this.employeeSkillFactory = employeeSkillFactory;
        } 
           
        public async Task<Result<Employee>> Find(
            int id, 
            CancellationToken cancellationToken = default)
        {
            var employee = await All()
                .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

            return employee is null ? 
                Result<Employee>.Failure(
                    Error.NotFound("Employee.NotFound", "Employee not found.")) : 
                Result<Employee>.Success(employee);
        }

        public async Task<Result<Employee>> FindByUserId(
            int userId, 
            CancellationToken cancellationToken = default)
        {
            var employee = await All().FirstOrDefaultAsync(e => 
                e.UserId == userId, cancellationToken);

            return employee is null ? 
                Result<Employee>.Failure(
                    Error.NotFound("Employee.NotFound", "Employee not found.")) : 
                Result<Employee>.Success(employee);
        }

        public async Task<Result<IEnumerable<TOutputModel>>> GetListings<TOutputModel>(
            Specification<Employee> specification, 
            int skip = 0, 
            int take = int.MaxValue, 
            CancellationToken cancellationToken = default)
        {
            var listings = await mapper.ProjectTo<TOutputModel>(
                All().Where(specification)).Skip(skip).Take(take)
                .ToListAsync(cancellationToken);

            return Result<IEnumerable<TOutputModel>>.Success(listings);
        }
         
        public async Task<Result<EmployeeDetailsOutputModel>> GetDetails(
            int id,
            CancellationToken cancellationToken = default)
        {
            var employee = await Data.Employees
                .AsNoTracking()
                .AsSplitQuery()
                .Include(e => e.Skills)
                .Include(e => e.Certifications)
                .FirstOrDefaultAsync(e => e.UserId == id, cancellationToken);

            if (employee is null)
                return Result<EmployeeDetailsOutputModel>.Failure(
                    Error.NotFound("Employee.NotFound", "Employee details not found."));

            var location = employee.LocationId.HasValue
                ? await Data.Locations
                    .AsNoTracking()
                    .FirstOrDefaultAsync(
                        l => l.Id == employee.LocationId.Value, 
                        cancellationToken)
                : null;

            var output = mapper.Map<EmployeeDetailsOutputModel>(employee); 

            if (location is not null) 
                output.Location = mapper.Map<LocationOutputModel>(location); 
             
            return Result<EmployeeDetailsOutputModel>.Success(output);
        }

        public async Task<Result<int>> Total(
            Specification<Employee> specification, 
            CancellationToken cancellationToken = default)
                => Result<int>.Success(
                    await All().Where(specification)
                        .CountAsync(cancellationToken));

        public async Task Save(
            Employee employee, 
            CancellationToken cancellationToken = default)
        {
            Console.WriteLine($"[EmployeeRepository] Save " +
                $"CALLED Id={employee.Id} UserId={employee.UserId}");

            if (employee.Id == 0) 
                Data.Employees.Add(employee);

            else 
                Data.Employees.Update(employee);

            await Data.SaveChangesAsync(cancellationToken);

            Console.WriteLine($"[EmployeeRepository] SaveChanges DONE  " +
                $"NewId={employee.Id} UserId={employee.UserId}");
        }

        public async Task<Result<IEnumerable<ServiceOutputModel>>> GetEmployeeServices(
            int employeeId,
            CancellationToken cancellationToken)
        {
            var services = await Data.EmployeeServices
                .Where(es => es.EmployeeId == employeeId)
                .Select(es => es.Service)
                .ProjectTo<ServiceOutputModel>(mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);

            return Result<IEnumerable<ServiceOutputModel>>.Success(services);
        }

        public async Task<Result> AssignEmployeeToService(
            int employeeId, 
            int serviceId, 
            CancellationToken cancellationToken)
        {
            if (!await Data.EmployeeServices
                .AnyAsync(es => es.EmployeeId == employeeId && 
                    es.ServiceId == serviceId, cancellationToken))
            { 
                var employeeService = new EmployeeServiceFactory()
                    .WithEmployeeId(employeeId)
                    .WithServiceId(serviceId)
                    .Build();

                await Data.SaveChangesAsync(cancellationToken);
            }
            return Result.Success();
        }

        public async Task<Result> RemoveEmployeeFromService(
            int employeeId, int serviceId, 
            CancellationToken cancellationToken)
        {
            var entity = await Data.EmployeeServices
                .FirstOrDefaultAsync(
                    es => es.EmployeeId == employeeId && 
                        es.ServiceId == serviceId, 
                    cancellationToken);

            if (entity != null)
            {
                Data.EmployeeServices.Remove(entity);
                await Data.SaveChangesAsync(cancellationToken);
            }
            return Result.Success();
        }

        public async Task<EmployeeSkillsByIdOutputModel> GetEmployeeSkillsById(
            int employeeId,
            int page,
            int pageSize,
            string? search,
            CancellationToken cancellationToken)
        {
            var query = Data.EmployeeSkills
                .AsNoTracking()
                .Where(s => s.EmployeeId == employeeId);

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(s =>
                    s.SkillName.Contains(search));
            }

            var skills = await query
                .OrderBy(s => s.SkillName)
                .ThenBy(s => s.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize + 1)
                .Select(s => new EmployeeSkillDto
                {
                    Id = s.Id,
                    EmployeeId = s.EmployeeId,
                    SkillName = s.SkillName,
                    SkillLevel = s.SkillLevel,
                    VerifiedByEmployeeId = s.VerifiedByEmployeeId,
                    VerifiedAt = s.VerifiedAt
                })
                .ToListAsync(cancellationToken);

            var hasNextPage = skills.Count > pageSize;

            if (hasNextPage)
            {
                skills.RemoveAt(skills.Count - 1);
            }

            return new EmployeeSkillsByIdOutputModel(
                skills,
                page,
                pageSize,
                hasNextPage);
        }

        public async Task<Result> DeleteSkills(
            int employeeId, 
            List<int> skillIds, 
            CancellationToken cancellationToken)
        {
            var entities = await Data.EmployeeSkills
                .Where(s => s.EmployeeId == employeeId && skillIds.Contains(s.Id))
                .ToListAsync(cancellationToken);
            
            Data.EmployeeSkills.RemoveRange(entities);

            await Data.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
         
        public async Task<EmployeeCertificationsOutputModel> GetEmployeeCertifications(
            int page,
            int pageSize,
            string? search,
            CancellationToken cancellationToken)
        {
            var query = Data.EmployeeCertifications
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(c =>
                    c.Title.Contains(search) ||
                    c.Employee.FirstName.Contains(search) ||
                    c.Employee.LastName.Contains(search));
            }

            var certifications = await query
                .OrderBy(c => c.Title)
                .ThenBy(c => c.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize + 1)
                .Select(c => new Application
                    .Employees
                    .Queries
                    .GetEmployeesCertifications
                    .EmployeeCertificationOutputModel
                {
                    Id = c.Id,
                    FirstName = c.Employee.FirstName,
                    LastName = c.Employee.LastName,
                    Title = c.Title,
                    Issuer = c.Issuer,
                    CertificateNumber = c.CertificateNumber,
                    IssuedAt = c.IssuedAt,
                    ExpiresAt = c.ExpiresAt,
                    DocumentUrl = c.DocumentUrl,
                    IsVerified = c.IsVerified
                })
                .ToListAsync(cancellationToken);

            var hasNextPage = certifications.Count > pageSize;

            if (hasNextPage)
            {
                certifications.RemoveAt(certifications.Count - 1);
            }

            return new EmployeeCertificationsOutputModel(
                certifications,
                page,
                pageSize,
                hasNextPage); 
        }

        public async Task<EmployeeCertificationsOutputModel> GetEmployeeCertificationsById(
            int employeeId,
            int page,
            int pageSize,
            string? search,
            CancellationToken cancellationToken)
        {
            var query = Data.EmployeeCertifications
                .AsNoTracking()
                .Where(c => c.EmployeeId == employeeId);

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(c =>
                    c.Title.Contains(search) ||
                    (c.Issuer != null && c.Issuer.Contains(search)) ||
                    (c.CertificateNumber != null && c.CertificateNumber.Contains(search)));
            }

            var certifications = await query
                .OrderBy(c => c.Title)
                .ThenBy(c => c.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize + 1)
                .Select(c => new Application
                    .Employees
                    .Queries
                    .GetEmployeesCertifications
                    .EmployeeCertificationOutputModel
                {
                    Id = c.Id,
                    FirstName = c.Employee.FirstName,
                    LastName = c.Employee.LastName,
                    Title = c.Title,
                    Issuer = c.Issuer,
                    CertificateNumber = c.CertificateNumber,
                    IssuedAt = c.IssuedAt,
                    ExpiresAt = c.ExpiresAt,
                    DocumentUrl = c.DocumentUrl,
                    IsVerified = c.IsVerified
                })
                .ToListAsync(cancellationToken);

            var hasNextPage = certifications.Count > pageSize;

            if (hasNextPage)
            {
                certifications.RemoveAt(certifications.Count - 1);
            }

            return new EmployeeCertificationsOutputModel(
                certifications,
                page,
                pageSize,
                hasNextPage);
        }

        public async Task<EmployeeSkillsOutputModel> GetEmployeeSkills(
            int page,
            int pageSize,
            string? search,
            CancellationToken cancellationToken)
        {
            var query = Data.EmployeeSkills
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(s =>
                    s.SkillName.Contains(search));
            }

            var skills = await query
                .OrderBy(s => s.SkillName)
                .ThenBy(s => s.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize + 1)
                .Select(s => new Application.Employees.Queries.GetEmployeeSkills.EmployeeSkillOutputModel
                {
                    Id = s.Id,
                    EmployeeId = s.EmployeeId,
                    FirstName = s.Employee.FirstName,
                    LastName = s.Employee.LastName,
                    SkillName = s.SkillName,
                    SkillLevel = s.SkillLevel
                })
                .ToListAsync(cancellationToken);

            var hasNextPage = skills.Count > pageSize;

            if (hasNextPage)
            {
                skills.RemoveAt(skills.Count - 1);
            }

            return new EmployeeSkillsOutputModel(
                skills,
                page,
                pageSize,
                hasNextPage);
        }

        public async Task<Result> AddCertification( 
            EmployeeCertification certification,
            CancellationToken cancellationToken)
        {
            var employeeExists = await Data.Employees
                .AnyAsync(e => e.Id == certification.EmployeeId, cancellationToken);

            if (!employeeExists)
                return Result.Failure(
                    Error.NotFound("Employee.NotFound", "Employee not found."));

            await Data.EmployeeCertifications.AddAsync(   //Employee is agregate root thats why employee.cert.add..
                certification,
                cancellationToken);

            await Data.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }

        public async Task<Result<EmployeeCertification>> UpdateEmployeeCertification(
            int employeeId,
            int certificationId,
            CertificationInputModel input,
            CancellationToken cancellationToken)
        {
            var certification = await Data.EmployeeCertifications
                .FirstOrDefaultAsync(
                    c => c.Id == certificationId &&
                         c.EmployeeId == employeeId,
                    cancellationToken);

            if (certification is null)
                return Result<EmployeeCertification>.Failure();

            certification.Update(
                input.Title,
                input.Issuer,
                input.CertificateNumber,
                input.IssuedAt,
                input.ExpiresAt,
                input.DocumentUrl,
                input.IsVerified);

            await Data.SaveChangesAsync(cancellationToken);

            return Result<EmployeeCertification>.Success(certification);
        }

        public async Task<bool> AddSkillAsync(
            int employeeId,
            string skillName,
            int skillLevel,
            CancellationToken cancellationToken)
        {
            var employee = await Data.Employees
                .FirstOrDefaultAsync(
                    e => e.Id == employeeId,
                    cancellationToken);

            if (employee is null)
                return false;

            var skill = employeeSkillFactory
                .WithEmployeeId(employeeId)
                .WithSkillName(skillName)
                .WithSkillLevel(skillLevel)
                .Build();

            employee.AddSkill(skill);

            await Data.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<bool> UpdateSkillAsync(
            int employeeId,
            int skillId,
            string skillName,
            int skillLevel,
            CancellationToken cancellationToken)
        {
            var skill = await Data.EmployeeSkills
                .FirstOrDefaultAsync(
                    s => s.Id == skillId && s.EmployeeId == employeeId,
                    cancellationToken);

            if (skill is null)
                return false;

            skill.Update(
                skillName: skillName,
                skillLevel: skillLevel,
                verifiedByEmployeeId: null,
                verifiedAt: null);

            await Data.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<Result> DeleteCertifications(
            int employeeId, 
            List<int> certIds, 
            CancellationToken cancellationToken)
        {
            var entities = await Data.EmployeeCertifications
                .Where(c => c.EmployeeId == employeeId && certIds.Contains(c.Id))
                .ToListAsync(cancellationToken);
            
            Data.EmployeeCertifications.RemoveRange(entities);

            await Data.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }

        public async Task<Result<IEnumerable<EmployeeOutputModel>>> GetServiceEmployees(
            int serviceId,
            CancellationToken cancellationToken)
        {
            var employees = await Data.EmployeeServices
                .Where(es => es.ServiceId == serviceId)
                .Select(es => es.Employee)
                .ProjectTo<EmployeeOutputModel>(mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);

            return Result<IEnumerable<EmployeeOutputModel>>.Success(employees);
        }

        public async Task<Result<IEnumerable<EmployeeDropdownModel>>> GetDropdownListings(
            string? firstName,
            string? lastName,
            int skip = 0,
            int take = int.MaxValue,
            CancellationToken cancellationToken = default)
        {
            var query = Data.Employees.Where(e => e.RoleId > 1);
            Console.WriteLine($"Skip: {skip}, Take: {take}, query: {query.Count()}");
            if (!string.IsNullOrWhiteSpace(firstName))
            {
                query = query.Where(e =>
                    e.FirstName.Contains(firstName.Trim()));
            }

            if (!string.IsNullOrWhiteSpace(lastName))
            {
                query = query.Where(e =>
                    e.LastName.Contains(lastName.Trim()));
            } 
             var employees = await mapper
                .ProjectTo<EmployeeDropdownModel>(query)
                .OrderBy(e => e.FirstName)
                .ThenBy(e => e.LastName)
                .Skip(skip)
                .Take(take)
                .ToListAsync(cancellationToken);

            return Result<IEnumerable<EmployeeDropdownModel>>.Success(employees);
        }

        public async Task<Result<IEnumerable<PortfolioItem>>> GetByEmployeeIdAsync(
            int employeeId,
            string? search,
            int skip,
            int take,
            CancellationToken cancellationToken)
        {
            var query = this.Data.PortfolioItems
                .AsNoTracking()
                .Where(x => x.EmployeeId == employeeId);

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(x =>
                    x.Title.Contains(search) ||
                    x.Description.Contains(search));
            }

            var items = await query
                .OrderByDescending(x => x.ServiceDate)
                .ThenByDescending(x => x.Id)
                .Skip(skip)
                .Take(take)
                .ToListAsync(cancellationToken);

            return Result<IEnumerable<PortfolioItem>>.Success(items);
        }

        public async Task<Result<PortfolioItem>> GetByIdAndEmployeeIdAsync(
            int id,
            int employeeId,
            CancellationToken cancellationToken)
        {
            var item = await this.Data.PortfolioItems
                .FirstOrDefaultAsync(
                    x => x.Id == id && x.EmployeeId == employeeId,
                    cancellationToken); 

            return Result<PortfolioItem>.Success(item);
        }

        public async Task<Result> AddAsync(
            PortfolioItem item,
            CancellationToken cancellationToken)
        {
            await Data.PortfolioItems.AddAsync(
                item,
                cancellationToken); 
            await Data.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }

        public async Task<Result> Delete(
            PortfolioItem item,
            CancellationToken cancellationToken)
        {
            Data.PortfolioItems.Remove(item); 
            await Data.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }

        public async Task<Result> UpdateAsync(
            PortfolioItem item,
            CancellationToken cancellationToken)
        {
            Data.PortfolioItems.Update(item); 
            await Data.SaveChangesAsync(cancellationToken); 

            return Result.Success();
        }

    }
}
