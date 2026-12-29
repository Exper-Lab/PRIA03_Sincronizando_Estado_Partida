# PRIA03 — Estado de la versión corregida

José Carlos Cepero González · CIDEAD · Pruebas: 25/12/2026 · Revisión documental: 29/12/2026.

Proyecto activo: `/Volumes/Desarrollo/UnityDev/PRIA03/PRIA03`. Unity **6000.3.8f1 LTS**; NGO **2.9.2**, Multiplayer Play Mode **2.0.1**, Multiplayer Tools **2.2.8**, Input System **1.18.0**, Unity Transport **2.6.0**. Las versiones efectivas están fijadas en Packages y ProjectVersion.txt.

## Escena y procedencia

Abrir `Assets/Scenes/Cepero_Gonzalez_JoseCarlos.unity`. Es la escena de la base docente del apartado 4.3, renombrada con el nombre del alumno, conservando el GUID `99c9720ab356a0642a771bea13969a05`. Build Settings usa esa ruta. No se modifica PRIA02 ni el proyecto original del profesor. El ejercicio sigue el apartado 4.3 de PRIA03; no exige reutilizar la entrega de PRIA02.

Base: https://github.com/Developodo/PRIA03-NetworkGameObject-Prediction . ZIP original comprobado, SHA-256 `c52aa2afea396eb36e863e0f673b08f5e029cef2af5c8a5cb337609f834922a4`. Se mantiene la atribución y las licencias de los assets.

## Funcionalidad integrada y comprobada

- PlayerStats: vida inicial 100, permisos Everyone/Server, límite 0–100 y actualización del TMP en cada instancia.
- Attack: intención del propietario, RPC, validación de remitente y cooldown servidor, área de impacto autoritativa, deduplicación, empujón y daño 10.
- MatchTimer: objeto de escena con NetworkObject, cálculo exclusivo del servidor y NetworkVariable de segundos. Refresca el estado actual al conectar tarde.
- Canvas: texto del reloj debajo de Cliente/Desconectar; botón ATACAR resuelto al jugador local y deshabilitado sin sesión.
- SimpleNetUI: conexión y desconexión limpia; el jugador recreado al reconectar comienza con vida 100, mientras el reloj de la sesión continúa.
- Controlador de movimiento: arquitectura predictiva de la unidad, con ajustes de validación y reconciliación descritos en la memoria. No se superpone otro sincronizador de Transform.

## Secuencia de evidencias

La memoria original de Pages tiene 36 páginas, cuatro tablas nativas y 28 figuras con capturas identificadas, más una ilustración conceptual de portada diferenciada de las evidencias. El índice nativo enlaza 19 apartados; §3.1–3.4 muestra y justifica el código verificado. La correspondencia por página y las huellas de código e imágenes se registran en `06_Correspondencia_memoria_final.json`. No se duplica ni se exporta a PDF. `Capturas_Identificadas/manifest.json` enumera las 28 imágenes por orden real con fecha y SHA-256. Todas muestran `Cepero_Gonzalez_JoseCarlos`, sin cursor.

La nueva secuencia retiró únicamente reloj y botón, revisó/probó la base y los incorporó de nuevo mediante la herramienta explícita del editor. Los scripts de vida/ataque ya existían al comenzar esa revisión. No se atribuye a las capturas una importación o creación histórica que no muestran. `Capturas/` y los registros previos son material histórico fuera de las 28 figuras de la memoria actual; las tomas descartadas están identificadas.

## Validación y alcance

Pruebas reales en editor principal y Player 2, dos procesos en el mismo Mac: movimiento/salto de ambos, conexión, ataques por los dos botones, daño y empujón, reloj y entrada tardía, reconexión, límite cero, alcance, cooldown local, latencia simulada y reinicio. Véanse 01_Matriz_Rubrica_y_Pruebas.md, 03_Pruebas_reales_2026-12-25.md y 04_Casos_limite_latencia_y_entrega.md.

La compilación real se verificó en Unity con NGO 2.9.2. La antigua comprobación aislada con referencias NGO 2.14 era preliminar y no se utiliza como prueba de esta versión. Los empujones pueden expulsar al jugador de la plataforma; la base no incluye respawn automático. No se afirma una prueba entre redes físicas diferentes.

Repositorio: https://github.com/Exper-Lab/PRIA03_Sincronizando_Estado_Partida . El vídeo final lo prepara el alumno, con los requisitos oficiales. No se considera final la toma técnica sin perfil Moodle.
