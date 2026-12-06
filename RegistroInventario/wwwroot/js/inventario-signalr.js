window.inventarioSignalR = (() => {
    let connection;
    let dotNetReference;
    let reconnectTimer;
    let starting = false;
    let disposed = false;

    function notifyConnectionState(isConnected) {
        dotNetReference?.invokeMethodAsync("OnConnectionStateChanged", isConnected)
            .catch(error => console.error("No se pudo actualizar el estado de SignalR.", error));
    }

    function scheduleReconnect() {
        if (disposed || reconnectTimer) {
            return;
        }

        reconnectTimer = window.setTimeout(() => {
            reconnectTimer = undefined;
            void start();
        }, 5000);
    }

    async function start() {
        if (!connection || disposed || starting ||
            connection.state !== signalR.HubConnectionState.Disconnected) {
            return;
        }

        starting = true;
        try {
            await connection.start();
            notifyConnectionState(true);
            console.info("Conexión SignalR de inventario establecida.");
        } catch (error) {
            notifyConnectionState(false);
            console.error("No se pudo conectar con el Hub de inventario.", error);
            scheduleReconnect();
        } finally {
            starting = false;
        }
    }

    return {
        async connect(reference) {
            if (!window.signalR?.HubConnectionBuilder) {
                console.error("No se cargó la biblioteca cliente oficial de SignalR.");
                return;
            }

            if (connection) {
                dotNetReference = reference;
                return;
            }

            disposed = false;
            dotNetReference = reference;
            connection = new signalR.HubConnectionBuilder()
                .withUrl("/inventarioHub")
                .withAutomaticReconnect()
                .build();

            connection.on("StockActualizado", payload => {
                if (!payload || !Number.isInteger(payload.productoId) ||
                    typeof payload.nombreProducto !== "string" ||
                    !Number.isFinite(payload.stockActual) ||
                    typeof payload.fechaActualizacion !== "string") {
                    console.error("Se recibió una notificación de inventario no válida.", payload);
                    return;
                }

                dotNetReference?.invokeMethodAsync("OnStockActualizado", payload)
                    .catch(error => console.error("No se pudo actualizar la interfaz de inventario.", error));
            });

            connection.onreconnecting(error => {
                notifyConnectionState(false);
                console.warn("Se perdió la conexión con el Hub de inventario; intentando reconectar.", error);
            });

            connection.onreconnected(() => {
                notifyConnectionState(true);
                console.info("Conexión con el Hub de inventario restablecida.");
            });

            connection.onclose(error => {
                notifyConnectionState(false);
                if (error) {
                    console.error("La conexión con el Hub de inventario se cerró.", error);
                }
                scheduleReconnect();
            });

            await start();
        },

        async disconnect() {
            disposed = true;
            if (reconnectTimer) {
                window.clearTimeout(reconnectTimer);
                reconnectTimer = undefined;
            }

            const activeConnection = connection;
            connection = undefined;
            dotNetReference = undefined;
            if (activeConnection) {
                await activeConnection.stop();
            }
        }
    };
})();
