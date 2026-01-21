using System.ComponentModel.DataAnnotations;

namespace Adventure.ViewModels.Employee
{
    public class CreateEmployeeVM
    {
        [Required]
        public string Name { get; set; }
        [Required]
        public IFormFile File { get; set; }
        [Required]
        public int CategoryId { get; set; }
    }
}
