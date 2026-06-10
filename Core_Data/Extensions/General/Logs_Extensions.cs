using System.Text;

namespace Core_Data;

public static class Logs_Extensions
{
    private const string File_Path = @".\..\log.txt";
    private const bool Is_File = false;
    private static int indentation = 1;

    public static void Log_Start(this string name)
    {
        Write(Get_Prefix() + name);
        indentation++;
    }

    public static void Log_End(this string name)
    {
        indentation--;
        Write(Get_Prefix() + name);
    }

    private static void Write(string message)
    {
        if (Is_File)
            File.AppendAllText(File_Path, message + '\n');
        else
            Console.WriteLine(message);
    }

    private static string Get_Prefix()
    {
        var sb = new StringBuilder();
        sb.Append(DateTime.Now.ToString("HH:mm:ss:ff"));
        for (int i = 0; i < indentation; i++)
            sb.Append('\t');
        return sb.ToString();
    }
}
