using EntityLayer.Concrete;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.ValidationRules
{
    public class AddressValidator : AbstractValidator<Address>
    {
        public AddressValidator()
        {
            RuleFor(x => x.Description1).NotEmpty().WithMessage("Bu alan boş bırakılamaz.");
            RuleFor(x => x.Description2).NotEmpty().WithMessage("Bu alan boş bırakılamaz.");
            RuleFor(x => x.Description3).NotEmpty().WithMessage("Bu alan boş bırakılamaz.");
            RuleFor(x => x.Description4).NotEmpty().WithMessage("Bu alan boş bırakılamaz.");
            RuleFor(x => x.Mapinfo).NotEmpty().WithMessage("Bu alan boş bırakılamaz.");

            RuleFor(x => x.Description1).MaximumLength(50).WithMessage("50 karakterden daha az veri girişi yapınız.");
            RuleFor(x => x.Description2).MaximumLength(50).WithMessage("50 karakterden daha az veri girişi yapınız.");
            RuleFor(x => x.Description3).MaximumLength(50).WithMessage("50 karakterden daha az veri girişi yapınız.");
            RuleFor(x => x.Description4).MaximumLength(11).WithMessage("11 karakterden daha az veri girişi yapınız.");

        }
    }
}
