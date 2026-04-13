using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LegacyReportApp.ViewModels
{
    public class InvoiceViewModel
    {
        public int Id { get; set; }

        [Display(Name = "請求番号")]
        public string InvoiceNumber { get; set; }

        [Display(Name = "元見積ID")]
        public int? EstimateId { get; set; }

        [Required(ErrorMessage = "顧客を選択してください。")]
        [Display(Name = "顧客")]
        public int CustomerId { get; set; }

        [Display(Name = "顧客名")]
        public string CustomerName { get; set; }

        [Required(ErrorMessage = "発行日は必須です。")]
        [Display(Name = "発行日")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime IssueDate { get; set; }

        [Required(ErrorMessage = "支払期限は必須です。")]
        [Display(Name = "支払期限")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime DueDate { get; set; }

        [Required(ErrorMessage = "件名は必須です。")]
        [StringLength(200)]
        [Display(Name = "件名")]
        public string Subject { get; set; }

        [Display(Name = "備考")]
        [StringLength(1000)]
        public string Notes { get; set; }

        [Display(Name = "小計")]
        public decimal SubTotal { get; set; }

        [Display(Name = "消費税額")]
        public decimal TaxAmount { get; set; }

        [Display(Name = "合計金額")]
        public decimal TotalAmount { get; set; }

        [Display(Name = "ステータス")]
        public string Status { get; set; }

        public List<InvoiceDetailViewModel> Details { get; set; }

        public InvoiceViewModel()
        {
            IssueDate = DateTime.Today;
            DueDate = DateTime.Today.AddDays(30);
            Details = new List<InvoiceDetailViewModel>();
        }
    }

    public class InvoiceDetailViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "商品を選択してください。")]
        [Display(Name = "商品")]
        public int ProductId { get; set; }

        [Display(Name = "商品名")]
        public string ProductName { get; set; }

        [Required(ErrorMessage = "数量は必須です。")]
        [Range(1, 99999)]
        [Display(Name = "数量")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "単価は必須です。")]
        [Display(Name = "単価")]
        public decimal UnitPrice { get; set; }

        [Display(Name = "税率")]
        public decimal TaxRate { get; set; }

        [Display(Name = "金額")]
        public decimal Amount { get; set; }
    }
}
