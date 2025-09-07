using EntityLayer.Concrete;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.ValidationRules
{
    public class TeamValidator : AbstractValidator<Team>
    {
        public TeamValidator()
        {
            RuleFor(x => x.PersonName).NotEmpty().WithMessage("Bu alan boş bırakılamaz.");
            RuleFor(x => x.Title).NotEmpty().WithMessage("Bu alan boş bırakılamaz.");
            RuleFor(x => x.ImageUrl).NotEmpty().WithMessage("Bu alan boş bırakılamaz.");
            RuleFor(x => x.PersonName).MaximumLength(50).WithMessage("50 karakterden daha az veri girişi yapınız.");
            RuleFor(x => x.PersonName).MinimumLength(5).WithMessage("En az 3 karakter veri girişi yapınız.");
            RuleFor(x => x.Title).MaximumLength(50).WithMessage("50 karakterden daha az veri girişi yapınız.");
            RuleFor(x => x.Title).MinimumLength(3).WithMessage("En az 3 karakter veri girişi yapınız.");

        }
    }
}
