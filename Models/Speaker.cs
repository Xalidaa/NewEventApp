using NewEventApp.Models.Common;

namespace NewEventApp.Models
{
    public class Speaker:BaseEntity
    {
        public string Image {  get; set; }
        public string FullName { get; set; }
        public string Designation { get; set; }
    }
}
