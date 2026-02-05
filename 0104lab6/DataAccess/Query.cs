using GraphQL;
using GraphQL.Client.Http;
using GraphQL.Client.Serializer.SystemTextJson;
using System.Text.Json;

namespace _0104lab6.DataAccess;

public class Query
{
    private static GraphQLHttpClient? _graphQLHttpClient;

    static Query()
    {
        var uri = new Uri("https://localhost:7205/graphql");
        _graphQLHttpClient = new GraphQLHttpClient(uri, new SystemTextJsonSerializer());
    }

    public static async Task<List<T>> ExecuteQueryReturnListAsync<T>(string graphQLQueryType, string completeQueryString)
    {
        if (_graphQLHttpClient == null) throw new InvalidOperationException("Client not initialized");

        var request = new GraphQLRequest { Query = completeQueryString };
        var response = await _graphQLHttpClient.SendQueryAsync<JsonElement>(request);

        var data = response.Data.GetProperty(graphQLQueryType).EnumerateArray();
        var result = new List<T>();
        foreach (var item in data)
        {
            var json = item.ToString();
            result.Add(JsonSerializer.Deserialize<T>(json)!);
        }

        return result;
    }

    public static async Task<T> ExecuteQueryAsync<T>(string graphQLQueryType, string completeQueryString)
    {
        if (_graphQLHttpClient == null) throw new InvalidOperationException("Client not initialized");

        var request = new GraphQLRequest { Query = completeQueryString };
        var response = await _graphQLHttpClient.SendQueryAsync<JsonElement>(request);

        var data = response.Data.GetProperty(graphQLQueryType);
        var json = data.ToString();
        return JsonSerializer.Deserialize<T>(json)!;
    }
}