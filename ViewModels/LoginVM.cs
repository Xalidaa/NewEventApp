using System.ComponentModel.DataAnnotations;

namespace NewEventApp.ViewModels
{
    public class LoginVM
    {
        public string UserNameOrEmail { get; set; }
        [DataType(DataType.Password)]
        public string Password { get; set; }
        public bool IsPersisted { get; set; }
    }
}
