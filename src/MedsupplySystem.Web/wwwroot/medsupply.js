window.medsupply = {
    downloadFile: (fileName, contentType, base64Data) => {
        const link = document.createElement("a");
        link.download = fileName;
        link.href = `data:${contentType};base64,${base64Data}`;
        document.body.appendChild(link);
        link.click();
        link.remove();
    },
    printPage: () => window.print(),
    enableResizableGrids: () => {
        const tables = document.querySelectorAll("table.data-grid[data-resizable-grid='true']");

        tables.forEach(table => {
            if (table.dataset.resizableInitialized === "true") {
                return;
            }

            const cols = Array.from(table.querySelectorAll("colgroup col"));
            const headerRow = table.tHead?.rows?.[0];

            if (!cols.length || !headerRow) {
                return;
            }

            Array.from(headerRow.cells).forEach((cell, index) => {
                const col = cols[index];

                if (!col || cell.querySelector(":scope > .col-resize-handle")) {
                    return;
                }

                cell.classList.add("resizable-column");

                const handle = document.createElement("span");
                handle.className = "col-resize-handle";
                handle.title = "Resize column";
                handle.setAttribute("aria-hidden", "true");

                handle.addEventListener("click", event => {
                    event.preventDefault();
                    event.stopPropagation();
                });

                handle.addEventListener("pointerdown", event => {
                    if (event.button !== 0) {
                        return;
                    }

                    event.preventDefault();
                    event.stopPropagation();

                    const startX = event.clientX;
                    const startWidth = parseFloat(col.style.width) || cell.getBoundingClientRect().width;
                    const minWidth = parseFloat(col.dataset.minWidth) || 64;
                    const previousUserSelect = document.body.style.userSelect;

                    table.classList.add("is-resizing");
                    document.body.classList.add("grid-column-resizing");
                    document.body.style.userSelect = "none";

                    const onPointerMove = moveEvent => {
                        const nextWidth = Math.max(minWidth, startWidth + moveEvent.clientX - startX);
                        col.style.width = `${Math.round(nextWidth)}px`;
                    };

                    const onPointerUp = () => {
                        table.classList.remove("is-resizing");
                        document.body.classList.remove("grid-column-resizing");
                        document.body.style.userSelect = previousUserSelect;
                        document.removeEventListener("pointermove", onPointerMove);
                        document.removeEventListener("pointerup", onPointerUp);
                    };

                    document.addEventListener("pointermove", onPointerMove);
                    document.addEventListener("pointerup", onPointerUp);
                });

                cell.appendChild(handle);
            });

            table.dataset.resizableInitialized = "true";
        });
    }
};
