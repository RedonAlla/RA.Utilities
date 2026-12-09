using FluentValidation.TestHelper;
using RA.Utilities.Yarp.Api.Contracts.Cluster;
using RA.Utilities.Yarp.Api.Contracts.Validators.Cluster;

namespace RA.Utilities.Yarp.Api.Contracts.Tests.Validators.Cluster;

/// <summary>
/// Tests for <see cref="ClusterPatchContractValidator"/>.
/// </summary>
public sealed class ClusterPatchContractValidatorTests
{
    [Fact]
    public void ValidModel_ShouldPass()
    {
        var model = new ClusterPatchContract
        {
            ClusterId = "cluster-1",
            LoadBalancingPolicy = "roundrobin",
        };

        CreateValidator().TestValidate(model).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void ClusterId_ShouldBeRequiredAndBounded()
    {
        ClusterPatchContractValidator validator = CreateValidator();

        validator.TestValidate(new ClusterPatchContract { ClusterId = "" })
            .ShouldHaveValidationErrorFor(x => x.ClusterId);
        validator.TestValidate(new ClusterPatchContract { ClusterId = "ab" })
            .ShouldHaveValidationErrorFor(x => x.ClusterId);
        validator.TestValidate(new ClusterPatchContract { ClusterId = new string('a', 201) })
            .ShouldHaveValidationErrorFor(x => x.ClusterId);
    }

    [Fact]
    public void LoadBalancingPolicy_ShouldRejectUnregisteredPolicy()
    {
        var model = new ClusterPatchContract
        {
            ClusterId = "cluster-1",
            LoadBalancingPolicy = "Random",
        };

        CreateValidator().TestValidate(model)
            .ShouldHaveValidationErrorFor(x => x.LoadBalancingPolicy);
    }

    [Fact]
    public void LoadBalancingPolicy_ShouldAllowNull()
    {
        var model = new ClusterPatchContract { ClusterId = "cluster-1" };

        CreateValidator().TestValidate(model).ShouldNotHaveValidationErrorFor(x => x.LoadBalancingPolicy);
    }

    private static ClusterPatchContractValidator CreateValidator() =>
        new([new FakeLoadBalancingPolicy("RoundRobin")]);
}
