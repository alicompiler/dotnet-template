namespace GraphqlApi.Types;

[QueryType]
public static partial class Query
{
    public static string Hello()
    {
        return "Hello, World!";
    }
}
