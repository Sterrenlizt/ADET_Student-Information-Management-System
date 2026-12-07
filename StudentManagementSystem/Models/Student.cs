using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Models
{
    public class Student
    {
        [Required(ErrorMessage = "Student ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Student ID must be greater than 0.")]
        public int StudentId { get; set; }

        [Required(ErrorMessage = "Full Name is required.")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Course is required.")]
        public string Course { get; set; } = string.Empty;

        [Required(ErrorMessage = "Year Level is required.")]
        [Range(1, 4, ErrorMessage = "Year Level must be between 1 and 4.")]
        public int YearLevel { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        public string Email { get; set; } = string.Empty;
    }
}