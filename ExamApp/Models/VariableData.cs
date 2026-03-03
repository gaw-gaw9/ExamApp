using ExamApp.Data;

namespace ExamApp.Models;

public class VariableData
{
    public static Request selectedRequest {get; set;}
    public static User selectedUser {get; set;}
    public static Role selectedRole {get; set;}
    public static Status SelectedStatus {get; set;}
    public static User CurrentUser { get; set; } 
}