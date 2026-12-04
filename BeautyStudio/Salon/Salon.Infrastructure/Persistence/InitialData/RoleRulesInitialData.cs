namespace Salon.Infrastructure.Persistence.InitialData
{
    using Salon.Domain.Factories.Roles;
    using Salon.Domain.Models.Roles;

    public class RoleRulesInitialData : IInitialData
    {
        public Type EntityType => typeof(RoleRule);

        public IEnumerable<object> GetData()
        { 
            var rules = new List<RoleRule>();

            var insert1 = new RoleRuleFactory()
                .WithRoleId(1)
                .WithType(1)
                .WithCode(1001)
                .Build();
            var insert2 = new RoleRuleFactory()
                .WithRoleId(1)
                .WithType(1)
                .WithCode(1001)
                .Build();
            var insert3 = new RoleRuleFactory()
                .WithRoleId(1)
                .WithType(1)
                .WithCode(1001)
                .Build();
            var insert4 = new RoleRuleFactory()
                .WithRoleId(1)
                .WithType(1)
                .WithCode(1001)
                .Build();
            var insert5 = new RoleRuleFactory()
                .WithRoleId(1)
                .WithType(1)
                .WithCode(1001)
                .Build();

            rules.Add(insert1); // VIEW_OWN_PROFILE
            rules.Add(insert2); // EDIT_OWN_PROFILE
            rules.Add(insert3); // CHANGE_OWN_PASSWORD
            rules.Add(insert4); // CLEAN_WORKSTATION
            rules.Add(insert5); // DISINFECT_TOOLS

            // Role 10 (Boss)  
            //for (int code = 1001; code <= 1164; code++)
            //{
            //    rules.Add(new RoleRule(10, 1, code));
            //}

            return rules;
        }
    }
}
