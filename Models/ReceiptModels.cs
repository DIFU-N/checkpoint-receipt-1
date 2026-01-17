using System.ComponentModel.DataAnnotations;

namespace _9.models;

public class Receipt
{
    [Key]
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public decimal Amount { get; set; }
    public string Description { get; set; } = string.Empty;
}

public class ReceiptCreateModel
{
    public DateTime InvoiceDate { get; set; } = DateTime.Today;
    public string InvoiceNumber { get; set; } = "";
    public string? RecipientId { get; set; }
    public CustomRecipientModel CustomRecipient { get; set; } = new();
    public List<ReceiptItemCreateModel> Items { get; set; } = new();
}

public class ReceiptItemCreateModel
{
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "NGN";
    public string Item { get; set; } = "";
}

public class CustomRecipientModel
{
    public string Attention { get; set; } = "";
    public string Address { get; set; } = "";
    public string CompanyName { get; set; } = "";
}

public class RecipientDTO
{
    public string Id { get; set; } = "";
    public string CompanyName { get; set; } = "";
}
