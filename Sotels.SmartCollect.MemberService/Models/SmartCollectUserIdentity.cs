namespace Sotels.SmartCollect.MemberService.Models
{
    public class SmartCollectUserIdentity
    {
        public string UserName { get; set; }    
        public bool LockoutEnabled { get; set; } 
        public bool MustChangePassword {  get; set; }   
        public string Email { get; set; }  
        public string TempPassword { get; set; }
    }
}
