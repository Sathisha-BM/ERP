window.focusItemTextbox = function () {
    const inputs = document.querySelectorAll("#itemTextbox input");

    if (inputs.length > 0) {
        inputs[inputs.length - 1].focus();
    }
};