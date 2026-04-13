using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;

namespace LegacyReportApp.Models
{
    [Table("Customers")]
    public class Customer
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required(ErrorMessage = "顧客コードは必須です。")]
        [StringLength(20, ErrorMessage = "顧客コードは20文字以内で入力してください。")]
        [Index("IX_CustomerCode", IsUnique = true)]
        [Display(Name = "顧客コード")]
        public string CustomerCode { get; set; }

        [Required(ErrorMessage = "会社名は必須です。")]
        [StringLength(100, ErrorMessage = "会社名は100文字以内で入力してください。")]
        [Display(Name = "会社名")]
        public string CompanyName { get; set; }

        [StringLength(50, ErrorMessage = "部署名は50文字以内で入力してください。")]
        [Display(Name = "部署名")]
        public string Department { get; set; }

        [Required(ErrorMessage = "担当者名は必須です。")]
        [StringLength(50, ErrorMessage = "担当者名は50文字以内で入力してください。")]
        [Display(Name = "担当者名")]
        public string ContactName { get; set; }

        [EmailAddress(ErrorMessage = "有効なメールアドレスを入力してください。")]
        [StringLength(100, ErrorMessage = "メールアドレスは100文字以内で入力してください。")]
        [Display(Name = "メールアドレス")]
        public string Email { get; set; }

        [StringLength(20, ErrorMessage = "電話番号は20文字以内で入力してください。")]
        [Display(Name = "電話番号")]
        public string Phone { get; set; }

        [StringLength(10, ErrorMessage = "郵便番号は10文字以内で入力してください。")]
        [Display(Name = "郵便番号")]
        [RegularExpression(@"^\d{3}-?\d{4}$", ErrorMessage = "郵便番号の形式が正しくありません。")]
        public string PostalCode { get; set; }

        [StringLength(200, ErrorMessage = "住所は200文字以内で入力してください。")]
        [Display(Name = "住所")]
        public string Address { get; set; }

        [Display(Name = "有効")]
        public bool IsActive { get; set; } = true;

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
        public virtual ICollection<Estimate> Estimates { get; set; }
        public virtual ICollection<Invoice> Invoices { get; set; }

        public Customer()
        {
            Estimates = new HashSet<Estimate>();
            Invoices = new HashSet<Invoice>();
            CreatedAt = DateTime.Now;
            UpdatedAt = DateTime.Now;
        }
    }
}
