using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LegacyReportApp.Models
{
    [Table("Products")]
    public class Product
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required(ErrorMessage = "商品コードは必須です。")]
        [StringLength(20, ErrorMessage = "商品コードは20文字以内で入力してください。")]
        [Index("IX_ProductCode", IsUnique = true)]
        [Display(Name = "商品コード")]
        public string ProductCode { get; set; }

        [Required(ErrorMessage = "商品名は必須です。")]
        [StringLength(100, ErrorMessage = "商品名は100文字以内で入力してください。")]
        [Display(Name = "商品名")]
        public string ProductName { get; set; }

        [StringLength(500, ErrorMessage = "商品説明は500文字以内で入力してください。")]
        [Display(Name = "商品説明")]
        [DataType(DataType.MultilineText)]
        public string Description { get; set; }

        [Required(ErrorMessage = "単価は必須です。")]
        [Range(0, 99999999, ErrorMessage = "単価は0～99,999,999の範囲で入力してください。")]
        [Display(Name = "単価")]
        [DisplayFormat(DataFormatString = "{0:N0}")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        [Required(ErrorMessage = "税率は必須です。")]
        [Range(0, 1, ErrorMessage = "税率は0～1の範囲で入力してください。")]
        [Display(Name = "税率")]
        [DisplayFormat(DataFormatString = "{0:P0}")]
        [Column(TypeName = "decimal(5,2)")]
        public decimal TaxRate { get; set; }

        [StringLength(50, ErrorMessage = "カテゴリは50文字以内で入力してください。")]
        [Display(Name = "カテゴリ")]
        public string Category { get; set; }

        [Display(Name = "有効")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "作成日時")]
        [DisplayFormat(DataFormatString = "{0:yyyy/MM/dd HH:mm}")]
        public DateTime CreatedAt { get; set; }

        [Display(Name = "更新日時")]
        [DisplayFormat(DataFormatString = "{0:yyyy/MM/dd HH:mm}")]
        public DateTime UpdatedAt { get; set; }

        public Product()
        {
            CreatedAt = DateTime.Now;
            UpdatedAt = DateTime.Now;
            TaxRate = 0.10m;
        }
    }
}
