using System.ComponentModel.DataAnnotations;

namespace VetClinic.Models;

public class Pet
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Поле «{0}» обов'язкове.")]
    [StringLength(50, MinimumLength = 1, ErrorMessage = "Поле «{0}» має містити від {2} до {1} символів.")]
    [Display(Name = "Кличка тварини")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Поле «{0}» обов'язкове.")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "Поле «{0}» має містити від {2} до {1} символів.")]
    [Display(Name = "ПІБ власника")]
    public string OwnerName { get; set; } = "";

    [Required(ErrorMessage = "Поле «{0}» обов'язкове.")]
    [RegularExpression(@"^(Кіт|Кішка|Собака|Папуга|Кролик|Хом'як)$",
        ErrorMessage = "Оберіть вид зі списку: Кіт, Кішка, Собака, Папуга, Кролик або Хом'як.")]
    [Display(Name = "Вид тварини")]
    public string Species { get; set; } = "";

    [DataType(DataType.Date)]
    [Display(Name = "Дата народження")]
    public DateTime BirthDate { get; set; }

    [Range(0.01, 150.0, ErrorMessage = "Поле «{0}» має бути від {1} до {2} кг.")]
    [Display(Name = "Вага (кг)")]
    public decimal Weight { get; set; }

    public bool IsBaby => BirthDate > DateTime.Today.AddYears(-1);
}