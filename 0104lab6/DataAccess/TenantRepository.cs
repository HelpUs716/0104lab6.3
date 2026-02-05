using _0104lab6.Model;

namespace _0104lab6.DataAccess;

public class TenantRepository
{
    public async Task<List<TenantDto>> GetAllAsync()
    {
        var query = @"
            query {
                tenants {
                    id
                    fullName
                    residentsCount
                    livingArea
                    apartmentType
                    debt
                    tariffId
                }
            }";
        return await Query.ExecuteQueryReturnListAsync<TenantDto>("tenants", query);
    }

    public async Task<List<TenantDto>> GetDebtorsAsync()
    {
        var query = @"
            query {
                debtors {
                    id
                    fullName
                    debt
                }
            }";
        return await Query.ExecuteQueryReturnListAsync<TenantDto>("debtors", query);
    }

    public async Task<TenantDto> GetByIdAsync(int id)
    {
        var query = $@"
            query {{
                tenants(where: {{id: {id}}}) {{
                    id
                    fullName
                    residentsCount
                    livingArea
                    apartmentType
                    debt
                    tariffId
                }}
            }}";
        var result = await Query.ExecuteQueryReturnListAsync<TenantDto>("tenants", query);
        return result.FirstOrDefault() ?? new TenantDto();
    }

    public async Task<TenantDto> CreateAsync(CreateTenantModel model)
    {
        var query = $@"
            mutation {{
                addTenant(tenant: {{
                    fullName: ""{model.FullName.Replace("\"", "\\\"")}"",
                    residentsCount: {model.ResidentsCount},
                    livingArea: {model.LivingArea},
                    apartmentType: ""{model.ApartmentType.Replace("\"", "\\\"")}"",
                    tariffId: {model.TariffId}
                }}) {{
                    id
                    fullName
                    residentsCount
                    livingArea
                    apartmentType
                    debt
                    tariffId
                }}
            }}";
        return await Mutation.ExecuteMutationAsync<TenantDto>("addTenant", query);
    }

    public async Task<TenantDto> UpdateAsync(EditTenantModel model)
    {
        var query = $@"
            mutation {{
                updateTenant(id: {model.Id}, tenant: {{
                    fullName: ""{model.FullName.Replace("\"", "\\\"")}"",
                    residentsCount: {model.ResidentsCount},
                    livingArea: {model.LivingArea},
                    apartmentType: ""{model.ApartmentType.Replace("\"", "\\\"")}"",
                    tariffId: {model.TariffId}
                }}) {{
                    id
                    fullName
                    residentsCount
                    livingArea
                    apartmentType
                    debt
                    tariffId
                }}
            }}";
        return await Mutation.ExecuteMutationAsync<TenantDto>("updateTenant", query);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var query = $@"
            mutation {{
                deleteTenant(id: {id})
            }}";
        var result = await Mutation.ExecuteMutationAsync<bool>("deleteTenant", query);
        return result;
    }
}