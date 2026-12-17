const lobbies = document.querySelector("#lobbies");
let displayedHtml = lobbies.innerHTML.trim();

async function refreshLobbies() {
    try {
        const response = await fetch(lobbies.dataset.refresh, { cache: "no-store" });
        if (response.ok) {
            const html = (await response.text()).trim();
            if (html !== displayedHtml) {
                const focusedLink = lobbies.contains(document.activeElement)
                    ? document.activeElement.getAttribute("href")
                    : null;
                lobbies.innerHTML = html;
                displayedHtml = html;
                if (focusedLink) {
                    const replacement = [...lobbies.querySelectorAll("a")]
                        .find(link => link.getAttribute("href") === focusedLink);
                    replacement?.focus();
                }
            }
        }
    } finally {
        window.setTimeout(() => refreshLobbies().catch(console.error), 3000);
    }
}

window.setTimeout(() => refreshLobbies().catch(console.error), 3000);
