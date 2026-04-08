namespace CRM.Model;

public class Activitys
{
    public int ActivityId { get; set; }
    public int CustomerId { get; set; }
    public DateTime Date { get; set; }
    public string Note { get; set; } = "";
}