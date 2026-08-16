1. BreathingGuide.cs (El Animador)
Ubicación: Se asigna individualmente a cada modelo 3D de las Manos Guía (Izquierda y Derecha).

Función Principal:
Controla la coreografía de movimiento autónomo de las guías sin depender de animaciones tradicionales, utilizando matemáticas (interpolación Lerp y Slerp) a través de Corrutinas.

Características Clave:

Movimiento Secuencial: Ejecuta el ciclo exacto de: Subir -> Girar Palma Abajo -> Bajar -> Girar Palma Arriba.

Tiempos Configurables: Permite ajustar desde el Inspector cuánto tarda en moverse (moveDuration) y cuánto tarda en rotar la muñeca (rotateDuration).

Pausa Externa (isActive): Tiene un "interruptor" para congelar su movimiento. Este interruptor es controlado por el TreeGrowthManager para pausar la coreografía durante los descansos o preparaciones.

2. FollowValidator.cs (El Sensor Físico)
Ubicación: Se asigna a las Manos Guía, junto a BreathingGuide. Requiere un componente BoxCollider (marcado como Is Trigger) y un Rigidbody (Kinematic).

Función Principal:
Actúa como un "sensor tonto". No procesa la lógica del juego, simplemente vigila un área invisible y emite un veredicto: ¿Lo está haciendo bien el jugador? (True/False).

Características Clave:

Detección de Etiquetas: Filtra qué mano entra al trigger mediante la variable handTagToDetect (ej. PlayerLeftHand o PlayerRightHand), evitando que el usuario haga trampa cruzando los brazos.

Validación de Postura: No solo detecta la posición, sino que usa Quaternion.Angle para medir la diferencia de rotación entre la guía y la mano real. Si la diferencia es menor al margen permitido (maxAngleDifference, usualmente 35°-45°), la variable pública isCorrect se vuelve verdadera.

3. TreeGrowthManager.cs (El Cerebro)
Ubicación: Se asigna a un objeto vacío y central en la escena (Ej. TreeManager).

Función Principal:
Es la Máquina de Estados (State Machine) que dirige toda la experiencia. Lee la información de los sensores (FollowValidator), controla a los actores (BreathingGuide), gestiona el progreso visual del entorno (el árbol) y actualiza la UI de depuración.

Estados del Juego:

InitialCooldown: Tiempo de espera antes de arrancar (las guías están congeladas).

Playing: Evaluando al jugador. Si ambos sensores dicen True, el tiempo avanza.

PhaseBreak: Tiempo de descanso tras superar una fase (las guías se congelan).

Completed: Experiencia finalizada (el árbol alcanzó su escala máxima).

Mecánicas Internas:

Crecimiento Visual: Usa Vector3.Lerp para escalar el cilindro/árbol progresivamente entre un tamaño inicial y un tamaño final según la fase actual.

Sistema de Perdón (Grace Period): Si el jugador pierde la postura, el código le otorga un tiempo de gracia (ej. 1 segundo) antes de penalizarlo.

Penalización (Retroceso): Si el tiempo de gracia se agota, el jugador pierde el progreso de esa fase actual y el árbol se "encoge" visualmente hasta el tamaño base de la fase, reproduciendo un sonido de fallo.

Flujo de Conexión en Unity:
Para que el sistema funcione, las piezas deben conectarse desde el Inspector en Unity:

El TreeGrowthManager necesita saber quiénes son los sensores, por lo que las Manos Guía se arrastran a los campos Left Hand Sensor y Right Hand Sensor.

El TreeGrowthManager necesita poder pausar las manos, por lo que las Manos Guía se arrastran a los campos Left Guide y Right Guide.

Las Manos Reales del jugador (Oculus) deben tener Colliders y los Tags exactos (PlayerLeftHand, PlayerRightHand) definidos en los Validators.