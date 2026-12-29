# Verificación de correspondencia — PRIA03 corregida

## Documentos y proyecto contrastados

Memoria original `Cepero_Gonzalez_JoseCarlos_PRIA03_Tarea.pages`, en iCloud > Pages > Formación: 36 páginas, cuatro tablas nativas y 28 figuras reales en el flujo del texto, más una ilustración conceptual de portada. La revisión del 29/12/2026 adapta la maquetación al modelo DGPyP02. La portada y los títulos utilizan Publico Headline, el cuerpo utiliza Charter de 10,5 puntos y los pies de figura utilizan Avenir Next en cursiva de 8 puntos. Cada figura incluye la hora local de la captura. La guía conserva el índice automático de Pages. El índice nativo enlaza 19 destinos y tiene numeración alineada. No hay páginas vacías; las imágenes de cada figura y sus explicaciones comparten página.

Proyecto Unity 6000.3.8f1 LTS. Escena activa y Build Settings: `Assets/Scenes/Cepero_Gonzalez_JoseCarlos.unity`, GUID conservado. Existe exactamente un MatchTimer, un MatchTimerText y un AttackButton. No se mantiene SampleScene como escena de entrega. Packages fija las versiones usadas en las pruebas.

## Correspondencia de memoria, código y evidencia

- Teoría: tres componentes por cinco aspectos, con cuatro tablas y fuentes oficiales. Parámetros cotejados con el código de NGO 2.9.2 instalado.
- Base §2.1: figuras 1–10 y componentes/configuración del proyecto docente del apartado 4.3.
- Código §2.2–2.3 y anexo §3.1–3.4, pp. 32–35: PlayerStats, Attack, MatchTimer, AttackButton y ajustes de integración; autoridad y límites explicados. Se contrastan los fragmentos con los scripts efectivos; MatchTimer y AttackButton se muestran completos sin comentarios.
- Assets §2.3: figuras 11–14; referencias de TMP/NetworkObject y creación explícita del botón con listener runtime.
- Funcionamiento §2.4–2.6: figuras 15–28, dos procesos Unity, registros auténticos de movimiento/salto, daño y empujón en ambos sentidos, reloj, entrada tardía, red degradada, límites y reconexión/reinicio.
- Evidencia: los nombres de archivo de las 28 figuras de Pages coinciden con `Capturas_Identificadas/manifest.json`; se verifican SHA-256, orden cronológico e identificación mediante OCR. Todas comparten página con su imagen y explicación en la auditoría de Pages. La figura 3 repite la imagen de la figura 2; Pages y esta documentación lo declaran expresamente y no la presentan como una inspección independiente de Spawn.
- Repositorio §2.7: https://github.com/Exper-Lab/PRIA03_Sincronizando_Estado_Partida . Se publica la versión corregida y se compara por rutas, contenido y modos Git con el árbol local después de cada carga. `.gitignore` excluye cachés, builds, archivos de IDE/sistema y vídeo.

## Límites declarados y entrega del alumno

La herramienta de pruebas se declara como instrumentación de editor; no se atribuye a entrada de teclado. La prueba de veinte solicitudes comprueba el filtro local, no una evasión de ese control. La latencia es simulada en dos procesos del mismo Mac y no mide RTT de Internet. Al caer fuera de la plataforma no hay respawn automático; la reconexión crea un jugador nuevo, sin persistencia de vida del anterior. Estas limitaciones coinciden con Pages.

El alumno realizará el vídeo final. Requisitos oficiales: ≥30 s, demostración y explicación, perfil Moodle auténtico visible y sin rostro; adjuntar si ≤60 MB o enlazar si excede. La toma técnica existente sin perfil no se considera entrega final. El enunciado exige PDF en la entrega al docente, pero no se genera en este encargo por instrucción expresa.

La rúbrica se relaciona con la evidencia en `01_Matriz_Rubrica_y_Pruebas.md`. No se atribuye una calificación ni se declara entregado el vídeo del alumno. La publicación puede tener un hash de commit diferente del historial local al utilizar commits de carga web; la comprobación compara los árboles completos de archivos, no solo el nombre del último commit.

## Revisión final del 29/12/2026

`06_Correspondencia_memoria_final.json` registra las 36 páginas, 28 figuras, las huellas de sus PNG originales, la ilustración conceptual y los scripts que sustentan el anexo. La memoria original permanece en iCloud y no se incorpora al repositorio una copia de Pages, un PDF ni un vídeo. El alumno prepara esos dos últimos entregables.

La referencia funcional de la memoria, commit `f784c74`, corresponde al código y capturas verificados el 25/12/2026. Esta actualización conserva esos scripts y PNG. Incluye la serialización actual de la escena: selección del estilo TMP `Normal` (hash coincidente con Default Style Sheet, sin etiquetas de apertura/cierre) y renumeración interna del preset del simulador, que sigue siendo `None`. No cambia reglas, valores de red, posiciones del reloj/botón ni versiones de paquetes; no se presenta la revisión editorial como una nueva prueba multijugador.

La verificación de publicación contrasta rutas, contenido y modos del árbol Git remoto completo con el árbol preparado localmente. Las diferencias de historial producidas por una carga web no se confunden con diferencias de archivos.
