using System.ComponentModel.DataAnnotations;

namespace IStorE.Models
{
    public class PhoneEditNewModels
    {
        public int Id { get; set; }

        [FileExtensions(Extensions = "jpg,jpeg,png,gif", ErrorMessage = "Формат файла должен быть jpg, jpeg, png")]
        [Required(ErrorMessage = "Не указано фото")]
		public IFormFile Image { get; set; }
        public string Name { get; set; }
        public string Gb { get; set; }
        public string Baground { get; set; }

		[Required(ErrorMessage = "Не указана цена")]
		[Range(1, 1000000, ErrorMessage = "Недопустимое значение")]
		public int Sale { get; set; }

		[Required(ErrorMessage = "Не указано количество")]
		[Range(1, 10000, ErrorMessage = "Недопустимое значение")]
		public int Amount { get; set; }
	}
}

