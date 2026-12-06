window.reportes = {
    descargarCsv: (nombreArchivo, contenido) => {
        const archivo = new Blob([contenido], { type: "text/csv;charset=utf-8" });
        const url = URL.createObjectURL(archivo);
        const enlace = document.createElement("a");

        enlace.href = url;
        enlace.download = nombreArchivo;
        document.body.appendChild(enlace);
        enlace.click();
        enlace.remove();

        window.setTimeout(() => URL.revokeObjectURL(url), 1000);
    }
};
