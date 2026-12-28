using Modrsina.Domain.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modrsina.Application.DTOs.Dashboard
{
    public class DashboardTeacherdto
    {
        public TeacherDto TeacherDto { get; set; } = null!;

        public TeacherPlandto? TeacherPlanDto { get; set; }
        public TeacherCodesTypes TeacherCodesTypes { get; set;} = null!;
        public List<TeacherLevelsdto> CoursesCountDto { get; set; } = new List<TeacherLevelsdto>();
    }
    public class WalletDataDto
    {
        public decimal Wallet { get; set; }
        public List<AddedUserByAffiliateDto> addedUserByAffiliateDtos { get; set; } = new List<AddedUserByAffiliateDto>();
    }
}
