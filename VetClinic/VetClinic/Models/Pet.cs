using System.ComponentModel.DataAnnotations; // Атрибути валідації
using System.ComponentModel.DataAnnotations.Schema; // Атрибут [Column] для типу стовпця в БД

namespace VetClinic.Models;

public class Pet
{
    public int Id { get; set; } // Первинний ключ таблиці Pets

    [Required(ErrorMessage = "Поле «{0}» обов'язкове.")]
    [StringLength(50, MinimumLength = 1, ErrorMessage = "Поле «{0}» має містити від {2} до {1} символів.")]
    [Display(Name = "Кличка тварини")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Поле «{0}» обов'язкове.")]
    [RegularExpression(@"^(Кіт|Кішка|Собака|Папуга|Кролик|Хом'як)$",
        ErrorMessage = "Оберіть вид зі списку: Кіт, Кішка, Собака, Папуга, Кролик або Хом'як.")]
    [Display(Name = "Вид тварини")]
    public string Species { get; set; } = "";

    [Required(ErrorMessage = "Вкажіть дату народження.")]
    [DataType(DataType.Date)] // Показувати поле дати без часу
    [DisplayFormat(DataFormatString = "{0:dd.MM.yyyy}")] // Формат дати у списках і деталях
    [Display(Name = "Дата народження")]
    public DateTime BirthDate { get; set; }

    [Required(ErrorMessage = "Вкажіть вагу тварини.")]
    [Range(0.01, 150.0, ErrorMessage = "Поле «{0}» має бути від {1} до {2} кг.")]
    [Column(TypeName = "decimal(6,2)")] // Точний тип у SQL Server (до 9999.99), щоб EF Core не попереджав
    [DisplayFormat(DataFormatString = "{0:N2} кг")] // Формат ваги за варіантом № 13
    [Display(Name = "Вага")]
    public decimal Weight { get; set; }

    [Required(ErrorMessage = "Оберіть власника.")]
    [Display(Name = "Власник")]
    public int OwnerId { get; set; } // Зовнішній ключ на таблицю Owners

    public Owner? Owner { get; set; } // Навігаційна властивість (? — щоб форма не вимагала весь об'єкт)

    public bool IsBaby => BirthDate > DateTime.Today.AddYears(-1); // Обчислюється в коді, у БД не створюється
}