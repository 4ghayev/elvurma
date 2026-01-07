using System.ComponentModel.DataAnnotations;

namespace FastKartMPA101.ViewModels
{
    public class LoginVM
    {
        [Required, MaxLength(256), EmailAddress]
        public string EmailAddress { get; set; } = string.Empty;

        [Required, MaxLength(256), MinLength(6), DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }
}
