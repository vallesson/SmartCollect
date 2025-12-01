using FluentValidation.Results;
using Sotels.SmartCollect.Web.Db;

namespace Sotels.SmartCollect.Web.Models
{
    public class StandardResultModel
    {
        public string ErrorCode { get; set; }
        public string? TempPassword { get; set; }
        public string? UserId { get; set; }  
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string? NewPassword { get; set; } 
        public bool MustChangePassword {  get; set; }   
        public Collector Collector { get; set; }
        public List<Collector> Collectors { get; set; } 
        public List<Member> Members { get; set; } 
        public List<Employee> Employees  { get; set; }
        public List<ValidationFailure> Errors { get; set; }
    }
}
