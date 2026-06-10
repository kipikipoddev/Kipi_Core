using System.Reflection;

namespace Core_Data;

public static class Method_Message_Invoke_Extensions
{
    extension(MethodInfo method)
    {
        public object? Invoke(params object[] args)
        {
            var name = method.Name();
            var is_ignore = method.Has_Attribute<IgnoreLogAttribute>();
            if (!is_ignore)
                name.Log_Start();
            var result = method.Invoke(null, args);
            if (!is_ignore)
                name.Log_End();
            return result;
        }
    }
}
