using System.Reflection;

namespace Core_Data;

public static class Command_Send_Extensions
{
    extension(Command cmd)
    {
        public bool Send_Sync() => cmd.Send().Result;

        public async Task<bool> Send()
        {
            if (!cmd.Is_Valid())
                return false;
            await cmd.Invoke_Handlers();
            return true;
        }

        private async Task Invoke_Handlers()
        {
            try
            {
                foreach (var handler in cmd.Get_Handlers())
                {
                    var task = handler.Invoke(cmd);
                    if (task is Task t)
                        await t;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        private MethodInfo[] Get_Handlers() =>
            cmd.GetType()
                .Get_Methods_With_Attribute(
                    typeof(HandlerAttribute),
                    m => (int)m.GetCustomAttribute<HandlerAttribute>()!.Order
                );
    }
}
