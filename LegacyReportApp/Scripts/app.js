// 帳票管理システム - アプリケーション JavaScript

$(document).ready(function () {
    // 自動的にアラートを閉じる
    window.setTimeout(function () {
        $(".alert-dismissible").fadeTo(500, 0).slideUp(500, function () {
            $(this).remove();
        });
    }, 5000);

    // 確認ダイアログ
    $('[data-confirm]').on('click', function (e) {
        if (!confirm($(this).data('confirm'))) {
            e.preventDefault();
        }
    });

    // 数値入力フォーマット
    $('.currency-input').on('blur', function () {
        var value = parseFloat($(this).val());
        if (!isNaN(value)) {
            $(this).val(value.toFixed(0));
        }
    });

    // テーブル行のハイライト
    $('table.table-hover tbody tr').on('click', function () {
        var link = $(this).find('a').first();
        if (link.length && !$(event.target).is('a, button, input')) {
            window.location = link.attr('href');
        }
    });

    // 日付入力のデフォルト値
    $('input[type="date"]').each(function () {
        if (!$(this).val() && $(this).data('default') === 'today') {
            var today = new Date().toISOString().split('T')[0];
            $(this).val(today);
        }
    });
});
