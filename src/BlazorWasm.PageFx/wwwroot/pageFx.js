// This file is automatically referenced.

let inClassRoute = "page-fx-route-in";
let outClassRoute = "page-fx-route-out";

export function transitOut(selector, durationMs) {
    return new Promise((resolve) => {
        const querySelector = document.querySelector(selector);
        if (!querySelector) {
            console.warn(`Element with selector "${selector}" not found for transitOut.`);
            resolve();
            return;
        }
        querySelector.classList.add(outClassRoute);
        querySelector.classList.remove(inClassRoute);

        // resolve after animation duration
        setTimeout(resolve, durationMs);
    });
}

export function transitIn(selector) {
    const querySelector = document.querySelector(selector);
    if (!querySelector) {
        console.warn(`Element with selector "${selector}" not found for transitIn.`);
        return;
    }
    // ensure we remove the class so it transitions back to visible
    querySelector.classList.add(inClassRoute);
    querySelector.classList.remove(outClassRoute);
}

export function initialTransition(selector, durationMs) {
    let inClassInit = "page-fx-init-in";
    let outClassInit = "page-fx-init-out";

    return new Promise((resolve) => {

        const el = document.querySelector(selector);
        if (!el) {
            console.warn(`Element with selector "${selector}" not found for initialTransition.`);
            resolve();
            return;
        }

        // start hidden
        el.classList.add(outClassInit);
        el.classList.remove(inClassInit);

        setTimeout(() => {
                el.classList.add(inClassInit);
                el.classList.remove(outClassInit);
                resolve();
            },
            durationMs);
    });
}
