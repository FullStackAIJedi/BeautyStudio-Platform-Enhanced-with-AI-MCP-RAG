namespace Salon.Infrastructure.Persistence.Repositories
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    using Microsoft.EntityFrameworkCore;

    using AutoMapper;
    using AutoMapper.QueryableExtensions;

    using global::Salon.Application.Employees;
    using global::Salon.Application.Employees.Queries.Common;
    using global::Salon.Application.Employees.Queries.Details;
    using global::Salon.Application.Employees.Queries.EmployeeDropdown;
    using global::Salon.Application.Employees.Queries.GetEmployeesCertifications;
    using global::Salon.Application.Employees.Queries.GetEmployeeSkills;
    using global::Salon.Application.Employees.Queries.GetEmployeeSkillsById;
    using global::Salon.Application.Employees.Commands.UpdateCertifications;

    using global::Salon.Application.Services.Queries.Common;

    using global::Salon.Domain.Factories.Employees.EmployeeSkillFactory;
    using global::Salon.Domain.Factories.EmployeeService;

    using global::Salon.Domain.Models.Employees;
    using global::Salon.Domain.Models.Portfolio;

    using global::Salon.Infrastructure.Persistence.Common;

    using SharedKernel.Models;
    using SharedKernel.Results;
 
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
                    Error.NotFound("Employee.NotFound", 
                    "Employee not found.")) : 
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
                    Error.NotFound("Employee.NotFound", 
                    "Employee not found.")) : 
                Result<Employee>.Success(employee);
        }

        public async Task<Result<IEnumerable<TOutputModel>>> 
            GetListings<TOutputModel>(
                Specification<Employee> specification, 
                int skip = 0, 
                int take = int.MaxValue, 
                CancellationToken cancellationToken = default)
        {
            var listings = await mapper.ProjectTo<TOutputModel>(
                All()
                .Where(specification))
                .Skip(skip)
                .Take(take)
                .ToListAsync(cancellationToken);

            return Result<IEnumerable<TOutputModel>>.Success(listings);
        }

        //public async Task<Result<EmployeeDetailsOutputModel>> 
        //    GetDetails(
        //    int id,
        //    CancellationToken cancellationToken = default)
        //{
        //    //var employee = await Data.Employees
        //    //    .AsNoTracking()
        //    //    .AsSplitQuery()
        //    //    .Include(e => e.Skills)
        //    //    .Include(e => e.Certifications)
        //    //    .FirstOrDefaultAsync(e => e.UserId == id, cancellationToken);

        //    var employee = await Data.Employees
        //        .AsNoTracking()
        //        .AsSplitQuery()
        //        .Where(e => e.UserId == id)
        //        .Select(e => new EmployeeDetailsOutputModel
        //        {
        //            Id = e.Id,
        //            UserId = e.UserId,
        //            FirstName = e.FirstName,
        //            LastName = e.LastName,
        //            Email = e.Email,
        //            UserName = e.UserName,
        //            PhoneNumber = e.PhoneNumber,
        //            RoleId = e.RoleId,
        //            LocationId = e.LocationId,
        //            Bio = e.Bio,
        //            ProfilePhotoUrl = e.ProfilePhotoUrl,
        //            ExperienceYears = e.ExperienceYears,
        //            EmploymentStatus = e.EmploymentStatus,
        //            CanReceiveAppointments = e.CanReceiveAppointments,
        //            IsVisibleInBooking = e.IsVisibleInBooking,
        //            Points = e.Points,

        //            Skills = e.Skills
        //                .Select(s => new Application.Employees.Queries.Details.EmployeeSkillOutputModel
        //                {
        //                    Id = s.Id,
        //                    SkillName = s.SkillName,
        //                    SkillLevel = s.SkillLevel,
        //                    VerifiedByEmployeeId = s.VerifiedByEmployeeId,
        //                    VerifiedAt = s.VerifiedAt
        //                })
        //                .ToList(),

        //            Certifications = e.Certifications
        //                .Select(c => new Application.Employees.Queries.Details.EmployeeCertificationOutputModel
        //                {
        //                    Id = c.Id,
        //                    Title = c.Title,
        //                    Issuer = c.Issuer,
        //                    CertificateNumber = c.CertificateNumber,
        //                    IssuedAt = c.IssuedAt,
        //                    ExpiresAt = c.ExpiresAt,
        //                    DocumentUrl = c.DocumentUrl,
        //                    IsVerified = c.IsVerified
        //                })
        //                .ToList()
        //        })
        //        .FirstOrDefaultAsync(cancellationToken);

        //    if (employee is null)
        //        return Result<EmployeeDetailsOutputModel>.Failure(
        //            Error.NotFound(
        //                "Employee.NotFound",
        //                "Employee details not found."));



        //    //var output = mapper
        //    //    .Map<EmployeeDetailsOutputModel>(employee);  

        //    return Result<EmployeeDetailsOutputModel>.Success(employee);
        //}
        //public async Task<Result<EmployeeDetailsOutputModel>> 
        //    GetDetails(
        //        int id,
        //        CancellationToken cancellationToken = default)
        //{
        //    var employees = Data.Employees
        //        .AsNoTracking()
        //        .Where(e => e.UserId == id);

        //     var employeeRows = employees.Select(e => new
        //    {
        //        Type = 0,

        //        e.Id,
        //        e.UserId,
        //        e.FirstName,
        //        e.LastName,
        //        e.Email,
        //        e.UserName,
        //        e.PhoneNumber,
        //        e.RoleId,
        //        e.LocationId,
        //        e.Bio,
        //        e.ProfilePhotoUrl,
        //        e.ExperienceYears,
        //        e.EmploymentStatus,
        //        e.CanReceiveAppointments,
        //        e.IsVisibleInBooking,
        //        e.Points,

        //        ItemId = (int?)null,

        //        SkillName = (string?)null,
        //        SkillLevel = (int?)null,
        //        VerifiedByEmployeeId = (int?)null,
        //        VerifiedAt = (DateTime?)null,

        //        Title = (string?)null,
        //        Issuer = (string?)null,
        //        CertificateNumber = (string?)null,
        //        IssuedAt = (DateTime?)null,
        //        ExpiresAt = (DateTime?)null,
        //        DocumentUrl = (string?)null,
        //        IsVerified = (bool?)null
        //    });

        //    // Skills projection.
        //    var skillRows = employees
        //        .SelectMany(e => e.Skills, (e, s) => new
        //        {
        //            Type = 1,

        //            e.Id,
        //            e.UserId,
        //            e.FirstName,
        //            e.LastName,
        //            e.Email,
        //            e.UserName,
        //            e.PhoneNumber,
        //            e.RoleId,
        //            e.LocationId,
        //            e.Bio,
        //            e.ProfilePhotoUrl,
        //            e.ExperienceYears,
        //            e.EmploymentStatus,
        //            e.CanReceiveAppointments,
        //            e.IsVisibleInBooking,
        //            e.Points,

        //            ItemId = (int?)s.Id,

        //            SkillName = (string?)s.SkillName,
        //            SkillLevel = (int?)s.SkillLevel,
        //            VerifiedByEmployeeId = s.VerifiedByEmployeeId,
        //            VerifiedAt = s.VerifiedAt,

        //            Title = (string?)null,
        //            Issuer = (string?)null,
        //            CertificateNumber = (string?)null,
        //            IssuedAt = (DateTime?)null,
        //            ExpiresAt = (DateTime?)null,
        //            DocumentUrl = (string?)null,
        //            IsVerified = (bool?)null
        //        });

        //    // Certifications projection.
        //    var certificationRows = employees
        //        .SelectMany(e => e.Certifications, (e, c) => new
        //        {
        //            Type = 2, 
        //            e.Id,
        //            e.UserId,
        //            e.FirstName,
        //            e.LastName,
        //            e.Email,
        //            e.UserName,
        //            e.PhoneNumber,
        //            e.RoleId,
        //            e.LocationId,
        //            e.Bio,
        //            e.ProfilePhotoUrl,
        //            e.ExperienceYears,
        //            e.EmploymentStatus,
        //            e.CanReceiveAppointments,
        //            e.IsVisibleInBooking,
        //            e.Points,

        //            ItemId = (int?)c.Id,

        //            SkillName = (string?)null,
        //            SkillLevel = (int?)null,
        //            VerifiedByEmployeeId = (int?)null,
        //            VerifiedAt = (DateTime?)null,

        //            Title = (string?)c.Title,
        //            Issuer = c.Issuer,
        //            CertificateNumber = c.CertificateNumber,
        //            IssuedAt = c.IssuedAt,
        //            ExpiresAt = c.ExpiresAt,
        //            DocumentUrl = c.DocumentUrl,
        //            IsVerified = (bool?)c.IsVerified
        //        });

        //    // One SQL query using UNION ALL.
        //    var rows = await employeeRows
        //        .Concat(skillRows)
        //        .Concat(certificationRows)
        //        .ToListAsync(cancellationToken);

        //    if (rows.Count == 0)
        //    {
        //        return Result<EmployeeDetailsOutputModel>.Failure(
        //            Error.NotFound(
        //                "Employee.NotFound",
        //                "Employee details not found."));
        //    }

        //    var e = rows[0];

        //    // Build the final DTO in memory.
        //    var output = new EmployeeDetailsOutputModel
        //    {
        //        Id = e.Id,
        //        UserId = e.UserId,
        //        FirstName = e.FirstName,
        //        LastName = e.LastName,
        //        Email = e.Email,
        //        UserName = e.UserName,
        //        PhoneNumber = e.PhoneNumber,
        //        RoleId = e.RoleId,
        //        LocationId = e.LocationId,
        //        Bio = e.Bio,
        //        ProfilePhotoUrl = e.ProfilePhotoUrl,
        //        ExperienceYears = e.ExperienceYears,
        //        EmploymentStatus = e.EmploymentStatus,
        //        CanReceiveAppointments = e.CanReceiveAppointments,
        //        IsVisibleInBooking = e.IsVisibleInBooking,
        //        Points = e.Points,

        //        Skills = rows
        //            .Where(r => r.Type == 1)
        //            .Select(r => new Application.Employees.Queries.Details.EmployeeSkillOutputModel
        //            {
        //                Id = r.ItemId!.Value,
        //                SkillName = r.SkillName!,
        //                SkillLevel = r.SkillLevel!.Value,
        //                VerifiedByEmployeeId = r.VerifiedByEmployeeId,
        //                VerifiedAt = r.VerifiedAt
        //            })
        //            .ToList(),

        //        Certifications = rows
        //            .Where(r => r.Type == 2)
        //            .Select(r => new Application.Employees.Queries.Details.EmployeeCertificationOutputModel
        //            {
        //                Id = r.ItemId!.Value,
        //                Title = r.Title!,
        //                Issuer = r.Issuer,
        //                CertificateNumber = r.CertificateNumber,
        //                IssuedAt = r.IssuedAt,
        //                ExpiresAt = r.ExpiresAt,
        //                DocumentUrl = r.DocumentUrl,
        //                IsVerified = r.IsVerified!.Value
        //            })
        //            .ToList()
        //    };

        //    return Result<EmployeeDetailsOutputModel>.Success(output);
        //}
        public async Task<Result<EmployeeDetailsOutputModel>> 
            GetDetails(
                int id,
                CancellationToken cancellationToken = default)
        {
            var employees = Data.Employees
                .AsNoTracking()
                .Where(e => e.UserId == id);

            var employeeRows = employees.Select(e => new
            {
                Type = 0,

                Id = (int?)e.Id,
                UserId = (int?)e.UserId,
                FirstName = (string?)e.FirstName,
                LastName = (string?)e.LastName,
                Email = (string?)e.Email,
                UserName = e.UserName,
                PhoneNumber = (string?)e.PhoneNumber,
                RoleId = (int?)e.RoleId,
                LocationId = (int?)e.LocationId,
                Bio = e.Bio,
                ProfilePhotoUrl = e.ProfilePhotoUrl,
                ExperienceYears = (int?)e.ExperienceYears,
                EmploymentStatus = (int?)e.EmploymentStatus,
                CanReceiveAppointments = (bool?)e.CanReceiveAppointments,
                IsVisibleInBooking = (bool?)e.IsVisibleInBooking,
                Points = (int?)e.Points,

                LocationName = (string?)e.Location.Name,
                LocationAddress = (string?)e.Location.Address,
                LocationCity = (string?)e.Location.City,
                LocationCountry = (string?)e.Location.Country,
                LocationIsAvailable = (bool?)e.Location.IsAvailable,

                ItemId = (int?)null,

                SkillName = (string?)null,
                SkillLevel = (int?)null,
                VerifiedByEmployeeId = (int?)null,
                VerifiedAt = (DateTime?)null,

                Title = (string?)null,
                Issuer = (string?)null,
                CertificateNumber = (string?)null,
                IssuedAt = (DateTime?)null,
                ExpiresAt = (DateTime?)null,
                DocumentUrl = (string?)null,
                IsVerified = (bool?)null
            });

            var skillRows = employees
                .SelectMany(e => e.Skills, (e, s) => new
                {
                    Type = 1,

                    Id = (int?)null,
                    UserId = (int?)null,
                    FirstName = (string?)null,
                    LastName = (string?)null,
                    Email = (string?)null,
                    UserName = (string?)null,
                    PhoneNumber = (string?)null,
                    RoleId = (int?)null,
                    LocationId = (int?)null,
                    Bio = (string?)null,
                    ProfilePhotoUrl = (string?)null,
                    ExperienceYears = (int?)null,
                    EmploymentStatus = (int?)null,
                    CanReceiveAppointments = (bool?)null,
                    IsVisibleInBooking = (bool?)null,
                    Points = (int?)null,

                    LocationName = (string?)null,
                    LocationAddress = (string?)null,
                    LocationCity = (string?)null,
                    LocationCountry = (string?)null,
                    LocationIsAvailable = (bool?)null,

                    ItemId = (int?)s.Id,

                    SkillName = (string?)s.SkillName,
                    SkillLevel = (int?)s.SkillLevel,
                    VerifiedByEmployeeId = s.VerifiedByEmployeeId,
                    VerifiedAt = s.VerifiedAt,

                    Title = (string?)null,
                    Issuer = (string?)null,
                    CertificateNumber = (string?)null,
                    IssuedAt = (DateTime?)null,
                    ExpiresAt = (DateTime?)null,
                    DocumentUrl = (string?)null,
                    IsVerified = (bool?)null
                });

            var certificationRows = employees
                .SelectMany(e => e.Certifications, (e, c) => new
                {
                    Type = 2,

                    Id = (int?)null,
                    UserId = (int?)null,
                    FirstName = (string?)null,
                    LastName = (string?)null,
                    Email = (string?)null,
                    UserName = (string?)null,
                    PhoneNumber = (string?)null,
                    RoleId = (int?)null,
                    LocationId = (int?)null,
                    Bio = (string?)null,
                    ProfilePhotoUrl = (string?)null,
                    ExperienceYears = (int?)null,
                    EmploymentStatus = (int?)null,
                    CanReceiveAppointments = (bool?)null,
                    IsVisibleInBooking = (bool?)null,
                    Points = (int?)null,

                    LocationName = (string?)null,
                    LocationAddress = (string?)null,
                    LocationCity = (string?)null,
                    LocationCountry = (string?)null,
                    LocationIsAvailable = (bool?)null,

                    ItemId = (int?)c.Id,

                    SkillName = (string?)null,
                    SkillLevel = (int?)null,
                    VerifiedByEmployeeId = (int?)null,
                    VerifiedAt = (DateTime?)null,

                    Title = (string?)c.Title,
                    Issuer = c.Issuer,
                    CertificateNumber = c.CertificateNumber,
                    IssuedAt = c.IssuedAt,
                    ExpiresAt = c.ExpiresAt,
                    DocumentUrl = c.DocumentUrl,
                    IsVerified = (bool?)c.IsVerified
                });

            var rows = await employeeRows
                .Concat(skillRows)
                .Concat(certificationRows)
                .ToListAsync(cancellationToken);

            var e = rows.FirstOrDefault(r => r.Type == 0);

            if (e is null)
            {
                return Result<EmployeeDetailsOutputModel>.Failure(
                    Error.NotFound(
                        "Employee.NotFound",
                        "Employee details not found."));
            }

            var output = new EmployeeDetailsOutputModel
            {
                Id = e.Id!.Value,
                UserId = e.UserId!.Value,
                FirstName = e.FirstName!,
                LastName = e.LastName!,
                Email = e.Email!,
                UserName = e.UserName,
                PhoneNumber = e.PhoneNumber!,
                RoleId = e.RoleId!.Value,
                LocationId = e.LocationId!.Value,
                Bio = e.Bio,
                ProfilePhotoUrl = e.ProfilePhotoUrl,
                ExperienceYears = e.ExperienceYears!.Value,
                EmploymentStatus = e.EmploymentStatus!.Value,
                CanReceiveAppointments = e.CanReceiveAppointments!.Value,
                IsVisibleInBooking = e.IsVisibleInBooking!.Value,
                Points = e.Points!.Value,

                Location = new LocationOutputModel
                {
                    Id = e.LocationId!.Value,
                    Name = e.LocationName!,
                    Address = e.LocationAddress!,
                    City = e.LocationCity!,
                    Country = e.LocationCountry!,
                    Phone = e.PhoneNumber!,
                    IsAvailable = e.LocationIsAvailable!.Value
                },

                Skills = rows
                    .Where(r => r.Type == 1)
                    .Select(r => new Application.Employees.Queries.Details.EmployeeSkillOutputModel
                    {
                        Id = r.ItemId!.Value,
                        SkillName = r.SkillName!,
                        SkillLevel = r.SkillLevel!.Value,
                        VerifiedByEmployeeId = r.VerifiedByEmployeeId,
                        VerifiedAt = r.VerifiedAt
                    })
                    .ToList(),

                Certifications = rows
                    .Where(r => r.Type == 2)
                    .Select(r => new Application.Employees.Queries.Details.EmployeeCertificationOutputModel
                    {
                        Id = r.ItemId!.Value,
                        Title = r.Title!,
                        Issuer = r.Issuer,
                        CertificateNumber = r.CertificateNumber,
                        IssuedAt = r.IssuedAt,
                        ExpiresAt = r.ExpiresAt,
                        DocumentUrl = r.DocumentUrl,
                        IsVerified = r.IsVerified!.Value
                    })
                    .ToList()
            };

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

        //public async Task<Result<IEnumerable<ServiceOutputModel>>> 
        //    GetEmployeeServices(int employeeId, CancellationToken cancellationToken)
        //{
        //    //var services = await Data.EmployeeServices
        //    //    .Where(es => es.EmployeeId == employeeId)
        //    //    .Select(es => es.Service)
        //    //    .ProjectTo<ServiceOutputModel>(mapper.ConfigurationProvider)
        //    //    .ToListAsync(cancellationToken);
        //    var services = await Data.EmployeeServices
        //        .AsNoTracking()
        //        .Where(es => es.EmployeeId == employeeId)
        //        .SelectMany(
        //            es => es.Employee.Location.Services
        //                .Where(ls => ls.ServiceId == es.ServiceId),
        //            (es, ls) => new ServiceOutputModel
        //            {
        //                Id = es.Service.Id,
        //                Name = es.Service.Name,
        //                Description = es.Service.Description,

        //                CategoryId = es.Service.CategoryId,
        //                CategoryName = es.Service.Category.Name,
        //                CategoryDescription = es.Service.Category.Description,

        //                Price = ls.Price,
        //                DurationMinutes = ls.DurationMinutes
        //            })
        //        .ToListAsync(cancellationToken);
        //    Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(services, new System.Text.Json.JsonSerializerOptions
        //    {
        //        WriteIndented = true
        //    }));
        //    return Result<IEnumerable<ServiceOutputModel>>.Success(services);
        //}
        //public async Task<Result<IEnumerable<ServiceOutputModel>>>
        //    GetEmployeeServices(
        //        int employeeId, 
        //        CancellationToken cancellationToken)
        //{
        //    var services = await Data.EmployeeServices
        //        .AsNoTracking()
        //        .Where(es => es.EmployeeId == employeeId)
        //        .SelectMany(
        //            es => es.Employee.Location.Services
        //                .Where(ls => ls.ServiceId == es.ServiceId)
        //                .DefaultIfEmpty(),
        //            (es, ls) => new ServiceOutputModel
        //            {
        //                Id = es.Service.Id,
        //                Name = es.Service.Name,
        //                Description = es.Service.Description,
        //                CategoryId = es.Service.CategoryId,
        //                CategoryName = es.Service.Category.Name,
        //                CategoryDescription = es.Service.Category.Description,
        //                Price = ls != null ? ls.Price : 0m,
        //                DurationMinutes = ls != null ? ls.DurationMinutes : 0
        //            })
        //        .ToListAsync(cancellationToken);

        //    return Result<IEnumerable<ServiceOutputModel>>.Success(services);
        //}
        public async Task<Result<IEnumerable<ServiceOutputModel>>>
            GetEmployeeServices(
                int userId,
                CancellationToken cancellationToken)
        {
            var resultId = await Data.Employees
                .AsNoTracking()
                .Where(e => e.UserId == userId)
                .Select(e => (int?)e.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (resultId is null)
                return Result<IEnumerable<ServiceOutputModel>>
                    .Success(Enumerable.Empty<ServiceOutputModel>());

            var employeeId = resultId.Value;

            var query = Data.EmployeeServices
                .AsNoTracking()
                .Where(es => es.EmployeeId == employeeId)
                .SelectMany(
                    es => es.Employee.Location.Services
                        .Where(ls => ls.ServiceId == es.ServiceId),
                    (es, ls) => new ServiceOutputModel
                    {
                        Id = es.Service.Id,
                        Name = es.Service.Name,
                        Description = es.Service.Description,
                        CategoryId = es.Service.CategoryId,
                        CategoryName = es.Service.Category.Name,
                        CategoryDescription = es.Service.Category.Description,
                        Price = ls.Price,
                        DurationMinutes = ls.DurationMinutes
                    });

            Console.WriteLine("=== SQL ===");
            Console.WriteLine(query.ToQueryString());
            Console.WriteLine("=== EMPLOYEE ID: " + employeeId + " ===");

            var services = await query.ToListAsync(cancellationToken);
            Console.WriteLine("=== COUNT: " + services.Count + " ===");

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
         
        public async Task<EmployeeCertificationsOutputModel> 
            GetEmployeeCertifications(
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
                    EmployeeId = c.EmployeeId,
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
                certifications.RemoveAt(certifications.Count - 1);
            

            return new EmployeeCertificationsOutputModel(
                certifications,
                page,
                pageSize,
                hasNextPage); 
        }

        public async Task<EmployeeCertificationsOutputModel> 
            GetEmployeeCertificationsById(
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
            UpdateCertificationInputModel input,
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

        public async Task<Result<IEnumerable<EmployeeOutputModel>>> 
            GetServiceEmployees(
            int serviceId,
            CancellationToken cancellationToken)
        {
            var employees = await Data.EmployeeServices
                .Where(es => es.ServiceId == serviceId)
                .Select(es => es.Employee)
                .ProjectTo<EmployeeOutputModel>(mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);

            return Result<IEnumerable<EmployeeOutputModel>>
                .Success(employees);
        }

        public async Task<Result<IEnumerable<EmployeeDropdownModel>>> 
            GetDropdownListings(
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

            return Result<IEnumerable<EmployeeDropdownModel>>
                .Success(employees);
        }

        public async Task<Result<IEnumerable<PortfolioItem>>> 
            GetByEmployeeIdAsync(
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

            return Result<IEnumerable<PortfolioItem>>
                .Success(items);
        }

        public async Task<Result<PortfolioItem>> 
            GetByIdAndEmployeeIdAsync(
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
