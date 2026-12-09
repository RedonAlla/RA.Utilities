using System.Collections.Generic;
using System.Linq;
using FluentValidation;
using FluentValidation.Results;
using RA.Utilities.Yarp.Api.Contracts.Cluster;
using Yarp.ReverseProxy.LoadBalancing;

namespace RA.Utilities.Yarp.Api.Contracts.Validators.Extensions;

internal static class LoadBalancingPolicyValidatorExtensions
{
    extension(IRuleBuilder<ClusterContract, string?> ruleBuilder)
    {
        public IRuleBuilderOptionsConditions<ClusterContract, string?> MustBeRegistered(IEnumerable<ILoadBalancingPolicy> loadBalancingPolicies)
        {
            return ruleBuilder.Custom((value, context) =>
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    bool exist = loadBalancingPolicies.Any(x => x.Name == value);

                    if (!exist)
                        context.AddFailure(new ValidationFailure(context.PropertyPath, "{PropertyName} must be registered."));
                }
            });
        }
    }
}
