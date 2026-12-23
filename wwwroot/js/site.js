document.addEventListener("submit", (event) => {
    const form = event.target;

    // <form data-confirm="..."> : demande une confirmation avant l'envoi.
    if (form.dataset.confirm && !window.confirm(form.dataset.confirm)) {
        event.preventDefault();
        return;
    }

    // Évite les enregistrements en double lors d'un double clic.
    if (form.method === "post") {
        if (form.dataset.envoye) event.preventDefault();
        form.dataset.envoye = "1";
    }
});

// Retour arrière du navigateur : la page restaurée doit pouvoir être renvoyée.
window.addEventListener("pageshow", () => {
    document.querySelectorAll("form[data-envoye]").forEach((form) => delete form.dataset.envoye);
});
