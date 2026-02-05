using _0104lab6.Model;

namespace _0104lab6.DataAccess;

public class TariffRepository
{
    public async Task<List<TariffDto>> GetAllAsync()
    {
        var query = @"
            query {
                tariffs {
                    id
                    apartmentType
                    costPerSquareMeter
                    utilityCostPerPerson
                }
            }";
        return await Query.ExecuteQueryReturnListAsync<TariffDto>("tariffs", query);
    }

    public async Task<List<TariffDto>> GetForSelectAsync()
    {
        var query = @"
            query {
                tariffs {
                    id
                    apartmentType
                }
            }";
        return await Query.ExecuteQueryReturnListAsync<TariffDto>("tariffs", query);
    }
}