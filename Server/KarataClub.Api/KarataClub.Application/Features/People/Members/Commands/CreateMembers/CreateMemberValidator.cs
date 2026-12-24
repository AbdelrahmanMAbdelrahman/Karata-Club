namespace KarataClub.Application.Features.People.Members.Commands.CreateMembers;

public sealed class CreateMemberValidator:AbstractValidator<CreateMemberCommand>
{
    public CreateMemberValidator()
    {
        RuleFor(m => m.Name).NotEmpty().Length(3, 100).WithMessage("Provide a valid '{PropertyName}' with length from '{MinLength}' : '{MaxLength}'");
        RuleFor(m => m.Phone).NotEmpty().Length(11,15).WithMessage("Provide a valid '{PropertyName}' with length from '{MinLength}' : '{MaxLength}'");
        RuleFor(m => m.Email).Length(15, 50).WithMessage("Provide a valid '{PropertyName}' with length from '{MinLength}' : '{MaxLength}'");
        RuleFor(m => m.Address).NotEmpty().Length(3, 255).WithMessage("Provide a valid '{PropertyName}' with length from '{MinLength}' : '{MaxLength}'");

    }
}
