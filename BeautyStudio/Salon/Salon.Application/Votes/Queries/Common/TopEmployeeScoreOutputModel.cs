using System;
using System.Collections.Generic;
using System.Text;

namespace Salon.Application.Votes.Queries.Common
{ 
    public class TopEmployeeScoreOutputModel
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = default!;
        public int TotalScore { get; set; }
    }
}
