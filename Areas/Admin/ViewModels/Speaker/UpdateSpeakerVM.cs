namespace NewEventApp.Areas.Admin.ViewModels.Speaker
{
    public class UpdateSpeakerVM
    {
        public string Image {  get; set; }
        public IFormFile? ImageFile { get; set; }
        public string FullName { get; set; }
        public string Designation { get; set; }
    }
}
