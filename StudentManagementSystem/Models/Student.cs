using Microsoft.VisualBasic;
using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Models
{
    public class Student
    {
        [Required(ErrorMessage = "Student ID is required.")]
        public int StudentID { get; set; }

        [Required(ErrorMessage = "Full Name is required.")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Course is required.")]
        public string Course { get; set; }

        [Required(ErrorMessage = "Year Level is required.")]
        [Range(1, 4, ErrorMessage = "Year level must be between 1 and 4.")]
        public int YearLevel { get; set; 

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        public string Email { get; set; } = string.Empty;
    }
}
