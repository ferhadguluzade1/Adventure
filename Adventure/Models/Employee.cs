using Adventure.Model.Base;
using System.ComponentModel.DataAnnotations;

namespace Adventure.Model
{
    public class Employee:BaseEntity
    {
        public string? ImgPath { get; set; }
        [Required(ErrorMessage ="You must give name"), MaxLength(50), MinLength(2)]
        public string? Name { get; set; }
        [Required(ErrorMessage = "You must give position"), MaxLength(50), MinLength(2)]
        public string? Position { get; set; }

        [Required(ErrorMessage = "You must give social media link"), MaxLength(50), MinLength(2)]
        public string? Links { get; set; }
        /*
        public int CategoryId { get; set; }*/
        public Category? Category { get; set; }
    }
}
