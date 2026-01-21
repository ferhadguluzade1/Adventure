using System.ComponentModel.DataAnnotations;

namespace Adventure.ViewModels.Employee
{
    public class UpdateEmployeeVM
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public string ImgPath { get; set; }
        public IFormFile? File { get; set; }
        [Required]
        public int CategoryId { get; set; }
    }
}
