using System.ComponentModel.DataAnnotations;

namespace LegacyReportApp.ViewModels
{
    public class ProductViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "商品コードは必須です。")]
        [StringLength(20)]
        [Display(Name = "商品コード")]
        public string ProductCode { get; set; }

        [Required(ErrorMessage = "商品名は必須です。")]
        [StringLength(100)]
        [Display(Name = "商品名")]
        public string ProductName { get; set; }

        [StringLength(500)]
        [Display(Name = "商品説明")]
        public string Description { get; set; }

        [Required(ErrorMessage = "単価は必須です。")]
        [Range(0, 99999999)]
        [Display(Name = "単価")]
        public decimal UnitPrice { get; set; }

        [Required(ErrorMessage = "税率は必須です。")]
        [Display(Name = "税率")]
        public decimal TaxRate { get; set; }

        [Display(Name = "カテゴリ")]
        public string Category { get; set; }

        [Display(Name = "有効")]
        public bool IsActive { get; set; } = true;
    }
}
