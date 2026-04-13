using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LegacyReportApp.Models
{
    [Table("Invoices")]
    public class Invoice
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(20)]
        [Index("IX_InvoiceNumber", IsUnique = true)]
        [Display(Name = "請求番号")]
        public string InvoiceNumber { get; set; }

        [Display(Name = "元見積ID")]
        public int? EstimateId { get; set; }

        [Required(ErrorMessage = "顧客を選択してください。")]
        [Display(Name = "顧客")]
        public int CustomerId { get; set; }

        [Required(ErrorMessage = "発行日は必須です。")]
        [Display(Name = "発行日")]
        [DisplayFormat(DataFormatString = "{0:yyyy/MM/dd}", ApplyFormatInEditMode = true)]
        [DataType(DataType.Date)]
        public DateTime IssueDate { get; set; }

        [Required(ErrorMessage = "支払期限は必須です。")]
        [Display(Name = "支払期限")]
        [DisplayFormat(DataFormatString = "{0:yyyy/MM/dd}", ApplyFormatInEditMode = true)]
        [DataType(DataType.Date)]
        public DateTime DueDate { get; set; }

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
        [ForeignKey("EstimateId")]
        public virtual Estimate Estimate { get; set; }

        [ForeignKey("CustomerId")]
        public virtual Customer Customer { get; set; }

        public virtual ICollection<InvoiceDetail> Details { get; set; }

        public Invoice()
        {
            Details = new HashSet<InvoiceDetail>();
            Status = "Draft";
            IssueDate = DateTime.Today;
            DueDate = DateTime.Today.AddDays(30);
            CreatedAt = DateTime.Now;
            UpdatedAt = DateTime.Now;
        }
    }

    public static class InvoiceStatus
    {
        public const string Draft = "Draft";
        public const string Issued = "Issued";
        public const string Paid = "Paid";
        public const string Overdue = "Overdue";
        public const string Cancelled = "Cancelled";

        public static string ToJapanese(string status)
        {
            switch (status)
            {
                case Draft: return "下書き";
                case Issued: return "発行済";
                case Paid: return "入金済";
                case Overdue: return "期限超過";
                case Cancelled: return "取消";
                default: return status;
            }
        }

        public static string[] All = { Draft, Issued, Paid, Overdue, Cancelled };
    }
}
