using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sotels.SmartCollect.MemberService.Models
{
    public class CreateMemberModelResult
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public Member? Member { get; set; }
        public IEnumerable<Member>? GetMembers { get; set; }
        public IEnumerable<Gender>? GetGenders { get; set; }
        public IEnumerable<Country>? GetCountries { get; set; }
    }
}
