using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;



namespace IStorE.Models
{
    public class RegistrView
    {
        [Required(ErrorMessage = "Не указано имя")]
        [RegularExpression(@"^[a-zA-Zа-яА-Я]+$", ErrorMessage = "Пожалуйста, вводите только буквы, без пробелов")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Не указана фамилия")]
		[RegularExpression(@"^[a-zA-Zа-яА-Я]+$", ErrorMessage = "Пожалуйста, вводите только буквы, без пробелов")]
		public string Surname { get; set; }

        [Required(ErrorMessage = "Не указан логин")]
        [StringLength(50, MinimumLength = 5, ErrorMessage = "Длина пароля должна быть от 5 до 50 символов")]
        public string Login { get; set; }

        [Required(ErrorMessage = "Не указан пароль")]
        [StringLength(50, MinimumLength = 7, ErrorMessage = "Длина пароля должна быть от 7 до 50 символов")]
        public string Password { get; set; }

        [EmailAddress(ErrorMessage = "Некорректный адрес электронной почты")]
        [Remote(action: "CheckEmail", controller: "Autification", ErrorMessage = "Email уже используется")]
        [Required(ErrorMessage = "Не указана почта")]
        public string Email { get; set; }
    }
}
