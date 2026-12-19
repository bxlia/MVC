using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ContosoUniversity.Models
{
	public class Department
	{
		public int DepatmentID { get; set; }
		[StringLength(50, MinimumLength = 3)]
		public string Name { get; set; }
		[DataType(DataType.Date)]
		[Column(TypeName = "money")]
		public decimal Budget { get; set; }
		[DataType(DataType.Time)]
		[DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
		public DateTime StartDate { get; set; }
		public int? InstructorID { get; set; }
		public Instructor Administrator { get; set; }

		//Navigation properties:
		ICollection<Course> Courses { get; set; }

	}
}
