using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthService.Domain.DomainModels
{
    public class User : IdentityUser<int>
    {
        [Required]
        public string? FullName { get; set; }
    }
}
