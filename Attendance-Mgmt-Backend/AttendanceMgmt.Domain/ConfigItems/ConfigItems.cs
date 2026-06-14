using AttendanceMgmt.Domain.Entities;

namespace AttendanceMgmt.Domain.ConfigItems;

public class ConfigItems
{
    public static string LoginSuccess = "Login successful";
    public static string InvalidEmailOrPassword = "Invalid email or password";
    public static string AttendanceFetched ="Attendance Fetched Successfully";
    public static string InvalidYear= "Invalid Year Enter Valid Year";
    public static string EmployeeDelete =  "Employee Deleted Successfully";
    public static string FailedToDelete =  "Failed to delete employee";
    public static string InvalidDate = "Filling attendance is allowed only for today.";
    public static string AlreadyAttendanceFilled = "Attendance already filled.";
    public static string AttendanceFilled = "Attendance Filled Successfully";
    public static string FailedToFill ="Failed to Fill Attedance"; 
    public static string InvalidHolidayDate = "Enter Valid Date ";
    public static string HolidayExists = "Holiday on this Date Already Exits";
    public static string HolidayAdded = "Holiday Added Successfully";
    public static string InvalidLeaveDate= "End Date Can't be Greater than Start date";
    public static string ConflictLeaveDate ="Your Leave Request date conflicting with previos request";
    public static string ContainOnlyWeekend= "Cannot apply leave  on holidays or weekends.";
    public static string LeaveRequestSubmitted ="Leave Request Submitted Sucessfully";
    public static string HolidayNotFound = "Holiday not found";
    public static string HolidayCantDelete= "you cant delete this holiday";
    public static string Usernotfound = "User Not Found";
    public static string TooManyRequests="Too many requests. Please try again later.";
    public static string LeaveRequestNotFound = "Leave Request not found";
    public static string LeaveRejected="Leave Request Rejected!";
    public static string LeaveProcessed = "Leave request already processed";
    public static string LeaveApproved = "Leave Request Approved";
    public static string LeaveCancelled = "Leave request Cancelled";
    public static string LeaveInvalidState = "Leave is in an invalid state and cannot be cancelled.";
    public static string FirsrtHalfAllowed = "Only First half attendance allowed.";
    public static string SecondHalfAllowed =  "Only Second half attendance allowed.";
    public static string LeaveBalanceNotAvailable = "Leave Balance Data not Available";
    public static string LeaveRequestBeforeDays ="Leave request cannot be applied more than 7 days in advance.";
    public static string LeaveAvailable = "you have approved leave on this day";
    public static string LeaveNoTCancel = "Leave cannot be cancelled once it has started.";
    public static string AttendanceAvailable ="Attendance available for the leave date ";
    public static string NotHaveApprovedLeave = "You don't have any approved half day leave for today";
    public static string EmailExists ="Email already exists";
    public static string UserCreated ="User created successfully";
    public static string LeaveStarted="Leave started you cant cancel it ";
    public static string AttendanceNotFound = "Attendance Not Found" ;
    public static string AttendanceRequestAvailable = "Attendance Request Available";
    public static string AttendanceRegularizeSameREquest = "No change in  attendance request";
    public static string AttendanceRegularizeApplied = "Attendance Regularixe Request Applied";
    public static string CencelRegularizeRequest= "Regularize Reguest Cancelled";
    public static string RegularizeRequestNotFound = "Regularize Request not found";
    public static string RegularixeRequestInvalidState = "Request not in pending status ";
    public static string RejectRegularizeRequest = "Rrgularize Request Rejected";
    public static string ApproveRegularizeRequest = "Regularize Request Approved";
}