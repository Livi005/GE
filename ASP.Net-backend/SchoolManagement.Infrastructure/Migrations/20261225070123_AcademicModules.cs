using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace SchoolManagement.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AcademicModules : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AcademicTasks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    IdInstitution = table.Column<int>(type: "int", nullable: false),
                    ProfessorId = table.Column<int>(type: "int", nullable: false),
                    SubjectId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "varchar(160)", maxLength: 160, nullable: false),
                    Description = table.Column<string>(type: "varchar(4000)", maxLength: 4000, nullable: false),
                    Kind = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    DueDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AcademicTasks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AcademicTasks_Institutions_IdInstitution",
                        column: x => x.IdInstitution,
                        principalTable: "Institutions",
                        principalColumn: "IdInstitution",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AcademicTasks_Professors_ProfessorId",
                        column: x => x.ProfessorId,
                        principalTable: "Professors",
                        principalColumn: "IdProf",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AcademicTasks_Subjects_SubjectId",
                        column: x => x.SubjectId,
                        principalTable: "Subjects",
                        principalColumn: "IdSub",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "BillingSettings",
                columns: table => new
                {
                    IdInstitution = table.Column<int>(type: "int", nullable: false),
                    Enabled = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    Currency = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BillingSettings", x => x.IdInstitution);
                    table.ForeignKey(
                        name: "FK_BillingSettings_Institutions_IdInstitution",
                        column: x => x.IdInstitution,
                        principalTable: "Institutions",
                        principalColumn: "IdInstitution",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "FamilyLinks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    IdInstitution = table.Column<int>(type: "int", nullable: false),
                    FamilyUserId = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false),
                    StudentId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FamilyLinks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FamilyLinks_AspNetUsers_FamilyUserId",
                        column: x => x.FamilyUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FamilyLinks_Institutions_IdInstitution",
                        column: x => x.IdInstitution,
                        principalTable: "Institutions",
                        principalColumn: "IdInstitution",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FamilyLinks_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "IdStud",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "SchoolInvoices",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    IdInstitution = table.Column<int>(type: "int", nullable: false),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    Concept = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    Currency = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: false),
                    Paid = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: false),
                    DueDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SchoolInvoices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SchoolInvoices_Institutions_IdInstitution",
                        column: x => x.IdInstitution,
                        principalTable: "Institutions",
                        principalColumn: "IdInstitution",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SchoolInvoices_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "IdStud",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "TaskSubmissions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    IdInstitution = table.Column<int>(type: "int", nullable: false),
                    TaskId = table.Column<int>(type: "int", nullable: false),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    Content = table.Column<string>(type: "varchar(8000)", maxLength: 8000, nullable: false),
                    SubmittedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Feedback = table.Column<string>(type: "varchar(2000)", maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskSubmissions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TaskSubmissions_AcademicTasks_TaskId",
                        column: x => x.TaskId,
                        principalTable: "AcademicTasks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TaskSubmissions_Institutions_IdInstitution",
                        column: x => x.IdInstitution,
                        principalTable: "Institutions",
                        principalColumn: "IdInstitution",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TaskSubmissions_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "IdStud",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "SchoolPayments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    IdInstitution = table.Column<int>(type: "int", nullable: false),
                    InvoiceId = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    RecordedBy = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SchoolPayments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SchoolPayments_Institutions_IdInstitution",
                        column: x => x.IdInstitution,
                        principalTable: "Institutions",
                        principalColumn: "IdInstitution",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SchoolPayments_SchoolInvoices_InvoiceId",
                        column: x => x.InvoiceId,
                        principalTable: "SchoolInvoices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_AcademicTasks_IdInstitution_SubjectId_DueDate",
                table: "AcademicTasks",
                columns: new[] { "IdInstitution", "SubjectId", "DueDate" });

            migrationBuilder.CreateIndex(
                name: "IX_AcademicTasks_ProfessorId",
                table: "AcademicTasks",
                column: "ProfessorId");

            migrationBuilder.CreateIndex(
                name: "IX_AcademicTasks_SubjectId",
                table: "AcademicTasks",
                column: "SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_FamilyLinks_FamilyUserId_StudentId",
                table: "FamilyLinks",
                columns: new[] { "FamilyUserId", "StudentId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FamilyLinks_IdInstitution",
                table: "FamilyLinks",
                column: "IdInstitution");

            migrationBuilder.CreateIndex(
                name: "IX_FamilyLinks_StudentId",
                table: "FamilyLinks",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_SchoolInvoices_IdInstitution_StudentId_DueDate",
                table: "SchoolInvoices",
                columns: new[] { "IdInstitution", "StudentId", "DueDate" });

            migrationBuilder.CreateIndex(
                name: "IX_SchoolInvoices_StudentId",
                table: "SchoolInvoices",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_SchoolPayments_IdInstitution",
                table: "SchoolPayments",
                column: "IdInstitution");

            migrationBuilder.CreateIndex(
                name: "IX_SchoolPayments_InvoiceId",
                table: "SchoolPayments",
                column: "InvoiceId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskSubmissions_IdInstitution",
                table: "TaskSubmissions",
                column: "IdInstitution");

            migrationBuilder.CreateIndex(
                name: "IX_TaskSubmissions_StudentId",
                table: "TaskSubmissions",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskSubmissions_TaskId_StudentId",
                table: "TaskSubmissions",
                columns: new[] { "TaskId", "StudentId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BillingSettings");

            migrationBuilder.DropTable(
                name: "FamilyLinks");

            migrationBuilder.DropTable(
                name: "SchoolPayments");

            migrationBuilder.DropTable(
                name: "TaskSubmissions");

            migrationBuilder.DropTable(
                name: "SchoolInvoices");

            migrationBuilder.DropTable(
                name: "AcademicTasks");

        }
    }
}
