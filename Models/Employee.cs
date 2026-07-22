namespace EmployeeManagementConsole.Models;

public class Employee{
    public int Id {get;set;}
    public string Name {get; set;} =""; //example for non-nullable - value is mandatory
    public string Department {get; set;}=""; //example for non-nullable - value is mandatory
    public decimal Salary {get; set;}
    public string? Email {get; set;} // example for nullable - the value may be optional
}