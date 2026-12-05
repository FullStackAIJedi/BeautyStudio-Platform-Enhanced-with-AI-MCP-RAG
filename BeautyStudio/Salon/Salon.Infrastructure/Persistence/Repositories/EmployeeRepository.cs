namespace Salon.Infrastructure.Persistence.Repositories
{
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;
    using System.Collections.Generic;

    using Microsoft.EntityFrameworkCore;

    using AutoMapper;
    using AutoMapper.QueryableExtensions;

    using global::Salon.Application.Employees;
    using global::Salon.Application.Employees.Commands.AddSkills;
    using global::Salon.Application.Employees.Commands.AddCertifications;
 
    using global::Salon.Application.Employees.Queries.Common;
    using global::Salon.Application.Services.Queries.Common;
    using global::Salon.Application.Employees.Queries.Details;

    using global::Salon.Domain.Models.Employees;
    using global::Salon.Domain.Factories.EmployeeService;
 
    using global::Salon.Infrastructure.Persistence.Common;
 
    using SharedKernel.Models;
    using SharedKernel.Results; 
 
    internal class EmployeeRepository : 
        DataRepository<SalonDbContext, Employee>, IEmployeeRepository
    {
        private readonly IMapper mapper;  
        public EmployeeRepository(
            SalonDbContext db, 
            IMapper mapper) : base(db) => 
            this.mapper = mapper; 
         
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
            var employee = await this.All()
                .FirstOrDefaultAsync(e => e.UserId == userId, cancellationToken);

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

        //public async Task<Result<EmployeeDetailsOutputModel>> GetDetails(
        //    int id, 
        //    CancellationToken cancellationToken = default)
        //{
        //    var details = await mapper.ProjectTo<EmployeeDetailsOutputModel>(
        //        All().Where(e => e.UserId == id)).FirstOrDefaultAsync(cancellationToken);

        //    return details is null ? 
        //        Result<EmployeeDetailsOutputModel>.Failure(
        //            Error.NotFound("Employee.NotFound", "Employee details not found.")) : 
        //        Result<EmployeeDetailsOutputModel>.Success(details);
        //}
        public async Task<Result<EmployeeDetailsOutputModel>> GetDetails(
    int id,
    CancellationToken cancellationToken = default)
        {
            var employee = await this.Data.Employees
                .AsNoTracking()
                .AsSplitQuery()
                .Include(e => e.Skills)
                .Include(e => e.Certifications)
                .FirstOrDefaultAsync(e => e.UserId == id, cancellationToken);

            if (employee is null)
                return Result<EmployeeDetailsOutputModel>.Failure(
                    Error.NotFound("Employee.NotFound", "Employee details not found."));

            var location = employee.LocationId.HasValue
                ? await this.Data.Locations
                    .AsNoTracking()
                    .FirstOrDefaultAsync(l => l.Id == employee.LocationId.Value, cancellationToken)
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
            Console.WriteLine($"[EmployeeRepository] Save CALLED Id={employee.Id} UserId={employee.UserId}");
            if (employee.Id == 0) 
                Data.Employees.Add(employee);

            else 
                Data.Employees.Update(employee);

            await Data.SaveChangesAsync(cancellationToken);
            Console.WriteLine($"[EmployeeRepository] SaveChanges DONE  NewId={employee.Id} UserId={employee.UserId}");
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
                this.Data.EmployeeServices.Remove(entity);
                await this.Data.SaveChangesAsync(cancellationToken);
            }
            return Result.Success();
        }

        public async Task<Result> AddSkills(
            int employeeId, 
            List<SkillDto> skills, 
            CancellationToken cancellationToken)
        {
            var entities = skills
                .Select(s => 
                    new EmployeeSkill(employeeId, s.SkillName, s.SkillLevel))
                .ToList();

            this.Data.EmployeeSkills.AddRange(entities);
            await this.Data.SaveChangesAsync(cancellationToken);
            return Result.Success();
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

        public async Task<Result> AddCertifications(
            int employeeId, 
            List<CertDto> certs, 
            CancellationToken cancellationToken)
        {
            var entities = certs.Select(c => 
            new EmployeeCertification(
                employeeId,
                c.Title,
                c.Issuer
            )).ToList();

            this.Data.EmployeeCertifications.AddRange(entities);
            await this.Data.SaveChangesAsync(cancellationToken);
            return Result.Success();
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

            await this.Data.SaveChangesAsync(cancellationToken);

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
    }
}
