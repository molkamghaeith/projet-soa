public class Invoice
{
    public string Id { get; set; }
    public string StudentId { get; set; }
    public double Amount { get; set; }       // ✅ ajouter
    public string Description { get; set; } // ✅ ajouter
    public DateTime Date { get; set; }
    public string Content { get; set; }     // ✅ ajouter
}
