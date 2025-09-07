using System.ComponentModel.DataAnnotations;

namespace AgriculturePresentation.Models
{
    public class UserEditViewModel
    {
        [Display(Name = "Mail Adresi")]
        [Required(ErrorMessage = "Bu alan boş bırakılamaz.")]
        [RegularExpression(".+@.+\\..+", ErrorMessage = "Geçerli bir mail adresi giriniz.")]
        public string Mail { get; set; }

        [Display(Name = "Telefon Numarası")]
        [Required(ErrorMessage = "Bu alan boş bırakılamaz.")]
        [StringLength(11, ErrorMessage = "Telefon numarası en fazla 11 karakter olmalıdır.")]
        public string Phone { get; set; }

        [Display(Name = "Şifre")]
        [Required(ErrorMessage = "Bu alan boş bırakılamaz.")]
        public string Password { get; set; }

        [Display(Name = "Şifre Tekrar")]
        [Required(ErrorMessage = "Bu alan boş bırakılamaz.")]
        public string ConfirmPassword { get; set; }
    }
}
