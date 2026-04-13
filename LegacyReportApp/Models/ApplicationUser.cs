using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using System;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Threading.Tasks;

namespace LegacyReportApp.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(50)]
        [Display(Name = "表示名")]
        public string DisplayName { get; set; }

        [StringLength(50)]
        [Display(Name = "部署")]
        public string Department { get; set; }

        [Display(Name = "作成日時")]
        public DateTime CreatedAt { get; set; }

        [Display(Name = "最終ログイン")]
        public DateTime? LastLoginAt { get; set; }

        public ApplicationUser()
        {
            CreatedAt = DateTime.Now;
        }

        public async Task<ClaimsIdentity> GenerateUserIdentityAsync(UserManager<ApplicationUser> manager)
        {
            var userIdentity = await manager.CreateIdentityAsync(this, DefaultAuthenticationTypes.ApplicationCookie);
            userIdentity.AddClaim(new Claim("DisplayName", DisplayName ?? UserName));
            userIdentity.AddClaim(new Claim("Department", Department ?? string.Empty));
            return userIdentity;
        }
    }
}
