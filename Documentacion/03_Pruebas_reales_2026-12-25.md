# Pruebas reales — nueva secuencia identificada del 25/12/2026

Unity 6000.3.8f1, NGO 2.9.2, MPPM 2.0.1; editor principal y Player 2, dos procesos en el mismo Mac mediante loopback. Las figuras definitivas son las 28 de `Capturas_Identificadas/manifest.json`, las mismas insertadas en Pages. Los ensayos anteriores de `Capturas/` se conservan como historial, no como evidencias identificadas de la memoria revisada.

## Entrada y base (figuras 1–10)

Se revisan escena identificada, NetworkManager/Transport/Player_NET, escenario y Spawn, prefab, referencia de vida, motor, predicción, Attack e Input Actions. Reloj/botón se habían retirado para esta nueva secuencia; los scripts de vida y ataque ya existían. Conexión real con vida 100 en ambos jugadores. La entrada D/A y Espacio en cada Game view mueve y hace saltar al propietario: host (−6,1,08)→(−3,50,2,32); cliente (6,1,08)→(3,70,2,37), expresado como (x,y). Esta prueba utiliza teclado, sin Teleport instrumental.

## Ampliación y pruebas de juego (figuras 11–20)

Se detiene Play y se ejecuta la herramienta explícita que crea conjuntamente reloj/TMP y botón/adaptador. Se revisan referencias y RectTransforms; reloj en (−30,−110) debajo de la fila de conexión, botón abajo a la derecha. Antes de sesión el botón permanece deshabilitado.

- Host inicia el reloj; Client se incorpora después. Muestras simultáneas a 8 s, captura posterior a 9 s en ambos. Vida 100/100.
- Ensayo instrumentado de veinte RequestAttack en un frame, tras acercar al host: Client 100→90 y x 6→6,75 por empujón. Un impacto aceptado.
- A y botón ATACAR del cliente: Host 100→90, x 4,90→4,11. Ambas muestras coinciden en vida 90/90 y tiempo 46 s.
- D y botón ATACAR del host: Client 90→80 y empujón. Ambas muestras coinciden en vida 90/80 y tiempo 61 s.

## Conexión degradada, límites y reconexión (figuras 21–27)

Network Simulator de Multiplayer Tools 2.2.8: retardo 150 ms ±30 de jitter, pérdida 2 %, disponible y conectado en ambos. Ataque a 5 m: 80→80. Veinte solicitudes en alcance: 80→70, con recepción posterior del cliente. Doce intentos a intervalos de 0,75 s llegan a cero y los adicionales no producen negativos. Se contrasta el estado con logs y banco de pruebas, no con una pantalla vacía.

Los empujones continuados sacan a los jugadores de la plataforma; caen fuera de cámara porque la base no incluye respawn automático. La herramienta acerca al host al objetivo antes de los intentos: se explica como instrumentación y no como movimiento de teclado.

Desconexión limpia mediante el método de SimpleNetUI: se elimina el objeto del cliente. Reconexión: nuevo OwnerClientId=2 con vida 100; el Host conserva su vida 90 y reloj en marcha. Ambas muestras a 118 s. No se promete persistencia de vida del objeto despawneado.

## Reinicio y consola (figura 28)

Detener Play y comenzar una nueva sesión, volver a conectar ambos: vida 100 y reloj reiniciado. Muestras finales a 40 s coinciden. En la búsqueda revisada de logs de editor/clon no aparecen `error CS`, `Exception:` ni `ERROR ensayo`. El aviso previo CS0414 por _jumpPressed sin uso y los mensajes de licencia no se atribuyen a la sincronización del juego. No se afirma ausencia absoluta de avisos del editor.

## Trazabilidad

`Capturas_Identificadas/registro_host.txt` y `registro_client.txt` conservan UTC, rol, conexión, tiempo, propietario, vida y posición. La nueva secuencia va desde 15:29:37 a 15:34:11 UTC; los registros contienen también ensayos previos. El manifiesto registra los 28 PNG, fechas reales y SHA-256, en orden cronológico. OCR reconoce el nombre del alumno en todos. Captura nativa sin cursor; sin retocar títulos ni reconstruir fases anteriores.

## Entrega

La matriz 01 contrasta los quince aspectos teóricos y el baremo con Pages. El repositorio de Exper-Lab se actualiza con esta versión. El alumno hará el vídeo final; no se publica una toma técnica como sustitución ni se genera PDF.
