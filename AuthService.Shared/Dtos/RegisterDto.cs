using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthService.Shared.Dtos
{
    public class RegisterDto
    {
        [Required]
        public string? UserName { get; set; }
        public string? FullName { get; set; }

        [Required]
        public string? Password { get; set; }
    }
}
