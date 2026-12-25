# PRIA03 · Integración sobre el proyecto original del docente

**José Carlos Cepero González · 25/12/2026 · punto de recuperación técnico**

Este proyecto es una copia de trabajo del ZIP auténtico de referencia, no un proyecto definitivo probado. El original descargado se conserva sin modificar en `~/Downloads/PRIA03-NGO-Prediction.zip` (1 063 695 bytes, SHA-256 `c52aa2afea396eb36e863e0f673b08f5e029cef2af5c8a5cb337609f834922a4`). Se comprobó el ZIP completo con unzip -t. No se modificó PRIA02; sus proyectos fueron observados posteriormente en `/Volumes/Desarrollo/UnityDev/PRIA02/`.

Destino previsto: `/Volumes/Desarrollo/UnityDev/PRIA03`. La sesión actual rechazó crear esa carpeta (acceso limitado al anterior espacio de trabajo). Se conserva una copia pequeña de integración en una ubicación temporal, sin Library/Temp ni ejecución de Unity, evitando generar cachés grandes en el disco de arranque.

## Versiones y configuración comprobadas en archivos

- Base del docente: Unity `6000.3.5f2`, Netcode for GameObjects `2.9.2`, Input System `1.17.0`, Multiplayer Play Mode `2.0.1`, Multiplayer Tools `2.2.8`, URP `17.3.0`.
- Unity instalado en el Mac: `6000.3.8f1 LTS`. Mantener manifest y packages-lock originales durante primera importación; registrar y documentar cambios si Unity solicita una migración o actualización indispensable. No se ha modificado ProjectVersion.txt.
- Escena original `Assets/Scenes/SampleScene.unity`; transporte UnityTransport en loopback `127.0.0.1:7777`, Tick Rate `60`, snapshots `30`, dos jugadores, gestión de escenas activada, Network Simulator presente.
- Prefab Player_NET: NetworkObject, CharacterController, CapsuleCollider, PlayerInput, PlayerStats, CharacterMotorCC, NetPredictedController, Attack, canvas de vida. El Inspector del prefab especifica alcance `1`, fuerza de empujón `8`, cooldown `0.5`; mantenerlos. Daño `10` añadido como parámetro provisional.

## Qué está integrado en esta copia

1. `Assets/Scripts/Character/Attack.cs`: solicita al servidor el ataque; comprueba el propietario real y el cooldown autoritativo; usa la posición/orientación de servidor, evita dañar al propio jugador y descontar varias veces por sus dos colisionadores; aplica empujón y modifica vida a través de PlayerStats.
2. `PlayerStats.cs`: conserva la NetworkVariable original de vida, clamp, actualización de UI, y respeta la referencia asignada explícitamente en prefab.
3. `CharacterMotorCC.cs`: mantiene simulación original; busca los puntos SpawnA/SpawnB reales de escena si la referencia apunta al asset; intenta elegir un punto libre; orienta el jugador según su última dirección de movimiento para que el área de ataque pueda utilizarse en ambas direcciones.
4. `NetPredictedController.cs`: conserva el diseño original basado en snapshots y ticks; evita que el host reconcilie sus propias posiciones con ACK obsoletos, no reenvía input local al propio servidor y valida el remitente de input remoto. No se ha reimplementado la predicción completa ni probado la reconciliación de empujones en conexión real.
5. `SimpleNetUI.cs`: solo consulta ConnectedClientsList en servidor; cliente muestra conexión, evitando acceder a una lista que puede ser exclusiva del servidor.
6. `Assets/Scripts/MatchTimer.cs`, `AttackButton.cs`: reloj autoritativo de segundos y adaptador de ataque para botón local.
7. `Assets/Editor/PRIA03SceneSetup.cs`: menú `PRIA03 > Fase 3 - Añadir reloj y botón de ataque`. Es explícito: no realiza cambios al importar. Crea y vincula MatchTimer de escena con NetworkObject, texto TMP del Canvas, botón y adaptador. Guarda la escena. Requiere test visual y de spawn; no repetir si ya existen los objetos.
8. `Assets/Prefab/Player_NET.prefab`: se asignó el TMP de salud de su HealthCanvas y el daño explícito 10. Se conservaron todos los GUID originales y se añadieron metadatos para archivos nuevos.

## Validación efectuada

Compilación fuera del editor de los **13 scripts runtime reales** del proyecto con csc C# 9 contra 304 referencias existentes de Unity 6000.3.8f1/NGO 2.14.0, y de la herramienta editor con sus referencias (322), ambas exit code 0. No se ejecutó el postprocesador de Netcode ni se compiló con el manifest original NGO 2.9.2. Los avisos son asignaciones de campos serializados por Inspector y campo del motor original no usado. No forman una prueba de juego ni garantizan compatibilidad entre versiones. La escena todavía es la original y el menú de fase 3 no se ha ejecutado. No existen aún capturas de Unity ni grabaciones del juego.

## Secuencia de trabajo y capturas reales para Pages

**No simular un estado anterior de la escena.** La descarga original permite empezar desde la base auténtica.

- Fase 1 — Extraer el ZIP original en el destino definitivo e importar la escena base. Conservar capturas auténticas de Unity Hub/versión, jerarquía, NetworkManager y Player_NET, puntos Spawn, Input Actions y dos instancias funcionando con la práctica original. Verificar movimiento, salto y ataque de empujón antes de aplicar cambios. Anotar posibles problemas realmente observados.
- Fase 2 — Fusionar solo archivos de `Assets/Scripts/Character/` modificados (`Attack`, `PlayerStats`, `CharacterMotorCC`, `NetPredictedController`), `SimpleNetUI` y prefab `Player_NET` desde esta copia, conservando `.meta`. Compilar. Capturar código/configuración del prefab y pruebas de vida 100→90 en host/cliente en ambos sentidos, fuera de alcance, cooldown y no doble daño.
- Fase 3 — Copiar MatchTimer.cs, AttackButton.cs, Editor/PRIA03SceneSetup.cs y sus metas. Abrir la escena SampleScene, ejecutar el menú de fase 3, comprobar el objeto con NetworkObject y referencia TMP. Capturar jerarquía, Inspector de reloj, botón, Canvas y ejecución con ambos jugadores. La escena debe guardarse antes de probar.
- Fase 4 — Probar tiempo inicial, conexión tardía (cliente entra después de 15 s), reconexión, estabilidad del contador, simulador de condiciones de red si está disponible, casos límite de daño y reinicio; guardar capturas reales o vídeo de las pruebas, sin atribuir pruebas no realizadas.
- Fase 5 — Git propio, memoria en Pages con capturas narradas por orden de ejecución y vídeo auténtico ≥30 s. Revisar rúbrica + exportación PDF final por José Carlos. No modificar la práctica PRIA02 ni guardar PDF en iCloud > Pages > Formación.

Guardar las capturas auténticas con nombres `01_...`, `02_...` en una carpeta `Documentacion/Capturas` del proyecto o en la carpeta de PRIA03 de la documentación del máster. No se crea una carpeta vacía de capturas como falsa evidencia. Capturas del editor original y de la ampliación deben pertenecer a la fase y versión reales que describan. Si se hace una imagen de demostración posterior, identificarla como tal.
