namespace Core_Tests;

internal class Path_Info
{
    private const string Tests_Folder_Path = @".\..\..\..\Tests_Files\{0}.json";
    public string Path { get; }

    private static TestContext.TestAdapter Test => TestContext.CurrentContext.Test;

    public Path_Info() => Path = string.Format(Tests_Folder_Path, Get_Prefix());

    private static string Get_Prefix() =>
        Add_Case_To_Prefix($"{Test.DisplayName}\\{Test.MethodName}");

    private static string Add_Case_To_Prefix(string prefix) =>
        Test.Arguments.Length == 0 ? prefix : $"{prefix}_{Get_Cases()}";

    private static string Get_Cases() => string.Join('_', Get_Args());

    private static IEnumerable<string?> Get_Args() => Test.Arguments.Select(arg => arg!.ToString());
}
