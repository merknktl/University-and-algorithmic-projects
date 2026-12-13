using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OgrenciOdevSistemi.Models
{
    public class Assignment
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Student")]
        public int StudentId { get; set; }
        public virtual Student Student { get; set; }

        [Required]
        [Display(Name = "Başlık")]
        public string Title { get; set; }

        [Required]
        [System.Web.Mvc.AllowHtml]
        [Display(Name = "İçerik")]
        public string Content { get; set; }

        [Required]
        [Display(Name = "Son Teslim Tarihi")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime Deadline { get; set; }

        [Required]
        [Display(Name = "Tür")]
        public string Type { get; set; } // "Odev", "Proje", "Sinav"

        [Display(Name = "Dosya Yolu")]
        public string SubmissionPath { get; set; } // Öğrencinin yüklediği dosya
        
        public bool IsCompleted { get; set; }
    }
}
