# PRIA03 — Sincronizando el estado de la partida

José Carlos Cepero González · CIDEAD · Programación en red e inteligencia artificial.

## Abrir y ejecutar

Unity **6000.3.8f1 LTS**. Abrir `Assets/Scenes/Cepero_Gonzalez_JoseCarlos.unity`. Se conserva Netcode for GameObjects **2.9.2**, Multiplayer Play Mode **2.0.1** y Unity Transport **2.6.0**. Activar Player 2 desde Window > Multiplayer > Multiplayer Play Mode, iniciar Play, pulsar Host en el editor principal y Cliente en Player 2. Movimiento WASD, salto Espacio, ataque según Input Actions o botón ATACAR. Desconectar restaura los botones de conexión.

Vida y reloj usan NetworkVariables con escritura del servidor. Attack valida propietario, cooldown e impactos y deduplica colliders. La predicción y reconciliación del movimiento proceden del proyecto de la unidad; no se añade NetworkTransform competidor al personaje.

## Pruebas

`Documentacion/01_Matriz_Rubrica_y_Pruebas.md` contrasta el enunciado y la rúbrica con la memoria original de Pages. `Documentacion/03_Pruebas_reales_2026-12-25.md` recoge la nueva secuencia identificada. Las 28 figuras actuales están en `Documentacion/Capturas_Identificadas/manifest.json`, con fechas y SHA-256; todas muestran el nombre de la escena. El material de `Documentacion/Capturas/` corresponde a sesiones históricas fuera de esa memoria. `Assets/Editor/PRIA03NetworkLab.cs` contiene instrumentación explícita de editor para Network Simulator (150 ms ±30 ms y pérdida 2%), alcance, ráfagas y vida mínima. No forma parte de builds. El ensayo acerca el Host al objetivo mediante Teleport y solicita ataques reales; no representa entrada manual ni modifica las reglas de vida. Las capturas son cronológicas y auténticas. No reconstruyen fases anteriores.

## Procedencia

Base docente: https://github.com/Developodo/PRIA03-NetworkGameObject-Prediction . Se conserva la atribución; no se impone una licencia nueva a material del docente ni de Unity. El original y PRIA02 permanecen separados.

La memoria se mantiene únicamente en su archivo original de Apple Pages, con 36 páginas, cuatro tablas nativas y 28 figuras reales, revisadas el 29/12/2026. La portada conceptual y el anexo de código (§3.1–3.4) complementan las pruebas del 25/12/2026. El vídeo y la exportación final a PDF los realizará el alumno. La grabación de entrega debe incluir perfil Moodle visible y al menos 30 segundos, conforme al enunciado.

## Portada de la memoria

![Ilustración conceptual de PRIA03](Documentacion/Portada_PRIA03_conceptual.png)

Ilustración conceptual de portada; no es una captura de ejecución y no forma parte de las 28 figuras del proceso.

## Repositorio propio y evidencias

https://github.com/Exper-Lab/PRIA03_Sincronizando_Estado_Partida

- [Matriz de requisitos y pruebas](Documentacion/01_Matriz_Rubrica_y_Pruebas.md)
- [Manifiesto de las 28 capturas de Pages](Documentacion/Capturas_Identificadas/manifest.json)
- [Pruebas reales](Documentacion/03_Pruebas_reales_2026-12-25.md)
- [Correspondencia con las 36 páginas finales](Documentacion/06_Correspondencia_memoria_final.json)
- [Verificación de entrega](Documentacion/05_Verificacion_de_entrega.md)

La base no incluye respawn automático cuando un empujón expulsa al jugador de la plataforma. Las pruebas lo registran; iniciar una sesión nueva restablece vida y reloj.
