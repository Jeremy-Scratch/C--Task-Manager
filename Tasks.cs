using System.Text.Json.Serialization;
public class Task
{
    public int ID { get; set; }
    public string? Description { get; set; }
    public statusTask State { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public Task() //CONSTRUCTOR
    {
        CreatedAt = DateTime.Now;
    }
}