# Casos límite y red adversa — 25/12/2026

## Método

Dos procesos reales Unity 6000.3.8f1, NGO 2.9.2, MPPM. Banco de pruebas explícito solo de editor; no sustituye las pruebas manuales anteriores. Usa PlayerStats/Attack reales, RPC y NetworkVariables. Coloca al Host mediante Teleport a distancias conocidas; no fabrica entradas ni resultados. No altera los parámetros de daño, alcance o cooldown.

## Resultados observados

- Network Simulator: retardo 150 ms, jitter ±30 ms, pérdida 2%, disponible y conectado en ambos procesos. No es una medición de RTT ni prueba de Internet real.
- Fuera de alcance: 5 m, vida 100→100.
- 20 solicitudes en un frame: 100→90, un impacto aceptado. Verifica bloqueo local y daño único con colliders; la validación del cooldown servidor está además en el código. No se afirma un ensayo de evasión del control local.
- 12 solicitudes posteriores espaciadas 0,75 s: desde 90 hasta 0; tres impactos extra conservan 0.
- Ambas instancias coinciden en vida 0 y reloj 130 s tras propagación.
- Nueva sesión de red adversa: vida cliente 90 y reloj 47 s en ambos procesos; posteriores muestras 133 s y posiciones convergentes. La diferencia inicial de un segundo es compatible con retraso de entrega; no se exige igualdad instantánea alrededor del cambio de entero.
- El empujón continuado expulsó a los personajes del suelo y siguieron cayendo. La base no implementa respawn al caer. Se documenta y se reinicia la sesión; no se reconstruye una captura con jugadores que ya no están en cámara.
- Los intentos 23/24 no acreditan salto bajo latencia: el cliente estaba desconectado en esas repeticiones. No se utilizan como prueba superada. El movimiento/salto manual validado pertenece a las figuras anteriores.

## Teoría

Revisados cinco aspectos de NetworkVariable, NetworkTransform y NetworkRigidbody contra enunciado, orientaciones completas, temario y paquete oficial local NGO 2.9.2. Añadido NetworkVariableUpdateTraits. Comprobados AutoUpdateKinematicState y AutoSetKinematicOnDespawn y sincronización física en el código instalado. Pages conserva las tablas y añade auditoría y resultados, sin exportar PDF.

## Entrega externa

Identidad Git recuperada: Exper-Lab. Repositorio local inicializado y commit creado. Sin remoto publicado ni URL verificada: comprobación de credencial del Llavero rechazada por revisión automática; autorización específica solicitada. No se ha intentado eludir ese rechazo.

Toma técnica auténtica: Video/PRIA03_toma_tecnica_sin_perfil_Moodle.mov, duración ISO-BMFF verificada 40,0 s; 14.210.173 bytes (<60 MB). No contiene perfil Moodle y no se presenta como vídeo final completo. No audio ni música añadidos. Debe grabarse la toma final con el perfil auténtico visible. Se ha solicitado al usuario abrirlo en iab porque el helper de control sigue fallando. No se utiliza navegador externo.
