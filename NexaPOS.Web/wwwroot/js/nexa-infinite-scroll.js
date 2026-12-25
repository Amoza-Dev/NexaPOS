let observer = null;
let targetElement = null;
let dotNetHelper = null;
let isCalling = false;

export function observe(element, helper) {
    disconnect();

    targetElement = element;
    dotNetHelper = helper;

    observer = new IntersectionObserver(async entries => {
        if (!entries.some(entry => entry.isIntersecting) || isCalling)
            return;

        isCalling = true;

        try {
            await dotNetHelper.invokeMethodAsync("LoadMoreProducts");
        } finally {
            isCalling = false;
        }
    }, {
        root: null,
        rootMargin: "300px 0px",
        threshold: 0
    });

    if (targetElement)
        observer.observe(targetElement);
}

export function refresh() {
    if (!observer || !targetElement)
        return;

    observer.unobserve(targetElement);
    observer.observe(targetElement);
}

export function disconnect() {
    if (observer)
        observer.disconnect();

    observer = null;
    targetElement = null;
    dotNetHelper = null;
    isCalling = false;
}