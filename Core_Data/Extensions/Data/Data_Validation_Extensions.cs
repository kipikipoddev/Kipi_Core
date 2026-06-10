using System.Reflection;

namespace Core_Data;

public static class Data_Validation_Extensions
{
    public static void Validate(this Data parent, Data child)
    {
        Check_Valid_Parent(parent, child);
        Check_Valid_Only_Child(parent, child);
        Check_Has_Children(child);
        Check_Dependednt(parent, child);
    }

    private static void Check_Valid_Parent(Data parent, Data child)
    {
        var valid_parents = child.GetType().Get_Valid_Parents();
        if (Is_Parent_Valid(valid_parents, parent.GetType()).Not())
            throw new Invalid_Parent_Exception(parent, child);
    }

    private static bool Is_Parent_Valid(Type[] parents, Type parent) =>
        parents.Length == 0 || parents.Any(t => parent.IsAssignableTo(t));

    private static Type[] Get_Valid_Parents(this Type type) =>
        type.Get_Types_of_Attribute(typeof(Valid_ParentAttribute<>));

    private static void Check_Valid_Only_Child(Data parent, Data child)
    {
        if (Has_More_Then_One(parent, child))
            throw new Invalid_Child_Exception(parent, child);
    }

    private static bool Has_More_Then_One(Data parent, Data child) =>
        child.GetType().GetCustomAttribute<Only_ChildAttribute>() != null
        && parent.Child(child.GetType()) != null;

    private static void Check_Has_Children(Data data)
    {
        var missign_child = Get_Needed_Children(data)
            .FirstOrDefault(child_type => data.Child(child_type) == null);
        if (missign_child != null)
            throw new Missing_Child_Exception(data, missign_child);
    }

    private static Type[] Get_Needed_Children(Data data) =>
        data.GetType().Get_Types_of_Attribute(typeof(Needed_ChildAttribute<>));

    private static void Check_Dependednt(Data parent, Data child)
    {
        var missing_depended = Get_Dependent(child)
            .FirstOrDefault(dependent_type => !parent.Has_Child(dependent_type));
        if (missing_depended != null)
            throw new Missing_Dependency_Exception(parent, missing_depended);
    }

    private static Type[] Get_Dependent(Data data) =>
        data.GetType().Get_Types_of_Attribute(typeof(DependentAttribute<>));
}
