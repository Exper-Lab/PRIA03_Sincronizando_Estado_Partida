# PRIA03 — Contraste con enunciado y rúbrica

Pruebas del 25/12/2026; correspondencia actualizada con la memoria final del 29/12/2026. Fuente: enunciado oficial CIDEAD PRIA03 pp. 1–10, contenidos §4.3 y orientaciones. Memoria original de Pages: 36 páginas, cuatro tablas y 28 figuras reales, más la portada conceptual. Índice nativo enlazado y anexo de implementación en pp. 32–35. Esta matriz registra evidencia observada; no asigna una nota ni afirma que el vídeo esté entregado.

## Teoría: quince apartados contrastados

| Componente | Descripción y función | Funcionamiento | Configuración y avanzado | Ventajas y limitaciones | Aplicación |
|---|---|---|---|---|---|
| NetworkVariable | §1.1: contenedor en NetworkBehaviour, NetworkObject | Value, dirty, spawn, OnValueChanged y despawn; diferencia con RPC | Tabla 1: tipos, initialValue, lectura/escritura, serialización, CheckDirtyState, NetworkVariableUpdateTraits | Acción, cooperativo y física; tráfico, actualización y autoridad | Vida y reloj persistentes durante la sesión, entrada tardía |
| NetworkTransform | §1.2: posición, rotación y escala | Autoridad, deltas, recepción e interpolación | Tabla 2: ejes, umbrales, tick, espacio local, unreliable, cuaterniones, compresión, half-float, Slerp/Teleport | Suavidad frente a retraso, precisión/tráfico y predicción | Objetos cooperativos; no duplicar el controlador predictivo de la práctica |
| NetworkRigidbody | §1.3: autoridad física | Rigidbody/NetworkTransform, copias cinemáticas, colisiones y triggers | Tabla 3: UseRigidbodyForMotion, AutoUpdateKinematicState, AutoSetKinematicOnDespawn, propiedades de Rigidbody, tick/FixedUpdate | Cooperativo/física/acción, retraso y coste, no determinismo distribuido | Bloque compartido y evento autoritativo; CharacterController de la práctica no es Rigidbody |

Fuentes exclusivamente oficiales: temario y documentación/código instalado de NGO 2.9.2. Tabla 4 y §1.4 comparan estado lógico, espacial, físico, RPC y predicción. Se revisó que las opciones citadas existen en el paquete efectivo. No se afirma haber utilizado la skill solicitada, que no estaba disponible en las ubicaciones consultadas.

## Baremo y evidencia

| Bloque oficial (p. 9) | Máximo | Memoria / proyecto | Estado comprobado |
|---|---:|---|---|
| Teoría amplia, técnica y coherente | 2,5 | §1.1–1.4; tablas 1–4 | Quince aspectos revisados con fuentes oficiales |
| Escena completa del apartado 4.3 | 2 | §2.1, figuras 1–10; escena identificada y prefab | Configuración y ejecución real en dos procesos |
| Elementos y assets añadidos | 2 | §2.3, figuras 11–14; MatchTimer, NetworkObject, TMP, Button y adaptador | Referencias y posición verificadas; reloj sin solapamiento |
| Código y justificación | 2 | §2.2–2.3; anexo §3.1–3.4 (pp. 32–35); scripts y pruebas §2.4–2.6 | Autoridad, daño, deduplicación, cooldown, suscripciones, reloj y jugador local explicados |
| Repositorio propio enlazado | 0,5 | §2.7 y README, URL de Exper-Lab | Publicación de la versión corregida; comprobación del árbol remoto al finalizar |
| Vídeo de al menos 30 s, demostración y explicación | 1 | Requisitos §2.7 | Lo prepara el alumno; no se atribuye un vídeo final ya entregado |
| Total de la tabla | 10 | | Sin estimar calificación |

El texto de p. 10 menciona 1,5 puntos para vídeo, mientras p. 9 indica 1 y suma 10. Se conserva la discrepancia sin inventar un ajuste. Falta de profundidad/coherencia o explicación de código puede penalizar hasta un 50 %. El vídeo requiere perfil auténtico Moodle visible, escritorio/juego, sin rostro y explicación oral o escrita; se adjunta si ≤60 MB, o se enlaza si lo supera. El formato final de entrega indicado por el docente es PDF, pero no se genera en este encargo por instrucción expresa del alumno.

## Casos reales y figuras de la memoria

Las figuras remiten a `Capturas_Identificadas/manifest.json`. Figuras 1–14 están en pp. 8–17 y 19–22; §2.2 explica código en p. 18; figuras 15–28, en pp. 23–30.

| ID | Acción | Observado | Figuras |
|---|---|---|---|
| P01 | Host y Client en dos procesos | Dos jugadores, vida 100; propietario local independiente | 8, 17 |
| P02 | D/A y Espacio en ambas Game views | Host x −6→−3,50, y 1,08→2,32; cliente x 6→3,70, y 1,08→2,37 | 9–10 |
| P03 | Ataque Host→Client | Ensayo instrumentado 100→90 y empujón; después botón del host 90→80 | 18, 20 |
| P04 | Botón del cliente→Host | Host 100→90 y empujón; ambas vistas 90/90, muestra a 46 s | 19 |
| P05 | Ataque a 5 m | Vida 80→80; sin daño | 22 |
| P06 | Veinte RequestAttack en un frame | Un impacto: 80→70 bajo latencia; prueba del filtro local, no evasión maliciosa | 18, 23 |
| P07 | Doce intentos a intervalos de 0,75 s | Vida llega a 0 y permanece en 0 con intentos adicionales | 24, 27 y registros |
| P08 | Inicio Host y progreso | El reloj avanza desde el inicio de sesión; el cliente representa el estado replicado | 16–17 |
| P09 | Conexión tardía | Ambas muestras en 8 s, captura posterior en 00:09 en ambos | 17 |
| P10 | Desconectar/reconectar cliente | Nuevo propietario 2 con vida 100, Host conserva 90, reloj 118 s | 25–26 |
| P11 | Simulador 150 ms ±30, pérdida 2 % | Disponible/conectado en ambos; estado de daño converge, no se exige simultaneidad instantánea | 21–24 |
| P12 | Detener Play y nueva sesión | Vida 100 y contador nuevo; muestras finales 40 s en ambos; logs sin errores de ejecución buscados | 28 |

## Relación con RA2 a–g

- a, f: NetworkObjects de jugador y reloj; NetworkManager, transporte y prefab, figuras 2, 4–6, 11.
- b, d: Attack/PlayerStats/MatchTimer, RPC, NetworkVariables y permisos; §2.2–2.3 y pruebas.
- c: teoría NetworkTransform y sincronización espacial del controlador predictivo del apartado 4.3; figuras 6 y 9–10. No se añade un componente competidor a la misma cápsula.
- e: escena identificada, Build Settings, objetos de escena y puntos Spawn; escena y CharacterMotorCC, con jerarquía visible en figuras 1–3 y reloj en figura 11. La figura 3 repite el encuadre de la 2 y no acredita una inspección independiente de Spawn; esta limitación se indica también en Pages.
- g: condiciones de conexión degradada y análisis de retardo, jitter/pérdida; figuras 21–24. Son dos procesos del mismo Mac, no dos dispositivos o redes físicas.

Sin páginas vacías en la auditoría de contenido de Pages; cada figura comparte página con su imagen y explicación. La identificación se verifica en las 28 capturas mediante OCR y revisión de la barra del editor. Las figuras 2 y 3 comparten la misma imagen, tal como declara la memoria final. La portada es una ilustración conceptual, no una prueba. Véase `06_Correspondencia_memoria_final.json` para la paginación completa, las huellas y el anexo de código. El archivo original de Pages permanece en iCloud y no se publica una memoria duplicada.
