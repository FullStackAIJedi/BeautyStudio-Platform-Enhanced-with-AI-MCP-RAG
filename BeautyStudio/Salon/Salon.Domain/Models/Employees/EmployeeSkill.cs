namespace Salon.Domain.Models.Employees
{
    using SharedKernel.Models;

    public class EmployeeSkill : Entity<int>
    {
        internal EmployeeSkill(
            int employeeId,
            string skillName,
            int skillLevel = 1,
            int? verifiedByEmployeeId = null,
            DateTime? verifiedAt = null)
        {
            this.EmployeeId = employeeId;
            this.SkillName = skillName;
            this.SkillLevel = skillLevel;
            this.VerifiedByEmployeeId = verifiedByEmployeeId;
            this.VerifiedAt = verifiedAt;
        }

        private EmployeeSkill() { }

        public int EmployeeId { get; private set; }
        public string SkillName { get; private set; } = default!;
        public int SkillLevel { get; private set; }
        public int? VerifiedByEmployeeId { get; private set; }
        public DateTime? VerifiedAt { get; private set; }
        public Employee Employee { get; private set; } = default!;

        public void Update(
            string? skillName,
            int? skillLevel,
            int? verifiedByEmployeeId,
            DateTime? verifiedAt)
        {
            if (skillName is not null)
                SkillName = skillName;

            if (skillLevel.HasValue)
                SkillLevel = skillLevel.Value;

            if (verifiedByEmployeeId.HasValue)
                VerifiedByEmployeeId = verifiedByEmployeeId.Value;

            if (verifiedAt.HasValue)
                VerifiedAt = verifiedAt.Value;
        }
    }
}