# Memoria breve del diseño de audio

## Propósito y enfoque

El audio de **SSS** combina dos objetivos: hacer comprensibles las acciones principales del partido y dar al campo una identidad ambiental. Los sonidos breves del balón y del silbato responden a sucesos concretos; el público y los emisores ambientales construyen una capa de fondo más continua. FMOD Studio contiene los eventos y sus instrumentos, mientras que los scripts de Unity deciden cuándo iniciar algunos de ellos y actualizan parámetros de estado.

La implementación mezcla eventos ya conectados al juego, emisores configurados directamente en la escena y algunas funciones de audio que siguen siendo prototipos. Conviene distinguir estas categorías: que un evento exista en FMOD no significa necesariamente que se reproduzca durante una partida.

## Sonidos reactivos del partido

### Inicio y reinicio: `StartRoundSFX`

`FootballMatch` lanza este evento al colocar las entidades en sus posiciones iniciales: al comenzar, después del tiempo de espera de un gol y al reiniciar el partido. El evento reúne variaciones de silbato y se adjunta al árbitro cuando hay uno disponible. Su función es señalar con claridad el comienzo de la siguiente jugada, y no confundirlo con los impactos del balón.

### Gol: `GoalSFX`

Cuando el balón entra en una portería, `FootballMatch.ScoreGoal` actualiza el marcador y reproduce `GoalSFX` como evento puntual. El evento combina comentarios de fútbol con clips de celebración para dar más peso emocional al gol. Se reproduce en la posición del listener FMOD, no en la del árbitro, de modo que no parezca que la voz sale de una figura concreta en el campo. El sistema también actualiza el estado simulado de la excitación del público, aunque la llamada de celebración del mock todavía no acciona un evento FMOD específico.

**Nota técnica:** los comentarios y las celebraciones originales duran aproximadamente entre cuatro y siete segundos, pero el MultiSound de `GoalSFX` figura en los metadatos con una longitud de dos segundos. Si el evento queda limitado por esa región, puede terminar antes de que acaben los clips; conviene revisar y ampliar la región en FMOD Studio.

### Patada: `Ball/Kick`

Cuando un jugador logra patear el balón, `PlayerController2D` crea este evento y lo vincula espacialmente al jugador que realiza la acción. El juego calcula la carga de la patada y la usa para determinar la altura objetivo del balón; actualmente el evento se reproduce con volumen fijo, así que la intensidad de la carga no se refleja todavía en su volumen. La llamada genérica `PlayBallKick` del mock es una interfaz prevista para integración futura, no la que produce este sonido.

### Vuelo: `Ball/BallFly`

`BallFmodAudio` mantiene el evento de vuelo activo mientras el valor absoluto de la velocidad vertical simulada supera el umbral configurable `minYSpeedToFly` (por defecto, 0,5). Al descender por debajo del umbral, detiene el evento. De esta forma el siseo o ruido de aire acompaña el trayecto elevado, tanto al subir como al bajar, en vez de sonar como un efecto único al patear. La instancia se adjunta al balón para que su posición siga el movimiento.

### Caída e impactos: `Ball/BallFall`

El evento `BallFall` se usa para los golpes del balón contra el suelo y contra las paredes. La caída al suelo se detecta en la simulación vertical; la colisión con una pared también aporta una dirección para orientar espacialmente el impacto. El volumen tiene un mínimo del 60 % y aumenta linealmente hasta el 100 % según la velocidad de impacto, que alcanza el máximo configurado al llegar a 10. Esto evita que los golpes habituales resulten casi inaudibles sin hacer que todos suenen igual de fuertes.

Los impactos contra jugadores sí se notifican al mock, pero no se convierten en este evento FMOD. Tampoco hay todavía un sonido real de rodadura: `PlayBallRoll` solo actualiza estado de prueba.

### Rodadura y roce: `Ball/BallRustling`

El roce se mantiene como evento continuo y se pausa si el balón está en el aire o se mueve demasiado despacio. En el suelo, el volumen crece con la rapidez horizontal. Su propósito es separar el movimiento rasante del balón de sus impactos y de su sonido durante el vuelo.

## Ambiente y espacio acústico

### Público: `Ambience`

El evento de ambiente contiene capas de público y ovación. El prefab **Crowd Event Controller** sitúa dos emisores en las gradas; `StandSoundLocator` los desplaza suavemente en función de la posición del balón. Así se busca que el público tenga amplitud y una posición aparente relacionada con el desarrollo del partido, en lugar de sonar como una única fuente fija.

`ParameterSetter` actualiza los parámetros globales `BallHeight` y `tension`. La tensión se calcula a partir de áreas configuradas en el estadio mediante radios y curvas, por lo que puede variar según la zona de juego. Por su parte, `FootballMatch` envía valores de intensidad, proximidad a la portería y progreso del marcador al `GameAudioMock`; ese mock conserva datos de prueba, pero no los conecta por sí mismo a un control de excitación de FMOD.

### Emisores de escena

La escena principal también contiene emisores de `Birds`, `Space` y `Miku`, pensados como capas ambientales o musicales independientes de las acciones principales del balón. `Birds` aporta sonidos de aves. `Space` combina un fondo espacial con un pulso de sonar y ofrece un color de ciencia ficción, más experimental que realista para un partido. `Miku` reproduce una pista musical asociada a *Mesmerizer*. Estos emisores están configurados en la escena y no dependen de que el jugador marque o golpee el balón.

`atmosphereBreak` es otra excepción: está configurado como emisor de la escena asociado a colisiones 2D con el objeto etiquetado como balón, y usa variaciones de lanzamiento de cohete. Por su nombre y contenido parece un acento sonoro experimental, no un efecto deportivo convencional. El evento aislado `sonar` existe en el proyecto, aunque la búsqueda de referencias no lo encontró conectado directamente a un script de juego.

## Funciones previstas y estado actual

`BallHitsNet` existe en el proyecto FMOD, pero sus metadatos no muestran clips de audio. Del mismo modo, `PlayGoalNet` en `GameAudioMock` es solo un TODO. Por tanto, aunque el juego notifica la velocidad del balón al cruzar la portería, todavía no queda implementado un efecto FMOD de red. Las pisadas, la rodadura, la celebración dinámica del público y los impactos genéricos también aparecen en interfaces de prueba o TODOs; no deben confundirse con sonidos ya reproducidos por FMOD.

El listado disponible de autores y archivos está en [FMOD/prj/Assets/credits.md](FMOD/prj/Assets/credits.md). Los metadatos FMOD conservan principalmente rutas y datos técnicos, no siempre la fuente original ni su licencia, por lo que las atribuciones y permisos requieren comprobación cuando no están documentados.
