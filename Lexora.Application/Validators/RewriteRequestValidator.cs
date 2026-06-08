using FluentValidation;
using Lexora.Application.DTOs.Request;
using Lexora.Domain.Enums;

namespace Lexora.Application.Validators;

public class RewriteRequestValidator : AbstractValidator<RewriteRequest>
{
    public RewriteRequestValidator()
    {
        RuleFor(x => x.Text).NotEmpty().MaximumLength(5000);
        RuleFor(x => x.Tone).NotEmpty().IsEnumName(typeof(ToneType));
        RuleFor(x => x.Style).NotEmpty().IsEnumName(typeof(StyleType));
        RuleFor(x => x.Purpose).NotEmpty().IsEnumName(typeof(PurposeType));
        RuleFor(x => x.Recipient).NotEmpty().IsEnumName(typeof(RecipientType));
        RuleFor(x => x.Length).NotEmpty().IsEnumName(typeof(LengthType));
    }
}