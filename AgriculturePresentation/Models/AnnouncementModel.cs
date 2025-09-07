using System;
using System.ComponentModel.DataAnnotations;

namespace AgriculturePresentation.Models
{
    public class AnnouncementModel
    {
        public int Id { get; set; }

        [Display(Name = "Başlık")]
        [Required(ErrorMessage = "Bu alan boş bırakılamaz.")]
        public string Title { get; set; }

        [Display(Name = "Açıklama")]
        [Required(ErrorMessage = "Bu alan boş bırakılamaz.")]
        public string Description { get; set; }
        public DateTime Date { get; set; }
        public bool Status { get; set; }
    }
}
