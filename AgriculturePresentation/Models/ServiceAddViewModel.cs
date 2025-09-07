using System.ComponentModel.DataAnnotations;

namespace AgriculturePresentation.Models
{
    public class ServiceAddViewModel
    {
        public int ServiceId { get; set; }

        [Display(Name ="Başlık")]
        [Required(ErrorMessage = "Bu alan boş bırakılamaz.")]
        public string Title { get; set; }

        [Display(Name = "Görsel")]
        [Required(ErrorMessage = "Bu alan boş bırakılamaz.")]
        public string Image { get; set; }

        [Display(Name = "Açıklama")]
        [Required(ErrorMessage = "Bu alan boş bırakılamaz.")]
        public string Description { get; set; }
    }
}
