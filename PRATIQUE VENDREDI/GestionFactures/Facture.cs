namespace GestionFactures;

public class Facture
{
    public int Id { get; set; }
    public string Numero { get; set; } = string.Empty;
    public DateTime DateFacture { get; set; } = DateTime.Today;
    public decimal Montant { get; set; }
    public string Devise { get; set; } = string.Empty;
    public string DelaiPaiement { get; set; } = string.Empty;
    public string MoyenPaiement { get; set; } = string.Empty;
    public string Observation { get; set; } = string.Empty;
}
