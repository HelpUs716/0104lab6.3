using GraphQL;
using GraphQL.Client.Http;
using GraphQL.Client.Serializer.SystemTextJson;
using System.Text.Json;

namespace _0104lab6.DataAccess;

public class Mutation
{
    private static GraphQLHttpClient? _graphQLHttpClient;

    static Mutation()
    {
        var uri = new Uri("https://localhost:7205/graphql");
        _graphQLHttpClient = new GraphQLHttpClient(uri, new SystemTextJsonSerializer());
    }

    public static async Task<T> ExecuteMutationAsync<T>(string graphQLQueryType, string completeQueryString)
    {
        if (_graphQLHttpClient == null) throw new InvalidOperationException("Client not initialized");

        var request = new GraphQLRequest { Query = completeQueryString };
        var response = await _graphQLHttpClient.SendMutationAsync<JsonElement>(request);

        var data = response.Data.GetProperty(graphQLQueryType);
        var json = data.ToString();
        return JsonSerializer.Deserialize<T>(json)!;
    }
}