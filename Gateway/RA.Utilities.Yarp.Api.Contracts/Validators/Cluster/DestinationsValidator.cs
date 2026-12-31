using System;
using System.Collections.Generic;
using FluentValidation;
using RA.Utilities.Yarp.Api.Contracts.Base;

namespace RA.Utilities.Yarp.Api.Contracts.Validators.Cluster;

internal sealed class DestinationValidator : DestinationContractValidator
{
    private readonly HashSet<string> _existingNames;

    public DestinationValidator(IEnumerable<string> existingNames)
    {
        ArgumentNullException.ThrowIfNull(existingNames);

        _existingNames = new HashSet<string>(existingNames, StringComparer.Ordinal);

        RuleFor(d => d.Name)
            .Must(MustBeUnique)
            .WithMessage("{PropertyName} must be unique (case-sensitive).");
    }

    private bool MustBeUnique(DestinationBaseContract _, string name) =>
        !_existingNames.Contains(name);
}
