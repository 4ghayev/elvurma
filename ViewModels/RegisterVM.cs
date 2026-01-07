using System.ComponentModel.DataAnnotations;

namespace FastKartMPA101.ViewModels
{
    public class RegisterVM
    {
        [Required, MaxLength(32), MinLength(3)]
        public string UserName { get; set; } = string.Empty;
        [Required, MaxLength(256)]
        public string FullName { get; set; }
        [Required, MaxLength(256), EmailAddress]
        public string EmailAdress { get; set; }
        [Required, MaxLength(256), MinLength(6), DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
