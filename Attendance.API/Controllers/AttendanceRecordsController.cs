using Attendance.Domain;
using Attendance.API.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace Attendance.API.Controllers;

[Route("api/attendancerecords")]
public class AttendanceRecordsController(IRepository<AttendanceRecord> repository, EntityValidator validator)
    : CrudController<AttendanceRecord, AttendanceRecordRequest>(repository, validator)
{
    protected override void Apply(AttendanceRecord entity, AttendanceRecordRequest request)
    {
        entity.ClassSessionId = request.ClassSessionId;
        entity.StudentId = request.StudentId;
        entity.Status = request.Status;
        entity.Comment = request.Comment;
    }
}
