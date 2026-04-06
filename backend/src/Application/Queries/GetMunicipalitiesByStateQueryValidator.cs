using FluentValidation;

namespace iDez.Application.Queries;

public sealed class GetMunicipalitiesByStateQueryValidator : AbstractValidator<GetMunicipalitiesByStateQuery>
{
    private static readonly HashSet<string> ValidUfs = new(StringComparer.OrdinalIgnoreCase)
    {
        "AC","AL","AP","AM","BA","CE","DF","ES","GO","MA",
        "MT","MS","MG","PA","PB","PR","PE","PI","RJ","RN",
        "RS","RO","RR","SC","SP","SE","TO"
    };

    public GetMunicipalitiesByStateQueryValidator()
    {
        RuleFor(x => x.Uf)
            .NotEmpty().WithMessage("UF is required.")
            .Length(2).WithMessage("UF must be exactly 2 characters.")
            .Matches("^[a-zA-Z]{2}$").WithMessage("UF must contain only letters.")
            .Must(uf => ValidUfs.Contains(uf)).WithMessage("UF informada não é válida.");
    }
}
