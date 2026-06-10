using System.Reflection;

namespace Core_Data;

public static class Request_Extensions
{
    extension(Request req)
    {
        public T Send<T>() => (T)req.Send();

        public object Send() => !req.Is_Valid() ? default : req.Get_Handler().Invoke(req);

        private MethodInfo Get_Handler() =>
            req.GetType().Get_Methods_With_Attribute(typeof(HandlerAttribute)).First();
    }
}
