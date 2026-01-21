using System.ComponentModel.DataAnnotations;

namespace NewEventApp.ViewModels
{
    public class RegisterVM
    {
        [MinLength(3)]
        [MaxLength(30)]
        public string FullName { get; set; }
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
        [MinLength(3)]
        [MaxLength(30)]
        public string UserName { get; set; }
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [DataType(DataType.Password)]
        [Compare("Password")]
        public string ConfirmPassword { get; set; }
    }
}
