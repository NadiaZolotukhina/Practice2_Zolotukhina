namespace VetClinic.Models;

public class Pet
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string OwnerName { get; set; } = "";
    public string Species { get; set; } = "";
    public DateTime BirthDate { get; set; }
    public decimal Weight { get; set; }

    // Допоміжна властивість, яка перевіряє, чи тварині менше 1 року 
    public bool IsBaby => BirthDate > DateTime.Today.AddYears(-1);
}