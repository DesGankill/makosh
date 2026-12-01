namespace Makosh.Core;

public enum ToolAccess
{
    ReadOnly,
    Safe,
    ConfirmRequired,
    Blocked,
}

public static class ToolPermissions
{
    public static ToolAccess Level(string name)
    {
        foreach (var definition in ToolCatalog.All)
        {
            if (string.Equals(definition.Name, name, StringComparison.Ordinal))
            {
                return definition.Access;
            }
        }

        return ToolAccess.Blocked;
    }

    public static bool IsBlocked(ITool tool) => tool.Definition.Access == ToolAccess.Blocked;
}
