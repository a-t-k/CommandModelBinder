using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace ATK.Command.AspNet.ModelBinder.CommandAuthentications.Attributes
{
    public class ClaimRequirementAttribute : TypeFilterAttribute
    {
        public ClaimRequirementAttribute(string claimType, string claimValue) : base(typeof(ClaimRequirementFilter)) =>
            this.Arguments = [new Claim(claimType, claimValue)];
    }
}
