using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using RA.Utilities.Yarp.Api.Contracts.Base;

namespace RA.Utilities.Yarp.Api.Contracts.Validators.Cluster;

internal sealed class DestinationValidator : DestinationContractValidator
{
    private readonly HashSet<string> _availableNames;

    public DestinationValidator(HashSet<string> availableNames)
    {
        _availableNames = availableNames;

        RuleFor(d => d.Name)
            .MustAsync(MustBeUniqueAsync)
            .WithMessage("{PropertyName} must be unique (case-sensitive).");
    }

    private async Task<bool> MustBeUniqueAsync(DestinationBaseContract model, string name, ValidationContext<DestinationBaseContract> context, CancellationToken cancellation)
    {
        bool exist = _availableNames.Contains(name);

        if (exist)
        {
            context.MessageFormatter.AppendArgument("Destination.Name", name);
            return false;
        }

        return true;
    }
}
