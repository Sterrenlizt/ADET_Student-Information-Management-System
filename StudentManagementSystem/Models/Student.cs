using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Models
{
    public class Student
    {
        [Required(ErrorMessage = "Please enter a Student ID.")]
        [Range(1, int.MaxValue, ErrorMessage = "Student ID must be 1 or higher.")]
        public int StudentId { get; set; }

        [Required(ErrorMessage = "Please enter the student's full name.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Full Name must be between 2 and 100 characters.")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter a course.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Course must be between 2 and 50 characters.")]
        public string Course { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter a year level.")]
        [Range(1, 4, ErrorMessage = "Year Level must be from 1 to 4.")]
        public int YearLevel { get; set; }

        [Required(ErrorMessage = "Please enter an email address.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address (e.g., name@example.com).")]
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Enter a valid email address with a domain (e.g., name@example.com).")]
        public string Email { get; set; } = string.Empty;
    }
}