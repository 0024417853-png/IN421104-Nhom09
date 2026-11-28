namespace AgriOCOP.Domain.Entities;
public class HarvestBatch
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string BatchCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int OcopStar { get; set; }
    public string Region { get; set; } = string.Empty;         
    public string ProducerName { get; set; } = string.Empty;   
    public DateTime HarvestDate { get; set; }
    public DateTime ExpiryDate { get; set; }
    public string TraceToken { get; set; } = string.Empty;
    public bool IsVerified { get; set; } = false;             
    public Guid FarmerId { get; set; }
}