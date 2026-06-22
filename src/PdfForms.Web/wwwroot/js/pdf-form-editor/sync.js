import { fits, applyMaxLen } from './overflow.js';

// One controller per unique field name. It owns the field's single value and every control
// that displays it, so:
//  - duplicate-name widgets stay in lock-step (type in one, all update), and
//  - overflow is enforced against EVERY widget of the field, so the full value is visible in
//    all of them (the smallest box governs) — guaranteeing saved == visible everywhere.
export class FieldController {
    constructor(field, onChange) {
        this.field = field;
        this.onChange = onChange || (() => {});
        this.controls = [];
        this.lastGood = field.value || '';
    }

    register(control) {
        this.controls.push(control);
        this._init(control);
        if (this.field.type === 'Btn') {
            control.addEventListener('change', () => this._onButton(control));
        } else if (control.tagName === 'SELECT') {
            control.addEventListener('change', () => this._onChoice(control));
        } else {
            // 'input' also fires after paste/cut/drop/IME, so it is the single catch-all.
            control.addEventListener('input', () => this._onText(control));
        }
    }

    setValue(value) {
        const v = value == null ? '' : String(value);
        this.field.value = v;
        this.lastGood = v;
        if (this.field.type === 'Btn') this._reflectButton();
        else this._setAll(v);
    }

    // ---- text fields (Tx single/multi) ----
    _onText(source) {
        let v = applyMaxLen(source.value, this.field.maxLen);
        const caret = source.selectionStart;

        this._setAll(v);
        if (!this.controls.every(c => fits(c, this.field.multiLine))) {
            // Doesn't fit: keep the longest prefix that does (Acrobat-style — fill to capacity,
            // never hide overflow). A pasted blob fills what fits; a keystroke past the edge is
            // dropped.
            v = this._largestFitting(v);
            this._setAll(v);
            const pos = Math.min(caret, v.length);
            try { source.setSelectionRange(pos, pos); } catch { /* non-text control */ }
        }
        this.lastGood = v;
        this.field.value = v;
        this.onChange();
    }

    // longest prefix of `value` that fits every control (binary search on length)
    _largestFitting(value) {
        let lo = 0, hi = value.length;
        while (lo < hi) {
            const mid = Math.ceil((lo + hi) / 2);
            this._setAll(value.slice(0, mid));
            if (this.controls.every(c => fits(c, this.field.multiLine))) lo = mid;
            else hi = mid - 1;
        }
        return value.slice(0, lo);
    }

    _onChoice(source) {
        this.field.value = source.value;
        this._setAll(source.value);
        this.onChange();
    }

    _setAll(v) {
        for (const c of this.controls) {
            if (c.tagName === 'SELECT') { if (c.value !== v) c.value = v; }
            else if (c.value !== v) c.value = v;
        }
    }

    // ---- buttons (checkbox / radio) ----
    _onButton(source) {
        const exp = source.dataset.exportValue || 'On';
        if (this.field.isRadio) {
            this.field.value = source.checked ? exp : this.field.value;
        } else {
            this.field.value = source.checked ? exp : 'Off';
        }
        this._reflectButton();
        this.onChange();
    }

    _reflectButton() {
        for (const c of this.controls) {
            c.checked = (c.dataset.exportValue || 'On') === this.field.value;
        }
    }

    _init(control) {
        if (this.field.type === 'Btn') {
            control.checked = (control.dataset.exportValue || 'On') === this.field.value;
        } else {
            control.value = this.field.value;
        }
    }
}
