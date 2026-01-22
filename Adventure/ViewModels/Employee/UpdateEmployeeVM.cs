using System.ComponentModel.DataAnnotations;

namespace Adventure.ViewModels.Employee
{
    public class UpdateEmployeeVM
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "name must be given")]
        [MaxLength(50, ErrorMessage ="max length")]
        [MinLength(2, ErrorMessage ="min lenght")]
        public string Name { get; set; }
        public string ImgPath { get; set; }
        public IFormFile? File { get; set; }
        [Required(ErrorMessage = "category id must be given")]
        public int CategoryId { get; set; }
    }
}
