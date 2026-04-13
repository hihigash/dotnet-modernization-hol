using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LegacyReportApp.Models
{
    [Table("Estimates")]
    public class Estimate
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(20)]
        [Index("IX_EstimateNumber", IsUnique = true)]
        [Display(Name = "見積番号")]
        public string EstimateNumber { get; set; }

        [Required(ErrorMessage = "顧客を選択してください。")]
        [Display(Name = "顧客")]
        public int CustomerId { get; set; }

        [Required(ErrorMessage = "発行日は必須です。")]
        [Display(Name = "発行日")]
        [DisplayFormat(DataFormatString = "{0:yyyy/MM/dd}", ApplyFormatInEditMode = true)]
        [DataType(DataType.Date)]
        public DateTime IssueDate { get; set; }

        [Required(ErrorMessage = "有効期限は必須です。")]
        [Display(Name = "有効期限")]
        [DisplayFormat(DataFormatString = "{0:yyyy/MM/dd}", ApplyFormatInEditMode = true)]
        [DataType(DataType.Date)]
        public DateTime ExpiryDate { get; set; }

        [Required(ErrorMessage = "件名は必須です。")]
        [StringLength(200, ErrorMessage = "件名は200文字以内で入力してください。")]
        [Display(Name = "件名")]
        public string Subject { get; set; }

        [Display(Name = "小計")]
        [DisplayFormat(DataFormatString = "{0:N0}")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal SubTotal { get; set; }

        [Display(Name = "消費税額")]
        [DisplayFormat(DataFormatString = "{0:N0}")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TaxAmount { get; set; }

        [Display(Name = "合計金額")]
        [DisplayFormat(DataFormatString = "{0:N0}")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [StringLength(1000, ErrorMessage = "備考は1000文字以内で入力してください。")]
        [Display(Name = "備考")]
        [DataType(DataType.MultilineText)]
        public string Notes { get; set; }

        [Required]
        [StringLength(20)]
        [Display(Name = "ステータス")]
        public string Status { get; set; }

        [Display(Name = "作成日時")]
        [DisplayFormat(DataFormatString = "{0:yyyy/MM/dd HH:mm}")]
        public DateTime CreatedAt { get; set; }

        [Display(Name = "更新日時")]
        [DisplayFormat(DataFormatString = "{0:yyyy/MM/dd HH:mm}")]
        public DateTime UpdatedAt { get; set; }

        [StringLength(50)]
        [Display(Name = "作成者")]
        public string CreatedBy { get; set; }

        // Navigation properties
        [ForeignKey("CustomerId")]
        public virtual Customer Customer { get; set; }

        public virtual ICollection<EstimateDetail> Details { get; set; }
        public virtual ICollection<Invoice> Invoices { get; set; }

        public Estimate()
        {
            Details = new HashSet<EstimateDetail>();
            Invoices = new HashSet<Invoice>();
            Status = "Draft";
            IssueDate = DateTime.Today;
            ExpiryDate = DateTime.Today.AddDays(30);
            CreatedAt = DateTime.Now;
            UpdatedAt = DateTime.Now;
        }
    }

    public static class EstimateStatus
    {
        public const string Draft = "Draft";
        public const string Issued = "Issued";
        public const string Accepted = "Accepted";
        public const string Rejected = "Rejected";
        public const string Invoiced = "Invoiced";

        public static string ToJapanese(string status)
        {
            switch (status)
            {
                case Draft: return "下書き";
                case Issued: return "発行済";
                case Accepted: return "承認済";
                case Rejected: return "却下";
                case Invoiced: return "請求済";
                default: return status;
            }
        }

        public static string[] All = { Draft, Issued, Accepted, Rejected, Invoiced };
    }
}
