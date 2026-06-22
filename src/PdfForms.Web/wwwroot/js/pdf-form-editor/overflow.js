// Pure geometric-fit helpers. A control "fits" when its content does not overflow its box:
// single-line by width, multiline by height. Because controls use overflow:hidden, an overflow
// shows up as scrollWidth/scrollHeight exceeding the client box.

export function fits(control, multiLine) {
    if (multiLine) {
        return control.scrollHeight <= control.clientHeight + 1; // +1 px sub-pixel tolerance
    }
    return control.scrollWidth <= control.clientWidth + 1;
}

export function applyMaxLen(value, maxLen) {
    return maxLen > 0 && value.length > maxLen ? value.slice(0, maxLen) : value;
}
