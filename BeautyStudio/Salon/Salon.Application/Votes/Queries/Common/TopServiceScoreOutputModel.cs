using System;
using System.Collections.Generic;
using System.Text;

namespace Salon.Application.Votes.Queries.Common
{ 
    public class TopServiceScoreOutputModel
    {
        public int ServiceId { get; set; }
        public string ServiceName { get; set; } = default!;
        public int TotalScore { get; set; }
    }
}
