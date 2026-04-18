using ATK.Command.AspNet.ModelBinder.CommandAuthentications.Attributes;

namespace ATK.Command.AspNet.ModelBinder.Tests;

[ClaimRequirement("Role", "User")]
public class TestCommandClaimRole : IRequestTestCommand;
