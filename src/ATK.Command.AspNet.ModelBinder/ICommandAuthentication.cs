using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace ATK.Command.AspNet.ModelBinder
{
    public interface ICommandAuthentication
    {
        public bool Execute(ModelBindingContext bindingContext, object model);
    }
}
