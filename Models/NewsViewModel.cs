using System.ComponentModel.DataAnnotations;

namespace IStorE.Models
{
    public class NewsViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Не указано фото")]
        [FileExtensions(Extensions = "jpg,jpeg,png,gif", ErrorMessage = "Формат файла должен быть jpg, jpeg, png или gif.")]
        public IFormFile Image { get; set; }

		[Required(ErrorMessage = "Не указано название")]
		[StringLength(10000, MinimumLength = 5, ErrorMessage = "Длина строки должна быть от 5 до 1000 символов")]
		public string Name { get; set; }

		[Required(ErrorMessage = "Не указано описание")]
		[StringLength(10000, MinimumLength = 5, ErrorMessage = "Длина строки должна быть от 5 до 10000 символов")]
		public string Description { get; set; }

		public DateTime Date { get; set; }
    }
}
