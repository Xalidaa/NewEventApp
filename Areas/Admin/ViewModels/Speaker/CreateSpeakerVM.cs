namespace NewEventApp.Areas.Admin.ViewModels.Speaker
{
    public class CreateSpeakerVM
    {
        public IFormFile ImageFile { get; set; }
        public string FullName { get; set; }
        public string Designation { get; set; }
    }
}
