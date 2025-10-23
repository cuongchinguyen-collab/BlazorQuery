

namespace BlazorQuery.Core.BuildingBlocks;

public class QueryKey
{
    public object[] Parts { get; }

    public QueryKey(params object[] parts)
    {
        Parts = parts;
    }

    public override bool Equals(object? obj)
    {
        if (obj is not QueryKey other || Parts.Length != other.Parts.Length)
            return false;

        for (int i = 0; i < Parts.Length; i++)
        {
            if (!DeepEquals(Parts[i], other.Parts[i]))
                return false;
        }

        return true;
    }

    public override int GetHashCode()
    {
        var json = System.Text.Json.JsonSerializer.Serialize(Parts);
        return json.GetHashCode();
    }

    private static bool DeepEquals(object? a, object? b)
    {
        if (a == null && b == null) return true;
        if (a == null || b == null) return false;

        var jsonA = System.Text.Json.JsonSerializer.Serialize(a);
        var jsonB = System.Text.Json.JsonSerializer.Serialize(b);
        return jsonA == jsonB;
    }

    public override string ToString()
        => System.Text.Json.JsonSerializer.Serialize(Parts);
}
