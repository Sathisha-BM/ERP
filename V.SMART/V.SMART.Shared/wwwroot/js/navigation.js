//// ============================================================
//// NAVIGATION OUTSIDE CLICK
//// ============================================================

//window.registerNavOutsideClick = function (dotNetHelper) {

//    // Remove previous handler
//    window.unregisterNavOutsideClick();

//    if (!dotNetHelper) {
//        return;
//    }

//    let isActive = true;

//    window.vsNavOutsideClickHandler = function (event) {

//        if (!isActive) {
//            return;
//        }

//        // If Blazor circuit is gone, stop handling
//        if (!dotNetHelper) {
//            isActive = false;
//            window.unregisterNavOutsideClick();
//            return;
//        }

//        const target = event.target;

//        if (!target) {
//            return;
//        }

//        // Click inside mini navigation item
//        const miniItem = target.closest(".vs-mini-item");

//        // Click inside flyout
//        const flyout = target.closest(".vs-flyout");

//        // Don't close when clicking navigation itself
//        if (miniItem || flyout) {
//            return;
//        }

//        // Click outside -> close flyout
//        dotNetHelper
//            .invokeMethodAsync("CloseFlyout")
//            .catch(function () {

//                // Blazor circuit is disconnected
//                isActive = false;

//                window.unregisterNavOutsideClick();
//            });
//    };

//    document.addEventListener(
//        "click",
//        window.vsNavOutsideClickHandler
//    );
//};


//// ============================================================
//// UNREGISTER NAVIGATION OUTSIDE CLICK
//// ============================================================

//window.unregisterNavOutsideClick = function () {

//    if (window.vsNavOutsideClickHandler) {

//        document.removeEventListener(
//            "click",
//            window.vsNavOutsideClickHandler
//        );

//        window.vsNavOutsideClickHandler = null;
//    }
//};


//// ============================================================
//// SCROLL HANDLER
//// ============================================================

//window.registerScrollHandler = function (dotNetHelper) {

//    // Remove previous handler
//    window.unregisterScrollHandler();

//    if (!dotNetHelper) {
//        return;
//    }

//    let isActive = true;

//    window.vsScrollHandler = function () {

//        if (!isActive) {
//            return;
//        }

//        if (!dotNetHelper) {
//            isActive = false;

//            window.unregisterScrollHandler();

//            return;
//        }

//        dotNetHelper
//            .invokeMethodAsync("OnScroll")
//            .catch(function () {

//                // Blazor circuit disconnected
//                isActive = false;

//                window.unregisterScrollHandler();
//            });
//    };

//    window.addEventListener(
//        "scroll",
//        window.vsScrollHandler,
//        {
//            passive: true
//        }
//    );
//};


//// ============================================================
//// UNREGISTER SCROLL HANDLER
//// ============================================================

//window.unregisterScrollHandler = function () {

//    if (window.vsScrollHandler) {

//        window.removeEventListener(
//            "scroll",
//            window.vsScrollHandler
//        );

//        window.vsScrollHandler = null;
//    }
//};



// ============================================================
// NAVIGATION OUTSIDE CLICK
// ============================================================

window.vsNavOutsideClickHandler = null;
window.vsNavOutsideClickDotNet = null;
window.vsNavOutsideClickActive = false;

window.registerNavOutsideClick = function (dotNetHelper) {
    window.unregisterNavOutsideClick();

    if (!dotNetHelper) return;

    window.vsNavOutsideClickDotNet = dotNetHelper;
    window.vsNavOutsideClickActive = true;

    window.vsNavOutsideClickHandler = async function (event) {
        if (!window.vsNavOutsideClickActive) return;

        const target = event.target;

        if (!target || typeof target.closest !== "function")
            return;

        if (target.closest(".vs-mini-item") ||
            target.closest(".vs-flyout")) {
            return;
        }

        const helper = window.vsNavOutsideClickDotNet;

        if (!helper) return;

        try {
            await helper.invokeMethodAsync("CloseFlyout");
        } catch {
            if (window.vsNavOutsideClickDotNet === helper) {
                window.unregisterNavOutsideClick();
            }
        }
    };

    document.addEventListener(
        "click",
        window.vsNavOutsideClickHandler
    );
};

window.unregisterNavOutsideClick = function () {
    window.vsNavOutsideClickActive = false;

    if (window.vsNavOutsideClickHandler) {
        document.removeEventListener(
            "click",
            window.vsNavOutsideClickHandler
        );
    }

    window.vsNavOutsideClickHandler = null;
    window.vsNavOutsideClickDotNet = null;
};


// ============================================================
// SCROLL HANDLER
// ============================================================

window.vsScrollHandler = null;
window.vsScrollDotNet = null;
window.vsScrollActive = false;
window.vsScrollPending = false;
window.vsScrollTimer = null;
window.vsLastScrollTime = 0;

window.registerScrollHandler = function (dotNetHelper) {
    window.unregisterScrollHandler();

    if (!dotNetHelper) return;

    window.vsScrollDotNet = dotNetHelper;
    window.vsScrollActive = true;
    window.vsScrollPending = false;
    window.vsLastScrollTime = 0;

    window.vsScrollHandler = function () {
        if (!window.vsScrollActive ||
            window.vsScrollPending ||
            window.vsScrollTimer !== null) {
            return;
        }

        const delay = Math.max(
            0,
            100 - (Date.now() - window.vsLastScrollTime)
        );

        window.vsScrollTimer = window.setTimeout(async function () {
            window.vsScrollTimer = null;

            if (!window.vsScrollActive ||
                window.vsScrollPending) {
                return;
            }

            const helper = window.vsScrollDotNet;

            if (!helper) {
                window.unregisterScrollHandler();
                return;
            }

            window.vsScrollPending = true;
            window.vsLastScrollTime = Date.now();

            try {
                await helper.invokeMethodAsync("OnScroll");
            } catch {
                if (window.vsScrollDotNet === helper) {
                    window.unregisterScrollHandler();
                }
            } finally {
                window.vsScrollPending = false;
            }
        }, delay);
    };

    window.addEventListener(
        "scroll",
        window.vsScrollHandler,
        { passive: true }
    );
};

window.unregisterScrollHandler = function () {
    window.vsScrollActive = false;

    if (window.vsScrollHandler) {
        window.removeEventListener(
            "scroll",
            window.vsScrollHandler
        );
    }

    if (window.vsScrollTimer !== null) {
        window.clearTimeout(window.vsScrollTimer);
    }

    window.vsScrollHandler = null;
    window.vsScrollDotNet = null;
    window.vsScrollPending = false;
    window.vsScrollTimer = null;
};
