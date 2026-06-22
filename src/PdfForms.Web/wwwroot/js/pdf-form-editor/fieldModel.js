// Pre-scans EVERY page's annotations up front and groups widgets by fully-qualified field
// name. This is the structural fix for the duplicate-name problem: one value object per name,
// however many widgets (even across pages) reference it.

export async function buildFieldModel(pdfDoc) {
    const byName = new Map(); // name -> field

    for (let p = 1; p <= pdfDoc.numPages; p++) {
        const page = await pdfDoc.getPage(p);
        const annots = await page.getAnnotations({ intent: 'display' });
        for (const a of annots) {
            if (a.subtype !== 'Widget') continue;
            const name = a.fieldName || '';
            if (!name) continue;

            let field = byName.get(name);
            if (!field) {
                field = {
                    name,
                    type: a.fieldType || 'Tx',          // 'Tx' | 'Btn' | 'Ch'
                    multiLine: !!a.multiLine,
                    maxLen: a.maxLen || 0,
                    comb: !!a.comb,
                    readOnly: !!a.readOnly,
                    options: a.options || null,         // for choice fields
                    isRadio: !!a.radioButton,
                    isCheckbox: !!a.checkBox,
                    da: appearanceOf(a),
                    value: normalizeInitialValue(a),
                    widgets: [],
                };
                byName.set(name, field);
            }
            field.widgets.push({
                id: a.id,
                pageIndex: p - 1,
                rect: a.rect,                            // PDF user space [x1,y1,x2,y2]
                exportValue: a.exportValue ?? a.buttonValue ?? null,
            });
        }
    }

    return { byName };
}

function appearanceOf(a) {
    const da = a.defaultAppearanceData || {};
    let color = null;
    if (da.fontColor && da.fontColor.length >= 3) {
        // pdf.js gives 0-255; the model/flattener use 0-1
        color = [da.fontColor[0] / 255, da.fontColor[1] / 255, da.fontColor[2] / 255];
    }
    return { fontSize: da.fontSize || 0, fontName: da.fontName || null, fontColor: color };
}

function normalizeInitialValue(a) {
    const v = a.fieldValue;
    if (v == null) return '';
    return Array.isArray(v) ? (v[0] ?? '') : String(v);
}
