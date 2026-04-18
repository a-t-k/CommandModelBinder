using Microsoft.AspNetCore.Authorization;

namespace ATK.Command.AspNet.ModelBinder.Tests;

[AllowAnonymous]
public class TestCommandWithAnonymousAttribute : IRequestTestCommand;
