namespace _0104lab6.Model;

public class TariffDto
{
    public int Id { get; set; }
    public string ApartmentType { get; set; } = string.Empty;
    public decimal CostPerSquareMeter { get; set; }
    public decimal UtilityCostPerPerson { get; set; }
}