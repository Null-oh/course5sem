using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CallService.Models;

[Table("calls")]
public class Call
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public long Id { get; set; }

    [Required]
    [Column("uid")]
    public string Uid { get; set; } = string.Empty;

    [Required]
    [Column("caller")]
    [MaxLength(50)]
    public string Caller { get; set; } = string.Empty;

    [Required]
    [Column("reciever")]
    [MaxLength(50)]
    public string Reciever { get; set; } = string.Empty;

    [Required]
    [Column("duration")]
    public int Duration { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}