using EntityLayer.Concrete;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.ValidationRules
{
    public class ImageValidator : AbstractValidator<Image>
    {
        public ImageValidator()
        {
                RuleFor(x => x.Title).NotEmpty().WithMessage("Bu alan boş bırakılamaz.");
                RuleFor(x => x.Description).NotEmpty().WithMessage("Bu alan boş bırakılamaz.");
                RuleFor(x => x.ImageUrl).NotEmpty().WithMessage("Bu alan boş bırakılamaz.");
                RuleFor(x => x.Title).MaximumLength(50).WithMessage("50 karakterden daha az veri girişi yapınız.");
                RuleFor(x => x.Title).MinimumLength(5).WithMessage("En az 5 karakter veri girişi yapınız.");
                RuleFor(x => x.Description).MaximumLength(100).WithMessage("100 karakterden daha az veri girişi yapınız.");
                RuleFor(x => x.Description).MinimumLength(20).WithMessage("En az 20 karakter veri girişi yapınız.");

        }
    }
}
