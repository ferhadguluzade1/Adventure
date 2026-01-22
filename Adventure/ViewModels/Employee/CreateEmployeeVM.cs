using System.ComponentModel.DataAnnotations;

namespace Adventure.ViewModels.Employee
{
    public class CreateEmployeeVM
    {
        [Required(ErrorMessage ="name must be given")]
        [MaxLength(50, ErrorMessage ="max length")]
        [MinLength(2, ErrorMessage ="min lenght")]
        public string Name { get; set; }
        [Required(ErrorMessage = "file must be choosen")]
        public IFormFile? File { get; set; }
        [Required(ErrorMessage = "category id must be choosen")]
        public int CategoryId { get; set; }
    }
}
