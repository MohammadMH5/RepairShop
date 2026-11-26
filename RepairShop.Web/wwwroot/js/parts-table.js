// ═══════════════════════════════════════════
//  جدول داینامیک قطعات
// ═══════════════════════════════════════════

let partIndex = 0;

function addPartRow(partData = null) {
    const tbody = document.getElementById('partsTableBody');
    if (!tbody) return;

    const index = partIndex++;
    const partName = partData?.partName ?? '';
    const quantity = partData?.quantity ?? 1;
    const unitPrice = partData?.unitPrice ?? 0;

    const row = document.createElement('tr');
    row.innerHTML = `
        <td>
            <input type="text" 
                   name="Input.Parts[${index}].PartName" 
                   class="form-control form-control-sm" 
                   placeholder="نام قطعه" 
                   value="${escapeHtml(partName)}"
                   oninput="updateTotals()" />
        </td>
        <td>
            <input type="number" 
                   name="Input.Parts[${index}].Quantity" 
                   class="form-control form-control-sm quantity-input" 
                   value="${quantity}" 
                   min="1" 
                   oninput="updateTotals()" />
        </td>
        <td>
            <input type="number"
                   name="Input.Parts[${index}].UnitPrice" 
                   class="form-control form-control-sm price-input" 
                   value="${unitPrice}" 
                   min="0" 
                   step="1"
                   oninput="updateTotals()" />
        </td>
        <td>
            <span class="row-total">0</span> تومان
        </td>
        <td>
            <button type="button" class="btn btn-sm btn-danger" onclick="removePartRow(this)">
                <i class="bi bi-trash"></i>
            </button>
        </td>
    `;

    tbody.appendChild(row);

    updateTotals();
    updateEmptyHint();
}

function removePartRow(btn) {
    btn.closest('tr').remove();
    updateTotals();
    updateEmptyHint();
}

function updateTotals() {
    const tbody = document.getElementById('partsTableBody');
    if (!tbody) return;

    let partsTotal = 0;

    tbody.querySelectorAll('tr').forEach(row => {
        const qty = parseFloat(row.querySelector('.quantity-input')?.value) || 0;
        const price = parseFloat(row.querySelector('.price-input')?.value) || 0;
        const total = qty * price;

        const totalDisplay = row.querySelector('.row-total');
        if (totalDisplay) {
            totalDisplay.textContent = formatNumber(total);
        }

        partsTotal += total;
    });

    // به‌روزرسانی نمایش جمع قطعات
    const partsTotalDisplay = document.getElementById('partsTotalDisplay');
    if (partsTotalDisplay) {
        partsTotalDisplay.textContent = formatNumber(partsTotal);
    }

    // به‌روزرسانی هزینه کل
    const laborCost = parseFloat(document.getElementById('laborCostInput')?.value) || 0;
    const grandTotal = partsTotal + laborCost;

    const grandTotalDisplay = document.getElementById('grandTotalDisplay');
    if (grandTotalDisplay) {
        grandTotalDisplay.textContent = formatNumber(grandTotal);
    }
}

function updateEmptyHint() {
    const tbody = document.getElementById('partsTableBody');
    const hint = document.getElementById('emptyPartsHint');
    if (!tbody || !hint) return;

    const hasRows = tbody.querySelectorAll('tr').length > 0;
    hint.style.display = hasRows ? 'none' : 'block';
}

function formatNumber(n) {
    return new Intl.NumberFormat('fa-IR').format(Math.round(n));
}

function escapeHtml(text) {
    if (!text) return '';
    const div = document.createElement('div');
    div.textContent = text;
    return div.innerHTML;
}

// ═══════════════════════════════════════════
//  همگام‌سازی labor cost با محاسبات
// ═══════════════════════════════════════════
document.addEventListener('DOMContentLoaded', function () {
    const laborInput = document.getElementById('laborCostInput');
    if (laborInput) {
        laborInput.addEventListener('input', updateTotals);
    }

    // اگه Edit هست، ردیف‌های اولیه رو اضافه کن
    const existingData = window.initialPartsData;
    if (existingData && Array.isArray(existingData) && existingData.length > 0) {
        existingData.forEach(p => addPartRow(p));
    }

    updateEmptyHint();
});