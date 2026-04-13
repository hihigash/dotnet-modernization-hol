using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LegacyReportApp.Models
{
    [Table("EstimateDetails")]
    public class EstimateDetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [Display(Name = "見積ID")]
        public int EstimateId { get; set; }

        [Required(ErrorMessage = "商品を選択してください。")]
        [Display(Name = "商品")]
        public int ProductId { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "商品名")]
        public string ProductName { get; set; }

        [Required(ErrorMessage = "数量は必須です。")]
        [Range(1, 99999, ErrorMessage = "数量は1～99,999の範囲で入力してください。")]
        [Display(Name = "数量")]
        public int Quantity { get; set; }

        [Required]
        [Display(Name = "単価")]
        [DisplayFormat(DataFormatString = "{0:N0}")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        [Required]
        [Display(Name = "税率")]
        [Column(TypeName = "decimal(5,2)")]
        public decimal TaxRate { get; set; }

        [Display(Name = "金額")]
        [DisplayFormat(DataFormatString = "{0:N0}")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Display(Name = "表示順")]
        public int SortOrder { get; set; }

        // Navigation properties
        [ForeignKey("EstimateId")]
        public virtual Estimate Estimate { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }
    }
}
