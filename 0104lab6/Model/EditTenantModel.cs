namespace _0104lab6.Model;

public class EditTenantModel
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public int ResidentsCount { get; set; }
    public decimal LivingArea { get; set; }
    public string ApartmentType { get; set; } = string.Empty;
    public int TariffId { get; set; }
}