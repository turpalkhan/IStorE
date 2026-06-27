using System.ComponentModel.DataAnnotations;

namespace IStorE.Models
{
    public class FavoriteView
    {
        public int Id { get; set; }
        public byte[] Image { get; set; }
        public string Name { get; set; }
        public string Gb { get; set; }
        public string Baground { get; set; }
        public int Sale { get; set; }

     
        [Range(1, 20, ErrorMessage = "Максимальное значение 20")]
        public int Amount { get; set; }
        public string ErrorMessage {get; set;}

		public int PhoneId { get; set; }
		public int UserId { get; set; }
	}
}
