
document.addEventListener("DOMContentLoaded", () => {

    const contadores = document.querySelectorAll(".contador[data-count]");

    contadores.forEach(contador => {

        const objetivo = parseInt(contador.dataset.count, 10);

        if (isNaN(objetivo)) return;

        const duracion = 1200;
        const inicio = performance.now();

        function actualizarContador(tiempoActual) {

            const progreso = Math.min(
                (tiempoActual - inicio) / duracion,
                1
            );

            const valorActual = Math.floor(
                objetivo * progreso
            );

            contador.textContent = valorActual.toLocaleString("es");

            if (progreso < 1) {
                requestAnimationFrame(actualizarContador);
            } else {
                contador.textContent = objetivo.toLocaleString("es");
            }
        }

        requestAnimationFrame(actualizarContador);
    });

});
