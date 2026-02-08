using FluentValidation;
using CustomerWebAPI.Models;  

namespace CustomerWebAPI.Models
{
    public class CustomerValidator : AbstractValidator<Customer> 
    {
        public CustomerValidator() 
        {
            RuleFor(x => x.FirstName).NotEmpty().WithMessage("First Name is Empty");
            RuleFor(x => x.LastName).NotEmpty().WithMessage("Last Name is Empty");
            RuleFor(x => x.Email).EmailAddress().WithMessage("Please Enter Email");
            RuleFor(x => x.MobileNumber).NotEmpty().WithMessage("Please Enter Valid Number");
        }
    }
}
