(() => {
    const root = document.querySelector("[data-movimentos-page]");
    if (!root) {
        return;
    }

    const fieldset = document.getElementById("movement-fieldset");
    const includeButton = document.getElementById("include-button");
    const clearButton = document.getElementById("clear-button");
    const newButton = document.getElementById("new-button");
    const monthInput = document.getElementById("month-input");
    const productSelect = document.getElementById("product-select");
    const cosifSelect = document.getElementById("cosif-select");
    const yearInput = document.getElementById("year-input");
    const valueInput = document.getElementById("value-input");
    const descriptionInput = document.getElementById("description-input");

    const setEditingEnabled = (enabled) => {
        root.dataset.editingEnabled = enabled ? "true" : "false";

        if (enabled) {
            fieldset.removeAttribute("disabled");
            includeButton.disabled = false;
            return;
        }

        fieldset.setAttribute("disabled", "disabled");
        includeButton.disabled = true;
    };

    const rebuildCosifOptions = (options, selectedValue = "") => {
        cosifSelect.innerHTML = "";

        const placeholder = document.createElement("option");
        placeholder.value = "";
        placeholder.textContent = "Selecione um Cosif";
        cosifSelect.appendChild(placeholder);

        options.forEach((item) => {
            const option = document.createElement("option");
            option.value = item.cosifCode;
            option.textContent = item.displayText;
            option.selected = item.cosifCode === selectedValue;
            cosifSelect.appendChild(option);
        });
    };

    const loadCosifs = async (productCode, selectedValue = "") => {
        if (!productCode) {
            rebuildCosifOptions([], "");
            return;
        }

        const endpoint = root.dataset.cosifEndpoint;
        cosifSelect.disabled = true;

        try {
            const response = await fetch(`${endpoint}?productCode=${encodeURIComponent(productCode)}`, {
                headers: {
                    "X-Requested-With": "XMLHttpRequest"
                }
            });

            if (!response.ok) {
                throw new Error("Falha ao carregar os Cosifs.");
            }

            const cosifs = await response.json();
            rebuildCosifOptions(cosifs, selectedValue);
        } catch {
            rebuildCosifOptions([], "");
        } finally {
            if (root.dataset.editingEnabled === "true") {
                cosifSelect.disabled = false;
            }
        }
    };

    const clearFields = () => {
        monthInput.value = "";
        yearInput.value = "";
        productSelect.value = "";
        valueInput.value = "";
        descriptionInput.value = "";
        rebuildCosifOptions([], "");
    };

    clearButton?.addEventListener("click", () => {
        const editingEnabled = root.dataset.editingEnabled === "true";
        const hasPeriodFilter = root.dataset.periodFilter === "true";

        if (!editingEnabled && hasPeriodFilter) {
            window.location.assign(root.dataset.clearUrl);
            return;
        }

        clearFields();

        if (editingEnabled) {
            monthInput.focus();
        }
    });

    newButton?.addEventListener("click", async () => {
        setEditingEnabled(true);

        if (productSelect.value && cosifSelect.options.length <= 1) {
            await loadCosifs(productSelect.value, cosifSelect.dataset.selectedValue || "");
        }

        monthInput.focus();
    });

    productSelect?.addEventListener("change", async (event) => {
        const selectedProduct = event.target.value;
        await loadCosifs(selectedProduct, "");
    });

    setEditingEnabled(root.dataset.editingEnabled === "true");
})();
