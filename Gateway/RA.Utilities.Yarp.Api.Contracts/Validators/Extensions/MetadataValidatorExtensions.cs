using System.Collections.Generic;
using FluentValidation;
using FluentValidation.Results;

namespace RA.Utilities.Yarp.Api.Contracts.Validators.Extensions;

internal static class MetadataValidatorExtensions
{
    extension<T>(IRuleBuilder<T, Dictionary<string, string>?> ruleBuilder)
    {
        public IRuleBuilderOptionsConditions<T, Dictionary<string, string>?> MustBeValidMetadata() =>
            ruleBuilder.Custom((metadata, context) =>
            {
                if (metadata is null)
                    return;

                bool reportedBlankKey = false;

                foreach (KeyValuePair<string, string> entry in metadata)
                {
                    if (!reportedBlankKey && string.IsNullOrWhiteSpace(entry.Key))
                    {
                        context.AddFailure(new ValidationFailure(
                            context.PropertyPath,
                            "Metadata keys must not be empty or whitespace."));
                        reportedBlankKey = true;
                    }

                    if (entry.Value is null)
                    {
                        context.AddFailure(new ValidationFailure(
                            context.PropertyPath,
                            $"Metadata value for key '{entry.Key}' must not be null."));
                    }
                }
            });
    }
}
