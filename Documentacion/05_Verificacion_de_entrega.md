# Verificación de correspondencia — PRIA03 corregida

## Documentos y proyecto contrastados

Memoria original `Cepero_Gonzalez_JoseCarlos_PRIA03_Tarea.pages`, en iCloud > Pages > Formación: 31 páginas, cuatro tablas nativas y 28 imágenes en el flujo del texto, sin cuadros de texto flotantes. Se corrigió también el índice para eliminar entradas antiguas duplicadas. No se crea una memoria duplicada ni se exporta PDF.

Proyecto Unity 6000.3.8f1 LTS. Escena activa y Build Settings: `Assets/Scenes/Cepero_Gonzalez_JoseCarlos.unity`, GUID conservado. Existe exactamente un MatchTimer, un MatchTimerText y un AttackButton. No se mantiene SampleScene como escena de entrega. Packages fija las versiones usadas en las pruebas.

## Correspondencia de memoria, código y evidencia

- Teoría: tres componentes por cinco aspectos, con cuatro tablas y fuentes oficiales. Parámetros cotejados con el código de NGO 2.9.2 instalado.
- Base §2.1: figuras 1–10 y componentes/configuración del proyecto docente del apartado 4.3.
- Código §2.2–2.3: PlayerStats, Attack, MatchTimer, AttackButton y ajustes de integración; autoridad y límites explicados.
- Assets §2.3: figuras 11–14; referencias de TMP/NetworkObject y creación explícita del botón con listener runtime.
- Funcionamiento §2.4–2.6: figuras 15–28, dos procesos Unity, registros auténticos de movimiento/salto, daño y empujón en ambos sentidos, reloj, entrada tardía, red degradada, límites y reconexión/reinicio.
- Evidencia: los nombres de archivo de las 28 figuras de Pages coinciden con `Capturas_Identificadas/manifest.json`; se verifican SHA-256, orden cronológico e identificación mediante OCR. Todas comparten página con su imagen y explicación en la auditoría de Pages.
- Repositorio §2.7: https://github.com/Exper-Lab/PRIA03_Sincronizando_Estado_Partida . Se publica la versión corregida y se compara por rutas, contenido y modos Git con el árbol local después de cada carga. `.gitignore` excluye cachés, builds, archivos de IDE/sistema y vídeo.

## Límites declarados y entrega del alumno

La herramienta de pruebas se declara como instrumentación de editor; no se atribuye a entrada de teclado. La prueba de veinte solicitudes comprueba el filtro local, no una evasión de ese control. La latencia es simulada en dos procesos del mismo Mac y no mide RTT de Internet. Al caer fuera de la plataforma no hay respawn automático; la reconexión crea un jugador nuevo, sin persistencia de vida del anterior. Estas limitaciones coinciden con Pages.

El alumno realizará el vídeo final. Requisitos oficiales: ≥30 s, demostración y explicación, perfil Moodle auténtico visible y sin rostro; adjuntar si ≤60 MB o enlazar si excede. La toma técnica existente sin perfil no se considera entrega final. El enunciado exige PDF en la entrega al docente, pero no se genera en este encargo por instrucción expresa.

La rúbrica se relaciona con la evidencia en `01_Matriz_Rubrica_y_Pruebas.md`. No se atribuye una calificación ni se declara entregado el vídeo del alumno. La publicación puede tener un hash de commit diferente del historial local al utilizar commits de carga web; la comprobación compara los árboles completos de archivos, no solo el nombre del último commit.
