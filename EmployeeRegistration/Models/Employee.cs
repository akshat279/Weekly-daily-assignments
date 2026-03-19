using System.ComponentModel.DataAnnotations;

public class Employee
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    [MinLength(3, ErrorMessage = "Name must be at least 3 characters long.")]
    public string Name { get; set; }

    [Range(10000, 500000, ErrorMessage = "Salary must be between 10,000 and 5,00,000.")]
    public decimal Salary { get; set; }

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid Email format.")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Joining Date is required.")]
    [DataType(DataType.Date)]
    public DateTime JoiningDate { get; set; }
}