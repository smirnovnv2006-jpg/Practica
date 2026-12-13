using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DbCrud;

// Этот класс — "отражение" таблицы students в базе.
// EF сам поймёт, что свойство Email ↔ колонка email.
[Table("students")]
public sealed class Student
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    [Column("full_name")]
    public string FullName { get; set; } = string.Empty;

    [Column("email")]
    public string Email { get; set; } = string.Empty;

    [Column("group_id")]
    public int? GroupId { get; set; }

    [Column("enrollment_year")]
    public int EnrollmentYear { get; set; }

    [Column("is_active")]
    public bool IsActive { get; set; }
}
