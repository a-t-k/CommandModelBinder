using Microsoft.AspNetCore.Authorization;

namespace ATK.Command.AspNet.ModelBinder.Tests;

[Authorize(Roles = "Wrong")]
public class TestCommandWithWrongRole : IRequestTestCommand;
