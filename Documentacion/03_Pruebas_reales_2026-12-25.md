# Registro real de pruebas — 25/12/2026

Unity 6000.3.8f1; NGO 2.9.2; Multiplayer Play Mode 2.0.1, editor principal + Player 2. Loopback local. No prueba de LAN ni de latencia simulada.

## Observado

- Conexión Host y cliente: dos jugadores, máximo 2/2.
- Vida inicial: 100 en ambos jugadores y vistas.
- Entrada tardía: reloj común 00:26 en las dos vistas.
- Movimiento y salto del Host y cliente con D/A y Espacio; capturas 06 y 07.
- Ataque del Host: cliente 100→90, empujón. Ataques del cliente: Host 100→90→80. Registros coincidentes en ambas instancias.
- Cierre intencionado del proceso cliente: MPPM avisa de cierre inesperado; reinicio durante Play sin cámara. Incidencia documentada, no prueba superada de reconexión.
- Corrección SimpleNetUI: botón Cliente cambia a Desconectar; Shutdown y restauración de botones. Recompilación y ciclo limpio de Player 2 fuera de Play.
- Nueva sesión: vida 100, reloj nuevo (captura cliente 00:02).
- Desconexión/reconexión mediante UI: cliente reconectado y reloj actual 00:37. Capturas 15–17.
- Registros: no error CS ni Exception localizados; aviso CS0414 original _jumpPressed sin uso y mensaje de licencias sobre token. No describir como ausencia absoluta de avisos.

## Evidencias

Capturas auténticas cronológicas en Capturas/. Sin cursor: screencapture -x sin opción -C. La memoria original de Pages incorpora las nuevas figuras, captions y explicación del cambio de UI. No PDF ni copia de memoria.

## Pendiente antes de entrega

- Pruebas aisladas de fuera de alcance, cooldown, deduplicación y vida mínima; condiciones de red distintas.
- Auditoría completa de teoría (5 aspectos × 3 componentes), fuentes oficiales y relación con NGO 2.9.2.
- Capturas específicas de Inspector de componentes, Input Actions y spawn que no estén ya en la memoria. No recrear fases anteriores como originales.
- Repositorio Git propio y URL/commit final accesible; .gitignore ya excluye Library, Temp, Logs y builds. No existe .git actualmente.
- Vídeo real ≥30 s, perfil Moodle visible y sin rostro, con explicación. Adjuntar si ≤60 MB; enlace si excede. No sustituir por capturas sin permiso docente.
- Revisión final de legibilidad y paginación de todas las figuras de Pages. No exportar PDF salvo nueva instrucción.
