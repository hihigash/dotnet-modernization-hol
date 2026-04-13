using System;
using System.ComponentModel.DataAnnotations;

namespace LegacyReportApp.ViewModels
{
    public class SearchViewModel
    {
        [Display(Name = "キーワード")]
        public string Keyword { get; set; }

        [Display(Name = "ステータス")]
        public string Status { get; set; }

        [Display(Name = "開始日")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? DateFrom { get; set; }

        [Display(Name = "終了日")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? DateTo { get; set; }

        [Display(Name = "顧客")]
        public int? CustomerId { get; set; }

        [Display(Name = "カテゴリ")]
        public string Category { get; set; }

        public int Page { get; set; } = 1;
    }

    public class LoginViewModel
    {
        [Required(ErrorMessage = "メールアドレスは必須です。")]
        [EmailAddress]
        [Display(Name = "メールアドレス")]
        public string Email { get; set; }

        [Required(ErrorMessage = "パスワードは必須です。")]
        [DataType(DataType.Password)]
        [Display(Name = "パスワード")]
        public string Password { get; set; }

        [Display(Name = "ログイン状態を保持")]
        public bool RememberMe { get; set; }
    }

    public class RegisterViewModel
    {
        [Required(ErrorMessage = "メールアドレスは必須です。")]
        [EmailAddress]
        [Display(Name = "メールアドレス")]
        public string Email { get; set; }

        [Required(ErrorMessage = "パスワードは必須です。")]
        [StringLength(100, ErrorMessage = "{0} は {2} 文字以上で入力してください。", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "パスワード")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "パスワード（確認）")]
        [Compare("Password", ErrorMessage = "パスワードが一致しません。")]
        public string ConfirmPassword { get; set; }

        [Required(ErrorMessage = "表示名は必須です。")]
        [StringLength(50)]
        [Display(Name = "表示名")]
        public string DisplayName { get; set; }

        [StringLength(50)]
        [Display(Name = "部署")]
        public string Department { get; set; }
    }
}
