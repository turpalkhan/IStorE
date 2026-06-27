using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;


namespace IStorE.Models
{
    public class RecoveryView
    {
        [EmailAddress(ErrorMessage = "Некорректный адрес электронной почты")]
        [Required(ErrorMessage = "Не указана почта")]
        public string Email { get; set; }

        [Range(0, 9999, ErrorMessage = "Парол 4 - значный")]
        public int Psw { get; set; }

        [Remote(action: "CheckPassword", controller: "Autification", ErrorMessage = "Не правильный код подтверждения")]
        [Required(ErrorMessage = "Не указана пароль")]
        public int InputPsw { get; set; }

        [Required(ErrorMessage = "Не указан пароль")]
        [StringLength(50, MinimumLength = 7, ErrorMessage = "Длина строки должна быть от 7 до 50 символов")]
        public string NewPassword { get; set;}

        [Required(ErrorMessage = "Не указан пароль")]
        [Compare("NewPassword", ErrorMessage = "Пароли не совпадают")]
        public string RepeatPassword { get; set;}
    }
}
