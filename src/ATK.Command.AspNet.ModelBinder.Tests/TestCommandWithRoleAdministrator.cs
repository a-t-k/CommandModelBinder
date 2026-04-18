using Microsoft.AspNetCore.Authorization;

namespace ATK.Command.AspNet.ModelBinder.Tests;

[Authorize(Roles = "Administrator")]
public class TestCommandWithRoleAdministrator : IRequestTestCommand;
