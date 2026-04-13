using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LegacyReportApp.ViewModels
{
    public class CustomerViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "顧客コードは必須です。")]
        [StringLength(20)]
        [Display(Name = "顧客コード")]
        public string CustomerCode { get; set; }

        [Required(ErrorMessage = "会社名は必須です。")]
        [StringLength(100)]
        [Display(Name = "会社名")]
        public string CompanyName { get; set; }

        [StringLength(50)]
        [Display(Name = "部署名")]
        public string Department { get; set; }

        [Required(ErrorMessage = "担当者名は必須です。")]
        [StringLength(50)]
        [Display(Name = "担当者名")]
        public string ContactName { get; set; }

        [EmailAddress(ErrorMessage = "有効なメールアドレスを入力してください。")]
        [Display(Name = "メールアドレス")]
        public string Email { get; set; }

        [Display(Name = "電話番号")]
        public string Phone { get; set; }

        [Display(Name = "郵便番号")]
        public string PostalCode { get; set; }

        [Display(Name = "住所")]
        public string Address { get; set; }

        [Display(Name = "有効")]
        public bool IsActive { get; set; } = true;
    }
}
