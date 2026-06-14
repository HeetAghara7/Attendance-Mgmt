using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace AttendanceMgmt.Domain.Entities;

public class PublicHoliday
{
    public int Id { get; set; }
    public string Name { get; set; } =string.Empty;
    public DateOnly Date { get; set; } 
    [ForeignKey("CreatedByUser")]
    public int CreatedBy { get; set; }
    public User CreatedByUser { get; set; }=null!;
    
}
