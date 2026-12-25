# Casos límite, latencia y entrega — versión corregida

## Método

Dos procesos Unity 6000.3.8f1/NGO 2.9.2 mediante MPPM. Entrada manual para movimiento/salto y botones. Banco de pruebas explícito solo de editor para distancias conocidas, ráfagas y límite de vida: usa los objetos reales y RequestAttack/RPC/NetworkVariables; no cambia reglas de vida ni fabrica resultados. El posicionamiento instrumental se declara en Pages. No es una prueba de evasión del control local ni de dos dispositivos físicos.

## Resultados de la secuencia identificada

- Simulador real de Multiplayer Tools: 150 ms de retardo configurado, jitter ±30 ms y pérdida 2 %, disponible/conectado en ambos procesos; no se presenta como RTT medido de Internet.
- Fuera de alcance, 5 m: vida 80→80.
- Veinte RequestAttack en un frame: vida 80→70. Prueba del cooldown local y daño único; la validación del cooldown servidor se revisa además en código, sin atribuir un ensayo de evasión.
- Doce intentos a intervalos de 0,75 s: vida llega a 0 y los posteriores conservan 0.
- El empujón continuado expulsa a los personajes del suelo; no existe respawn automático en la base. Se documenta y se reinicia la sesión.
- Reconexión: nuevo propietario 2 y vida 100 para el cliente; el Host conserva 90 y ambos muestran 118 s en las muestras.
- Nueva sesión: vida 100 en ambos; reloj nuevo y muestras finales coincidentes a 40 s.

Figuras 21–28 y registros de `Capturas_Identificadas/`. Los resultados antiguos 100→100, 100→90 y 130 s pertenecen a los logs previos de `Pruebas/`; no se mezclan con esta nueva secuencia. Las antiguas tomas 23/24 no acreditaron salto bajo latencia y no están en las 28 figuras actuales.

## Teoría y rúbrica

Quince aspectos (cinco por cada componente) contrastados con enunciado, orientaciones, temario y paquete oficial local NGO 2.9.2. Opciones avanzadas verificadas en tablas nativas de Pages: NetworkVariableUpdateTraits, ejes/umbrales/interpolación/cuaterniones y AutoUpdateKinematicState/AutoSetKinematicOnDespawn, entre otras. La matriz 01 relaciona los seis bloques de puntuación y RA2 a–g con secciones y figuras.

## Entrega externa

Repositorio propio: https://github.com/Exper-Lab/PRIA03_Sincronizando_Estado_Partida . Publicación autorizada y efectuada mediante la sesión autenticada del navegador integrado; la CLI no disponía de credencial utilizable. Se contrasta el árbol remoto con el local después de publicar. No se copia ni modifica PRIA02 ni el original del profesor.

El vídeo final lo grabará José Carlos: ≥30 s, escritorio/juego y perfil Moodle auténtico visible, sin rostro, con explicación oral o escrita. Adjuntar si ≤60 MB; enlace accesible si supera el tamaño. La toma técnica existente sin perfil Moodle no se considera final. No se añade música. No se genera PDF ni se duplica la memoria original de Pages.
