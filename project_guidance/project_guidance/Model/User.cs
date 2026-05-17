using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project_guidance.Model
{
    internal class User
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(20)]
        [RegularExpression("^[a-zA-Z]+$", ErrorMessage = "Username can only contain letters.")]
        public string Username { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        public DateTime Birthdate { get; set; }

        [Required]
        public string Role { get; set; }
    }
}
