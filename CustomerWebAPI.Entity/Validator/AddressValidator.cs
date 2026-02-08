using FluentValidation;

namespace CustomerWebAPI.Models
{
    public class AddressValidator : AbstractValidator<Address> 
    {
        public AddressValidator()
        {
            RuleFor(x => x.FlatNo).NotNull().NotEmpty().WithMessage("Please Enter Flat Number");
            RuleFor(x => x.LandMark).NotEmpty().WithMessage("Landmark filed is empty");
            RuleFor(x => x.City).NotEmpty();
            RuleFor(x => x.Country).NotEmpty();
            RuleFor(x => x.State).NotEmpty();
        }
    }
}
