using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage ="Required!!!!!!!!!!!!") ]
        [MaxLength(10,ErrorMessage ="maximum letters for name just 10") ]
        [MinLength(3,ErrorMessage = "letters for name at least 3")]
        public string Name { get; set; }
        public string Description { get; set; }
    }  
}
