# PRIA03 — control de rúbrica y pruebas (separado de la memoria)

Unidad 3 – Sincronizando el estado de la partida. RA2: verifica la ejecución de motores de videojuegos comprobando parámetros de programación en red. Evaluación del enunciado pp. 9–10; criterios RA2 a–g en p. 1. Estado de integración preliminar: base descargada, archivos fuente ampliados en copia aislada y compilación C# comprobada fuera de Unity; no listo para entregar. No se calcula nota porque faltan las evidencias del proyecto final.

| Requisito | RA2/criterio | Evidencia actual o prevista | Estado |
|---|---|---|---|
| NetworkVariable: descripción, funcionamiento, configuración/avanzado, ventajas/limitaciones en varios géneros y caso práctico | RA2 a,b,d,f · teoría | Borrador §1.1 + fuentes oficiales locales de NGO y temario | Redactado, pendiente revisión final |
| NetworkTransform: los cinco aspectos | RA2 a,c,e,f · teoría | Borrador §1.2 y comparación §1.4 | Redactado, pendiente revisión final |
| NetworkRigidbody: los cinco aspectos | RA2 a,b,c,f,g · teoría | Borrador §1.3 y comparación §1.4 | Redactado, pendiente revisión final |
| Proyecto 3D del apartado 4.3: Suelo/SpawnA/SpawnB y tag Spawn, manager, Canvas, EventSystem, prefab Player_NET, mapas, motor/anticipación | RA2 a,b,c,e,f · escena | ZIP auténtico descargado y comprobado; Unity 6000.3.5f2, escena y prefab inventariados | Pendiente importación y ejecución |
| Vida encima de cada jugador, estado inicial 100 | RA2 a,b,d,f · assets y código | PlayerStats integrado en copia y TMP enlazado en prefab; Inspector y dos instancias | Compilación aislada; prueba pendiente |
| Empujón al atacar y descenso de vida | RA2 b,d · código | Attack y PlayerStats integrados en copia; casos P03–P07 | Compilación aislada; prueba pendiente |
| Botón y/o acción de ataque, explicar configuración y funcionalidad | RA2 b,f · assets y código | AttackButton y herramienta de escena preparados + OnAttack; capturas de Canvas e Input Actions | Pendiente de ejecutar herramienta; prueba pendiente |
| MatchTimer de escena y TMP en Canvas | RA2 a,d,e,f · assets | MatchTimer y herramienta de escena preparados; objeto y referencia TMP por crear | Compilación aislada; escena pendiente |
| Segundos comunes, autoridad servidor y entrada tardía | RA2 b,d,g · código | MatchTimer; casos P08–P11 | Compilación aislada; prueba pendiente |
| Paso a paso con capturas reales y justificación de código | RA2 b,f,g · memoria | Borrador §2; insertar evidencias de las fases | Parcial |
| Repositorio Git propio enlazado | Requisito explícito p. 8 | URL y commit, verificar acceso | Pendiente |
| Vídeo ≥30 s, demostración, perfil Moodle visible, sin rostro, explicación | Requisito p. 8 y rúbrica | Grabación auténtica P01–P12, sin inventar resultados | Pendiente |
| Formato/nombre PDF | Requisito p. 8 | Cepero_Gonzalez_JoseCarlos_PRIA03_Tarea.pdf, revisión final | Pendiente |

## Baremo oficial (no estimación de nota)

| Bloque | Máximo de la tabla de rúbrica | Cómo aspirar al máximo |
|---|---:|---|
| Teoría amplia y técnica basada en documentación oficial | 2,5 | Tres mecanismos y cinco aspectos de cada uno, diferencias y limitaciones justificadas. |
| Escena de partida completa | 2 | Partir del apartado 4.3, mostrar escena, prefab, manager, input y predicción en funcionamiento. |
| Elementos y assets añadidos | 2 | Mostrar vida, botón, MatchTimer y texto con referencias verificadas. |
| Código y justificación | 2 | Explicar RPC, autoridad, daño, deduplicación, control de cooldown, valor inicial, suscripciones y reloj común. |
| Repositorio | 0,5 | Enlace propio, versión final y acceso comprobado. |
| Vídeo | 1 | ≥30 segundos, muestra funcionalidad y explicación. |
| **Total** | **10** | |

El texto de la página 10 menciona hasta 1,5 puntos para el vídeo, mientras la tabla de la página 9 lo limita a 1 y suma 10. No hay que inventar un ajuste de puntuación: usar la tabla como referencia de planificación y confirmar con el docente si fuera necesario. La página 10 advierte penalizaciones de hasta 50 % por falta de explicación o duración inferior a 30 s; la página 9 advierte hasta 50 % por falta de justificación de código y falta de profundidad/coherencia teórica.

## Casos de prueba pendientes

Registrar fecha, versión Unity/NGO, conexión, condiciones, resultado observado, capturas y minuto de vídeo. Nunca marcar «superado» por disponer solo de código.

| ID | Condición y acción | Resultado esperado | Observado / evidencia |
|---|---|---|---|
| P01 | Arrancar Host y después Client en dos instancias | Dos jugadores y spawn válido; cada uno controla solo su personaje | Pendiente |
| P02 | Mover y saltar en ambas instancias; cambiar de dirección | Movimiento local anticipado, posición coherente y proxies interpolados | Pendiente |
| P03 | En rango y orientación adecuada, host ataca al cliente (vida inicial 100) | Empujón visible y cliente 90 en ambas vistas; host 100 | Pendiente |
| P04 | Cliente ataca al host | Empujón y descenso de 10 de la vida del host en ambas vistas | Pendiente |
| P05 | Atacar fuera del alcance | No se modifica la vida de ningún personaje | Pendiente |
| P06 | Disparar repetidamente más rápido que 0,5 s | No se aceptan impactos antes del cooldown; un impacto no aplica doble daño por colisionadores duplicados | Pendiente |
| P07 | Repetir impactos válidos hasta alcanzar 0 y uno adicional | La vida no baja de 0 ni del máximo establecido al reiniciar | Pendiente |
| P08 | Abrir host y observar contador durante 10 s | Reloj progresa desde 0 sin deriva acumulada; cliente refleja valor de red | Pendiente |
| P09 | Conectar cliente después de 15 s o más de partida | El cliente muestra el valor actual del host, no 0; comprobar convergencia alrededor del tick | Pendiente |
| P10 | Desconectar cliente y reconectar mientras host sigue conectado | Reloj continúa; estado actual del objeto del host se replica, sin afirmar persistencia del jugador recreado | Pendiente |
| P11 | Simular latencia/jitter/pérdida (si el paquete está disponible) o probar LAN/Wi-Fi en dispositivos; repetir P03–P09 | No hay divergencia persistente de vida/tiempo; describir latencia visible y correcciones sin prometer igualdad instantánea | Pendiente |
| P12 | Detener y empezar una nueva sesión de host; iniciar de nuevo cliente | Reloj reiniciado y jugador nuevo con vida inicial; sin suscripciones duplicadas ni errores | Pendiente |
