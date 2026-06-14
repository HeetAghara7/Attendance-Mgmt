namespace AttendanceMgmt.Domain.StaticClass;

public static class Roles
{
    public const string Manager = "Manager";
    public const string Employee = "Employe";
    public const string ManagerOrEmployee = Manager + "," + Employee;
}
