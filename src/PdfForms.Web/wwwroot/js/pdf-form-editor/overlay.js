import { PADDING_PT, LINE_HEIGHT_FACTOR, DEFAULT_FONT_PT } from './constants.js';

// Builds the absolutely-positioned form controls for one page. Positions come straight from
// viewport.convertToViewportRectangle(widget.rect) — the SAME viewport used to render the
// canvas — so controls line up with the printed boxes exactly, with no manual offsets.
export function buildPageOverlay(pageEl, viewport, model, pageIndex, controllers) {
    const scale = viewport.scale;
    for (const field of model.byName.values()) {
        for (const w of field.widgets) {
            if (w.pageIndex !== pageIndex) continue;

            const r = viewport.convertToViewportRectangle(w.rect);
            const left = Math.min(r[0], r[2]);
            const top = Math.min(r[1], r[3]);
            const width = Math.abs(r[2] - r[0]);
            const height = Math.abs(r[3] - r[1]);

            const control = createControl(field, w, scale);
            control.style.left = `${left}px`;
            control.style.top = `${top}px`;
            control.style.width = `${width}px`;
            control.style.height = `${height}px`;
            pageEl.appendChild(control);

            controllers.get(field.name).register(control);
        }
    }
}

function createControl(field, w, scale) {
    let el;
    if (field.type === 'Btn') {
        el = document.createElement('input');
        el.type = field.isRadio ? 'radio' : 'checkbox';
        if (field.isRadio) el.name = `pfe_rg_${field.name}`;
        el.dataset.exportValue = w.exportValue || 'On';
    } else if (field.type === 'Ch') {
        el = document.createElement('select');
        for (const opt of field.options || []) {
            const o = document.createElement('option');
            o.value = opt.exportValue;
            o.textContent = opt.displayValue ?? opt.exportValue;
            el.appendChild(o);
        }
    } else if (field.multiLine) {
        el = document.createElement('textarea');
    } else {
        el = document.createElement('input');
        el.type = 'text';
    }

    el.className = 'pfe-field';
    el.dataset.fieldName = field.name;
    el.title = field.name;

    if (field.type !== 'Btn') {
        const fontPx = (field.da.fontSize > 0 ? field.da.fontSize : DEFAULT_FONT_PT) * scale;
        el.style.fontSize = `${fontPx}px`;
        el.style.padding = `${PADDING_PT * scale}px`;
        if (field.multiLine) el.style.lineHeight = `${fontPx * LINE_HEIGHT_FACTOR}px`;
        if (field.maxLen > 0 && !field.multiLine) el.maxLength = field.maxLen;
    }

    if (field.readOnly) {
        if (field.type === 'Btn') el.disabled = true;
        else el.readOnly = true;
    }
    return el;
}
