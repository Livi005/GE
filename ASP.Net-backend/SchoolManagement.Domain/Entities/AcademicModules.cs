namespace SchoolManagement.Domain.Entities;

public class FamilyLink {
    public int Id { get; set; }
    public int IdInstitution { get; set; }
    public string FamilyUserId { get; set; } = "";
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
}
public class AcademicTask {
    public int Id { get; set; }
    public int IdInstitution { get; set; }
    public int ProfessorId { get; set; }
    public int SubjectId { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string Kind { get; set; } = "Assignment";
    public DateTime DueDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Professor Professor { get; set; } = null!;
    public Subject Subject { get; set; } = null!;
}
public class TaskSubmission {
    public int Id { get; set; }
    public int IdInstitution { get; set; }
    public int TaskId { get; set; }
    public int StudentId { get; set; }
    public string Content { get; set; } = "";
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    public string? Feedback { get; set; }
    public AcademicTask Task { get; set; } = null!;
    public Student Student { get; set; } = null!;
}
public class BillingSettings {
    public int IdInstitution { get; set; }
    public bool Enabled { get; set; }
    public string Currency { get; set; } = "CUP";
}
public class SchoolInvoice {
    public int Id { get; set; }
    public int IdInstitution { get; set; }
    public int StudentId { get; set; }
    public string Concept { get; set; } = "";
    public string Currency { get; set; } = "";
    public decimal Amount { get; set; }
    public decimal Paid { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Student Student { get; set; } = null!;
}
public class SchoolPayment {
    public int Id { get; set; }
    public int IdInstitution { get; set; }
    public int InvoiceId { get; set; }
    public decimal Amount { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string RecordedBy { get; set; } = "";
    public SchoolInvoice Invoice { get; set; } = null!;
}
