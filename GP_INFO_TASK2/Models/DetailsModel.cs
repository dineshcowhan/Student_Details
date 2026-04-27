using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GP_INFO_TASK2.Models
{
    [Table("Studentdetails")]
    public class DetailsModel
    {
        [Key]
        public int StudentId { get; set; }
        public string? StudentName { get; set; }
        public string? Gender { get; set; }
        public string? Country { get; set; }
        public string? State { get; set; }
        public string? City { get; set; }
    }
}
