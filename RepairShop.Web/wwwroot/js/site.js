// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
// ═══════════════════════════════════════════
//  نرمال‌سازی اعداد قبل از submit
// ═══════════════════════════════════════════
document.addEventListener('DOMContentLoaded', function () {
    document.querySelectorAll('form').forEach(function (form) {
        form.addEventListener('submit', function () {
            // همه inputهای عددی رو به عدد صحیح گرد کن
            form.querySelectorAll('input[type="number"]').forEach(function (input) {
                if (input.value && !isNaN(parseFloat(input.value))) {
                    input.value = Math.round(parseFloat(input.value));
                }
            });
        });
    });
});