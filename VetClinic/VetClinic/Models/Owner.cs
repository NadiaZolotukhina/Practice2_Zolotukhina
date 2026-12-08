using System.ComponentModel.DataAnnotations; // Атрибути перевірки та підписів

namespace VetClinic.Models;

public class Owner
{
    public int Id { get; set; } // Первинний ключ таблиці Owners

    [Required(ErrorMessage = "Поле «{0}» обов'язкове.")] // Обов'язкове поле (NOT NULL у БД)
    [StringLength(80, MinimumLength = 2, ErrorMessage = "Поле «{0}» має містити від {2} до {1} символів.")] // Довжина 2–80
    [Display(Name = "ПІБ власника")] // Підпис для інтерфейсу
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Поле «{0}» обов'язкове.")]
    [StringLength(20, ErrorMessage = "Не більше {1} символів.")] // Обмеження довжини номера
    [Display(Name = "Телефон")]
    public string Phone { get; set; } = "";

    [Required(ErrorMessage = "Поле «{0}» обов'язкове.")]
    [StringLength(120, ErrorMessage = "Не більше {1} символів.")] // Обмеження довжини адреси
    [Display(Name = "Адреса")]
    public string Address { get; set; } = "";

    public List<Pet> Pets { get; set; } = new(); // Колекція тварин цього власника («один до багатьох»)
}