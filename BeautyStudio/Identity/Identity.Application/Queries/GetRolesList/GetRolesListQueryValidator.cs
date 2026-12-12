namespace Identity.Application.Queries.GetRolesList
{
    using FluentValidation;

    public class GetRolesListQueryValidator
        : AbstractValidator<GetRolesListQuery>
    {
        public GetRolesListQueryValidator()
        {
            this.RuleFor(r => r.Page)
                .GreaterThan(0);
        }
    }
}