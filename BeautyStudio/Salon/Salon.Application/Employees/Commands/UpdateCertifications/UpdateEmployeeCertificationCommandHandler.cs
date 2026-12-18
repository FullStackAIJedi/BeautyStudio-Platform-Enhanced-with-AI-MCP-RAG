namespace Salon.Application.Employees.Commands.UpdateCertifications
{
    using MediatR;
    using SharedKernel.Results;

    public class UpdateEmployeeCertificationCommandHandler
        : IRequestHandler<
            UpdateEmployeeCertificationCommand,
            Result<UpdateCertificationOutputModel>>
    {
        private readonly IEmployeeRepository employeeRepository; 
        public UpdateEmployeeCertificationCommandHandler(
            IEmployeeRepository employeeRepository)
                => this.employeeRepository = employeeRepository;
         
        public async Task<Result<UpdateCertificationOutputModel>> Handle(
            UpdateEmployeeCertificationCommand request,
            CancellationToken cancellationToken)
        {
            var result = await employeeRepository.UpdateEmployeeCertification(
                request.EmployeeId,
                request.CertificationId,
                request.Input,
                cancellationToken);

            if (result.IsFailure) 
                return Result<UpdateCertificationOutputModel>.Failure(); 

            var certification = result.Value;

            var output = new UpdateCertificationOutputModel
            {
                Id = certification.Id,
                EmployeeId = certification.EmployeeId,
                Title = certification.Title,
                Issuer = certification.Issuer,
                CertificateNumber = certification.CertificateNumber,
                IssuedAt = certification.IssuedAt,
                ExpiresAt = certification.ExpiresAt,
                DocumentUrl = certification.DocumentUrl,
                IsVerified = certification.IsVerified
            };

            return Result<UpdateCertificationOutputModel>.Success(output);
        }
    }
}
