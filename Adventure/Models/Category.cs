using Adventure.Model.Base;
using System.ComponentModel.DataAnnotations;

namespace Adventure.Model
{
    public class Category:BaseEntity
    {
        [Required(ErrorMessage = "You must give category name"), MaxLength(50), MinLength(2)]
        public string? Name { get; set; }
        public List<Employee>? Employees { get; set; }
    }
}
