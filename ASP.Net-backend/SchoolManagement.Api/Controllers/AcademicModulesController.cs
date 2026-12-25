using System.Security.Claims;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.Domain.Common;
using SchoolManagement.Domain.Entities;
using SchoolManagement.Infrastructure;
using SchoolManagement.Infrastructure.Identity;

namespace SchoolManagement.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/academic")]
public class AcademicModulesController(Context db, UserManager<User> users) : ControllerBase
{
    private int Tenant => int.TryParse(User.FindFirstValue("institutionId"), out var id) ? id : 0;
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
    private bool Is(string role) => User.IsInRole(role);
    private bool Valid => Tenant > 0 && UserId.Length > 0;
    private IQueryable<Student> Students => db.Students.Where(s => s.IdInstitution == Tenant && s.IsActive && !s.IsDeleted);
    private IQueryable<AcademicTask> Tasks => db.AcademicTasks.Where(t => t.IdInstitution == Tenant && !t.Subject.IsDeleted && !t.Professor.IsDeleted);

    [HttpGet("students")]
    [Authorize(Roles = "Director,Secretary,YearHead")]
    public async Task<IActionResult> StudentChoices(CancellationToken ct) => !Valid ? Forbid() : Ok(await Students.OrderBy(s => s.LastName1).ThenBy(s => s.Name1).Select(s => new { id=s.IdStud, name=s.Name1+" "+s.LastName1, course=s.Course.CourseName }).ToListAsync(ct));

    [HttpGet("family")]
    [Authorize(Roles = "Family,Director,Secretary")]
    public async Task<IActionResult> Family(CancellationToken ct)
    {
        if (!Valid) return Forbid();
        if (!Is(Roles.Family)) return Ok(await db.FamilyLinks.Where(l=>l.IdInstitution==Tenant && !l.Student.IsDeleted)
            .Select(l=>new { l.Id, studentId=l.StudentId, student=l.Student.Name1+" "+l.Student.LastName1, userName=db.Users.Where(u=>u.Id==l.FamilyUserId).Select(u=>u.UserName).FirstOrDefault() }).ToListAsync(ct));
        var linked = await db.FamilyLinks.Where(l=>l.IdInstitution==Tenant && l.FamilyUserId==UserId)
            .Select(l=>l.StudentId).ToListAsync(ct);
        var children = await Students.Where(s=>linked.Contains(s.IdStud)).Select(s=>new { id=s.IdStud, name=s.Name1+" "+s.LastName1, course=s.Course.CourseName }).ToListAsync(ct);
        var grades = await db.ProfessorStudentSubjects.Where(g=>linked.Contains(g.StudentSubject.IdStud) && g.StudentSubject.Student.IdInstitution==Tenant && g.StudentSubject.Subject.IdInstitution==Tenant && g.Professor.IdInstitution==Tenant)
            .Select(g=>new { studentId=g.StudentSubject.IdStud, subject=g.StudentSubject.Subject.NameSub, grade=g.StudentGrades }).ToListAsync(ct);
        var attendance = await db.Attendances.Where(a=>linked.Contains(a.IdStud) && a.Student.IdInstitution==Tenant && a.Subject.IdInstitution==Tenant)
            .GroupBy(a=>a.IdStud).Select(g=>new { studentId=g.Key, total=g.Count(), present=g.Count(a=>a.Status==AttendanceStatus.Present), absent=g.Count(a=>a.Status==AttendanceStatus.Absent), late=g.Count(a=>a.Status==AttendanceStatus.Late) }).ToListAsync(ct);
        return Ok(new { children, grades, attendance });
    }
    public record FamilyRequest([Required, StringLength(80)] string UserName, [StringLength(128)] string? Password, int StudentId);
    [HttpPost("family")]
    [Authorize(Roles = "Director,Secretary")]
    public async Task<IActionResult> LinkFamily(FamilyRequest request, CancellationToken ct)
    {
        if (!Valid) return Forbid();
        if (!await Students.AnyAsync(s=>s.IdStud==request.StudentId,ct)) return NotFound();
        await using var tx=await db.Database.BeginTransactionAsync(ct);
        var user=await users.FindByNameAsync(request.UserName.Trim());
        if(user is null){
            if(string.IsNullOrWhiteSpace(request.Password) || request.Password.Length<12) return BadRequest(new {message="Para crear una cuenta, indica una contraseña de al menos 12 caracteres."});
            user=new User {UserName=request.UserName.Trim()};
            var result=await users.CreateAsync(user,request.Password);
            if(!result.Succeeded) return BadRequest(new {message=string.Join(" ",result.Errors.Select(e=>e.Description))});
            result=await users.AddToRoleAsync(user,Roles.Family);
            if(!result.Succeeded) return BadRequest(new {message="No se pudo asignar el rol de familia."});
        } else {
            if(!await users.IsInRoleAsync(user,Roles.Family) || !await db.FamilyLinks.AnyAsync(l=>l.FamilyUserId==user.Id && l.IdInstitution==Tenant,ct) || await db.FamilyLinks.AnyAsync(l=>l.FamilyUserId==user.Id && l.IdInstitution!=Tenant,ct)) return Conflict(new {message="El usuario no está disponible para esta institución."});
        }
        if(await db.FamilyLinks.AnyAsync(l=>l.FamilyUserId==user.Id && l.StudentId==request.StudentId,ct)) return Conflict();
        db.FamilyLinks.Add(new FamilyLink{IdInstitution=Tenant,FamilyUserId=user.Id,StudentId=request.StudentId});
        await db.SaveChangesAsync(ct); await tx.CommitAsync(ct); return Ok();
    }
    [HttpDelete("family/{id:int}")]
    [Authorize(Roles = "Director,Secretary")]
    public async Task<IActionResult> Unlink(int id,CancellationToken ct){
        if(!Valid) return Forbid();
        var link=await db.FamilyLinks.FirstOrDefaultAsync(l=>l.Id==id && l.IdInstitution==Tenant,ct);
        if(link is null)return NotFound(); db.FamilyLinks.Remove(link); await db.SaveChangesAsync(ct); return NoContent();
    }
    [HttpGet("subjects")]
    [Authorize(Roles="Professor")]
    public async Task<IActionResult> Subjects(CancellationToken ct){
        if(!Valid)return Forbid();
        return Ok(await db.ProfessorSubjects.Where(p=>p.Professor.UserId==UserId && p.Professor.IdInstitution==Tenant && p.Subject.IdInstitution==Tenant && !p.Professor.IsDeleted && !p.Subject.IsDeleted)
        .Select(p=>new {id=p.IdSub,name=p.Subject.NameSub}).Distinct().ToListAsync(ct));
    }
    [HttpGet("tasks")]
    [Authorize(Roles="Professor,Student,Director,YearHead")]
    public async Task<IActionResult> GetTasks(CancellationToken ct){
        if(!Valid)return Forbid(); var query=Tasks;
        if(Is(Roles.Professor))query=query.Where(t=>t.Professor.UserId==UserId);
        if(Is(Roles.Student))query=query.Where(t=>t.Kind=="Assignment" && db.StudentSubjects.Any(s=>s.IdSub==t.SubjectId && s.Student.IdInstitution==Tenant && s.Student.UserId==UserId && s.Student.IsActive && !s.Student.IsDeleted));
        return Ok(await query.OrderBy(t=>t.DueDate).Select(t=>new{t.Id,t.Title,t.Description,t.Kind,t.DueDate,subject=t.Subject.NameSub,
          submitted=db.TaskSubmissions.Any(s=>s.TaskId==t.Id && s.IdInstitution==Tenant && s.Student.UserId==UserId && s.Student.IdInstitution==Tenant),
          feedback=db.TaskSubmissions.Where(s=>s.TaskId==t.Id && s.IdInstitution==Tenant && s.Student.UserId==UserId && s.Student.IdInstitution==Tenant).Select(s=>s.Feedback).FirstOrDefault()}).ToListAsync(ct));
    }
    public record TaskRequest(int SubjectId,[Required,StringLength(160)]string Title,[Required,StringLength(4000)]string Description,string Kind,DateTime DueDate);
    [HttpPost("tasks")]
    [Authorize(Roles="Professor")]
    public async Task<IActionResult> CreateTask(TaskRequest r,CancellationToken ct){
        if(!Valid)return Forbid(); if(r.Kind!="Assignment" && r.Kind!="Lesson")return BadRequest();
        var prof=await db.Professors.FirstOrDefaultAsync(p=>p.IdInstitution==Tenant && p.UserId==UserId && !p.IsDeleted,ct);
        if(prof is null || !await db.ProfessorSubjects.AnyAsync(p=>p.IdProf==prof.IdProf && p.IdSub==r.SubjectId && p.Subject.IdInstitution==Tenant && !p.Subject.IsDeleted,ct))return Forbid();
        if(r.DueDate==default || string.IsNullOrWhiteSpace(r.Title) || string.IsNullOrWhiteSpace(r.Description))return BadRequest();
        db.AcademicTasks.Add(new AcademicTask{IdInstitution=Tenant,ProfessorId=prof.IdProf,SubjectId=r.SubjectId,Title=r.Title.Trim(),Description=r.Description.Trim(),Kind=r.Kind,DueDate=r.DueDate});
        await db.SaveChangesAsync(ct);return Ok();
    }
    public record TaskEditRequest([Required,StringLength(160)]string Title,[Required,StringLength(4000)]string Description,DateTime DueDate);
    [HttpPut("tasks/{id:int}")]
    [Authorize(Roles="Professor")]
    public async Task<IActionResult> UpdateTask(int id,TaskEditRequest r,CancellationToken ct){
        if(!Valid)return Forbid();
        var task=await Tasks.FirstOrDefaultAsync(t=>t.Id==id && t.Professor.UserId==UserId,ct);
        if(task is null)return NotFound();
        if(r.DueDate==default || string.IsNullOrWhiteSpace(r.Title) || string.IsNullOrWhiteSpace(r.Description))return BadRequest();
        if(await db.TaskSubmissions.AnyAsync(s=>s.TaskId==id,ct))return Conflict(new{message="No puedes modificar una tarea con entregas."});
        task.Title=r.Title.Trim();task.Description=r.Description.Trim();task.DueDate=r.DueDate;
        await db.SaveChangesAsync(ct);return Ok();
    }
    [HttpDelete("tasks/{id:int}")]
    [Authorize(Roles="Professor")]
    public async Task<IActionResult> DeleteTask(int id,CancellationToken ct){
        if(!Valid)return Forbid();var task=await Tasks.FirstOrDefaultAsync(t=>t.Id==id && t.Professor.UserId==UserId,ct);
        if(task is null)return NotFound();if(await db.TaskSubmissions.AnyAsync(s=>s.TaskId==id,ct))return Conflict(new{message="No puedes eliminar una tarea con entregas."});
        db.AcademicTasks.Remove(task);await db.SaveChangesAsync(ct);return NoContent();
    }
    public record SubmissionRequest([Required,StringLength(8000)]string Content);
    [HttpPost("tasks/{id:int}/submit")]
    [Authorize(Roles="Student")]
    public async Task<IActionResult> Submit(int id,SubmissionRequest r,CancellationToken ct){
        if(!Valid)return Forbid();if(string.IsNullOrWhiteSpace(r.Content))return BadRequest();var task=await Tasks.FirstOrDefaultAsync(t=>t.Id==id&&t.Kind=="Assignment",ct);
        var student=await Students.FirstOrDefaultAsync(s=>s.UserId==UserId,ct);
        if(task is null || student is null || !await db.StudentSubjects.AnyAsync(s=>s.IdStud==student.IdStud && s.IdSub==task.SubjectId,ct))return NotFound();
        if(task.DueDate.Date<DateTime.UtcNow.Date)return Conflict(new{message="El plazo de entrega terminó."});
        if(await db.TaskSubmissions.AnyAsync(s=>s.TaskId==id && s.StudentId==student.IdStud,ct))return Conflict(new{message="Ya entregaste la tarea."});
        db.TaskSubmissions.Add(new TaskSubmission{IdInstitution=Tenant,TaskId=id,StudentId=student.IdStud,Content=r.Content.Trim()});
        await db.SaveChangesAsync(ct);return Ok();
    }
    [HttpGet("tasks/{id:int}/submissions")]
    [Authorize(Roles="Professor")]
    public async Task<IActionResult> Submissions(int id,CancellationToken ct){
        if(!Valid)return Forbid();if(!await Tasks.AnyAsync(t=>t.Id==id && t.Professor.UserId==UserId,ct))return NotFound();
        return Ok(await db.TaskSubmissions.Where(s=>s.IdInstitution==Tenant && s.TaskId==id && s.Student.IdInstitution==Tenant)
          .Select(s=>new{s.Id,student=s.Student.Name1+" "+s.Student.LastName1,s.Content,s.SubmittedAt,s.Feedback}).ToListAsync(ct));
    }
    public record FeedbackRequest([Required,StringLength(2000)]string Feedback);
    [HttpPut("submissions/{id:int}/feedback")]
    [Authorize(Roles="Professor")]
    public async Task<IActionResult> Feedback(int id,FeedbackRequest r,CancellationToken ct){
        if(!Valid)return Forbid();var item=await db.TaskSubmissions.FirstOrDefaultAsync(s=>s.Id==id && s.IdInstitution==Tenant && s.Task.IdInstitution==Tenant && s.Task.Professor.UserId==UserId,ct);
        if(item is null)return NotFound();if(string.IsNullOrWhiteSpace(r.Feedback))return BadRequest();item.Feedback=r.Feedback.Trim();await db.SaveChangesAsync(ct);return Ok();
    }
    [HttpGet("reports")]
    [Authorize(Roles="Director,Secretary,YearHead")]
    public async Task<IActionResult> Reports(CancellationToken ct){
        if(!Valid)return Forbid();
        var courses=await db.Courses.Where(c=>c.IdInstitution==Tenant&&!c.IsDeleted).Select(c=>new{c.IdC,c.CourseName}).ToListAsync(ct);
        var members=await Students.Select(s=>new{s.IdStud,s.IdC}).ToListAsync(ct);
        var grades=await db.ProfessorStudentSubjects.Where(g=>g.Professor.IdInstitution==Tenant && g.StudentSubject.Student.IdInstitution==Tenant && g.StudentSubject.Subject.IdInstitution==Tenant && g.StudentSubject.Student.IsActive && !g.StudentSubject.Student.IsDeleted)
            .Select(g=>new{g.StudentSubject.Student.IdC,g.StudentGrades}).ToListAsync(ct);
        var att=await db.Attendances.Where(a=>a.Student.IdInstitution==Tenant&&a.Subject.IdInstitution==Tenant&&a.Student.IsActive&&!a.Student.IsDeleted).Select(a=>new{a.Student.IdC,a.Status}).ToListAsync(ct);
        return Ok(courses.Select(c=>{var g=grades.Where(x=>x.IdC==c.IdC).ToList();var a=att.Where(x=>x.IdC==c.IdC).ToList();return new{course=c.CourseName,students=members.Count(s=>s.IdC==c.IdC),gradeCount=g.Count,average=g.Count>0?(double?)Math.Round(g.Average(x=>x.StudentGrades),2):null,attendanceCount=a.Count,attendance=a.Count>0?(double?)Math.Round(100.0*a.Count(x=>x.Status==AttendanceStatus.Present)/a.Count,2):null};}));
    }
    [HttpGet("billing")]
    [Authorize(Roles="Director,Secretary")]
    public async Task<IActionResult> Billing(CancellationToken ct){
        if(!Valid)return Forbid();var config=await db.BillingSettings.FindAsync([Tenant],ct);
        var invoices=config?.Enabled==true?await db.SchoolInvoices.Where(i=>i.IdInstitution==Tenant&&i.Student.IdInstitution==Tenant)
          .OrderByDescending(i=>i.CreatedAt).Select(i=>new{i.Id,student=i.Student.Name1+" "+i.Student.LastName1,i.Concept,i.Amount,i.Paid,i.Currency,i.DueDate}).ToListAsync(ct):null;
        return Ok(new{enabled=config?.Enabled??false,currency=config?.Currency??"CUP",invoices});
    }
    public record BillingRequest(bool Enabled,[Required,StringLength(3,MinimumLength=3)]string Currency);
    [HttpPut("billing/settings")]
    [Authorize(Roles="Director")]
    public async Task<IActionResult> BillingConfig(BillingRequest r,CancellationToken ct){
        if(!Valid)return Forbid();if(!r.Currency.All(char.IsAsciiLetter))return BadRequest();
        var config=await db.BillingSettings.FindAsync([Tenant],ct);
        if(config is null){config=new BillingSettings{IdInstitution=Tenant};db.BillingSettings.Add(config);}
        config.Enabled=r.Enabled;config.Currency=r.Currency.ToUpperInvariant();await db.SaveChangesAsync(ct);return Ok();
    }
    public record InvoiceRequest(int StudentId,[Required,StringLength(200)]string Concept,[Range(typeof(decimal),"0.01","99999999")]decimal Amount,DateTime DueDate);
    [HttpPost("billing/invoices")]
    [Authorize(Roles="Director,Secretary")]
    public async Task<IActionResult> AddInvoice(InvoiceRequest r,CancellationToken ct){
        if(!Valid)return Forbid();var config=await db.BillingSettings.FindAsync([Tenant],ct);
        if(config?.Enabled!=true)return Conflict(new{message="Facturación desactivada."});
        if(!await Students.AnyAsync(s=>s.IdStud==r.StudentId,ct))return NotFound();
        if(r.DueDate==default || string.IsNullOrWhiteSpace(r.Concept) || decimal.Round(r.Amount,2)!=r.Amount)return BadRequest();
        db.SchoolInvoices.Add(new SchoolInvoice{IdInstitution=Tenant,StudentId=r.StudentId,Concept=r.Concept.Trim(),Amount=r.Amount,Currency=config.Currency,DueDate=r.DueDate});await db.SaveChangesAsync(ct);return Ok();
    }
    public record InvoiceEditRequest([Required,StringLength(200)]string Concept,[Range(typeof(decimal),"0.01","99999999")]decimal Amount,DateTime DueDate);
    [HttpPut("billing/invoices/{id:int}")]
    [Authorize(Roles="Director,Secretary")]
    public async Task<IActionResult> UpdateInvoice(int id,InvoiceEditRequest r,CancellationToken ct){
        if(!Valid)return Forbid();
        if((await db.BillingSettings.FindAsync([Tenant],ct))?.Enabled!=true)return Conflict();
        var i=await db.SchoolInvoices.FirstOrDefaultAsync(x=>x.Id==id&&x.IdInstitution==Tenant&&x.Student.IdInstitution==Tenant,ct);
        if(i is null)return NotFound();if(i.Paid!=0)return Conflict(new{message="El cargo tiene pagos registrados."});
        if(r.DueDate==default || string.IsNullOrWhiteSpace(r.Concept) || decimal.Round(r.Amount,2)!=r.Amount)return BadRequest();
        i.Concept=r.Concept.Trim();i.Amount=r.Amount;i.DueDate=r.DueDate;
        try{await db.SaveChangesAsync(ct);}catch(DbUpdateConcurrencyException){return Conflict(new{message="El cargo cambió. Actualiza e intenta de nuevo."});}
        return Ok();
    }
    [HttpDelete("billing/invoices/{id:int}")]
    [Authorize(Roles="Director,Secretary")]
    public async Task<IActionResult> DeleteInvoice(int id,CancellationToken ct){
        if(!Valid)return Forbid();
        if((await db.BillingSettings.FindAsync([Tenant],ct))?.Enabled!=true)return Conflict();
        var i=await db.SchoolInvoices.FirstOrDefaultAsync(x=>x.Id==id&&x.IdInstitution==Tenant&&x.Student.IdInstitution==Tenant,ct);
        if(i is null)return NotFound();if(i.Paid!=0 || await db.SchoolPayments.AnyAsync(p=>p.InvoiceId==id,ct))return Conflict(new{message="No puedes eliminar un cargo con pagos."});
        db.SchoolInvoices.Remove(i);
        try{await db.SaveChangesAsync(ct);}catch(DbUpdateConcurrencyException){return Conflict(new{message="El cargo cambió. Actualiza e intenta de nuevo."});}
        return NoContent();
    }
    public record PaymentRequest([Range(typeof(decimal),"0.01","99999999")]decimal Amount);
    [HttpPost("billing/invoices/{id:int}/payment")]
    [Authorize(Roles="Director,Secretary")]
    public async Task<IActionResult> Pay(int id,PaymentRequest r,CancellationToken ct){
        if(!Valid)return Forbid();if((await db.BillingSettings.FindAsync([Tenant],ct))?.Enabled!=true)return Conflict();
        var i=await db.SchoolInvoices.FirstOrDefaultAsync(x=>x.Id==id&&x.IdInstitution==Tenant&&x.Student.IdInstitution==Tenant,ct);
        if(i is null)return NotFound();if(r.Amount>i.Amount-i.Paid||decimal.Round(r.Amount,2)!=r.Amount)return BadRequest(new{message="Importe superior al saldo o inválido."});
        i.Paid+=r.Amount;db.SchoolPayments.Add(new SchoolPayment{IdInstitution=Tenant,InvoiceId=id,Amount=r.Amount,RecordedBy=UserId});
        try{await db.SaveChangesAsync(ct);}catch(DbUpdateConcurrencyException){return Conflict(new{message="El saldo cambió. Actualiza e intenta de nuevo."});}
        return Ok();
    }
}
