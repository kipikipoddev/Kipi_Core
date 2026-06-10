using System.Reflection;

namespace Core_Data;

public static class Message_Validation_Extensions
{
    extension(Message msg)
    {
        public bool Is_Valid() => msg.Get_Validators().All(msg.Invoke);

        public bool Is_Invalid() => !msg.Is_Valid();

        private bool Invoke(MethodInfo v) => (bool)v.Invoke(msg)!;

        private MethodInfo[] Get_Validators() =>
            msg.GetType()
                .Get_Methods_With_Attribute(
                    typeof(ValidatorAttribute),
                    m => (int)m.GetCustomAttribute<ValidatorAttribute>()!.Order
                );
    }
}
