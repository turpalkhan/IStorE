using System.ComponentModel.DataAnnotations;

namespace IStorE.Models
{
    public class PhoneViewModels
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Не указано фото")]
        [FileExtensions(Extensions = "jpg,jpeg,png,gif", ErrorMessage = "Формат файла должен быть jpg, jpeg, png")]
        public IFormFile Image { get; set; }
        public string Name { get; set; }
        public string Gb { get; set; }
        public string Baground { get; set; }

		[Required(ErrorMessage = "Не указана цена")]
		[Range(1, 1000000, ErrorMessage = "Недопустимое значение")]
		public int Sale { get; set; }

		[Required(ErrorMessage = "Не указано количество")]
		[Range(1, 1000, ErrorMessage = "Недопустимое значение")]
		public int Amount{ get; set; }
    }
}
