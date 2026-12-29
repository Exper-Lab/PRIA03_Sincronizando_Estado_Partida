# Revisión de evidencias identificadas — pruebas 25/12/2026, memoria final 29/12/2026

Memoria original revisada en Apple Pages, sin crear otra memoria ni generar PDF:
`iCloud/Pages/Formación/Cepero_Gonzalez_JoseCarlos_PRIA03_Tarea.pages`.

- 36 páginas, 28 figuras del proceso en el flujo del texto, cuatro tablas nativas de teoría y un índice automático enlazado con 19 destinos. La ilustración conceptual de portada eleva el total a 29 imágenes; no se cuenta como captura real.
- Cada figura comparte página con su imagen y explicación. Sin páginas vacías en la comprobación de contenido de las 36 páginas.
- Nombre exacto de escena: `Cepero_Gonzalez_JoseCarlos`, conservando su GUID y actualizando Build Settings.
- Las 28 imágenes de `manifest.json` están ordenadas cronológicamente por su captura real. El manifiesto conserva fecha y SHA-256. Las figuras 2 y 3 tienen el mismo encuadre; la explicación de la figura 3 se ha corregido para no atribuirle una revisión del Inspector de Spawn que no muestra. No se ha recreado ni sustituido esa toma histórica.
- El OCR reconoce el nombre del alumno en la barra del editor de todas las imágenes de esta secuencia; véase `comprobacion_identificacion.txt`.
- Captura nativa con `screencapture -x`, sin incluir el cursor. Sin reconstruir ni retocar pantallas anteriores.
- Nueva ejecución documentada: se retiraron reloj y botón de la escena, se revisó/probó la base y se reincorporaron. Los scripts de vida y ataque ya existían: no se atribuye su creación a estas imágenes.

## Comprobaciones reales

Dos procesos Unity mediante Multiplayer Play Mode. Se verificaron conexión, movimiento y salto con teclado de ambos jugadores, vida 100, ataques mediante ambos botones y empujones, reloj, entrada tardía, desconexión y reconexión, límite cero, alcance, cooldown local y simulación de 150 ms ±30 ms y pérdida del 2 %. La nueva sesión restablece vida 100 y reloj; las muestras finales coinciden en 40 s. Los ensayos instrumentados de acercamiento/cooldown/límite están diferenciados de la entrada manual. La base no incluye respawn tras salir del suelo, limitación registrada en la memoria. Los registros UTC nuevos comienzan a 15:29:37 y terminan a 15:34:11; el resto corresponde a ensayos previos conservados.

No se encontraron `error CS`, `Exception:` ni `ERROR ensayo` en los logs de editor y clon revisados. La memoria no atribuye una prueba entre redes físicas diferentes ni una medición de RTT de Internet.

## Rúbrica y entrega

Referencia: enunciado oficial PRIA03, páginas 2, 7–10, contenidos y orientaciones CIDEAD. Se preserva la teoría de los tres componentes y sus tablas de parámetros; se relacionan los seis bloques de puntuación con las secciones de la memoria. La skill solicitada no estaba disponible en las ubicaciones consultadas; no se afirma haberla ejecutado.

El repositorio de Exper-Lab se actualiza con la versión corregida y se contrasta su árbol de archivos con el local. La verificación de publicación y correspondencia documental se registra en Documentacion/05_Verificacion_de_entrega.md. El alumno realizará el vídeo final. La autorización de comprobación de credencial/publicación ya fue concedida y no se solicita de nuevo.

`Descartadas` conserva dos tomas de revisión no insertadas en Pages; no forman parte de las 28 figuras. Las capturas anteriores sin identificación quedan fuera de la memoria revisada.
