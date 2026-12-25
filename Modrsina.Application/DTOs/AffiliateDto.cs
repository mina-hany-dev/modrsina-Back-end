using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modrsina.Application.DTOs
{
    public class AffiliateDto
    {
    }
    public class AddedUserByAffiliateDto
    {
        public string Name { get; set; }
        public DateTime JoinAt { get; set; }
        public bool DidBugPlan {  get; set; }
        public decimal MyRefund {  get; set; }
    }
}
