namespace CRM.Model;

public class Opportunity
{
    public int OpportunityId { get; set; }
    public int CustomerId { get; set; }
    public int? ProductId { get; set; }
    public string Name { get; set; } = "";
    public decimal Value { get; set; }
    public DateTime? ExpectedCloseDate { get; set; }
    public string Status { get; set; } = "New";
    public string Note { get; set; } = "";
}