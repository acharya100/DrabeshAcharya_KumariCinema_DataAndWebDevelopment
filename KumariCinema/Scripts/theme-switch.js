// This button makes it day time or night time!
function toggleTheme() {
    const body = document.body;
    // Magic happens here to change the color
    const isLight = body.classList.toggle('light-mode');
    // We remember if we like the sun or the moon more
    localStorage.setItem('theme', isLight ? 'light' : 'dark');
    // Tell the button to change its name
    updateThemeUI(isLight);
}

// This tells the button what to say on its tummy
function updateThemeUI(isLight) {
    const btnText = document.getElementById('theme-toggle-text');
    if (btnText) {
        // If it's bright out, the button says we can go to sleep
        // If it's dark out, the button says we can wake up
        btnText.innerText = isLight ? 'DARK MODE' : 'LIGHT MODE';
    }
}

// This part makes sure it stays the way we liked it before
function applyInitialTheme() {
    const savedTheme = localStorage.getItem('theme');
    // Sometimes the computer already knows what we want
    const systemPrefersLight = window.matchMedia && window.matchMedia('(prefers-color-scheme: light)').matches;
    const isLight = (savedTheme === 'light' || (!savedTheme && systemPrefersLight));

    // Choose the right color for the background
    if (isLight) {
        document.body.classList.add('light-mode');
    } else {
        document.body.classList.remove('light-mode');
    }

    // Wait for the computer to be ready, then fix the button name
    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', () => updateThemeUI(isLight));
    } else {
        updateThemeUI(isLight);
    }
}

// Do the magic right now!
applyInitialTheme();
