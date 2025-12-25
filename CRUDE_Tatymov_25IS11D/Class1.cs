using System;
using System.ComponentModel.DataAnnotations;

namespace StudyMaterialsExchange
{
    public class StudyMaterial
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; }

        [Required]
        [MaxLength(50)]
        public string Subject { get; set; }

        [Required]
        [MaxLength(1000)]
        public string Content { get; set; }

        [Required]
        [MaxLength(100)]
        public string Author { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        public DateTime? UpdatedDate { get; set; }

        [MaxLength(50)]
        public string FileType { get; set; } // PDF, DOCX, TXT и т.д.

        public int DownloadsCount { get; set; }
    }
}