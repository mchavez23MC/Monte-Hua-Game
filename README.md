# Monte Hua · La senda del ciruelo

**Materia**: Lenguajes de Programación | **Periodo**: 2026-2 | **Estado**: Completado

Juego de plataformas de acción 2D en Unity. Chung Myung, el Santo de la Espada de la Flor de Ciruelo, despierta cien años después en un cuerpo nuevo y quiere devolverle su gloria a la secta del Monte Hua. Entrena en el patio, sube el acantilado peleando y en la cima enfrenta al campeón de la secta azul. La historia está inspirada en el manhwa *Return of the Mount Hua Sect*.

## Capturas / Demo

![Menú](docs/screenshots/menu.png)
![Mapa del camino](docs/screenshots/mapa.png)
![Nivel 1 · El patio](docs/screenshots/nivel1.png)
![Nivel 2 · El acantilado](docs/screenshots/nivel2.png)
![Nivel 3 · Duelo en la cima](docs/screenshots/jefe.png)

> 🎬 [Video del juego completo (4:20)](https://github.com/mchavez23MC/Monte-Hua-Game/releases/download/v1.0/MonteHua-video.mp4) · 🎮 [Descargar el juego para Windows](https://github.com/mchavez23MC/Monte-Hua-Game/releases/download/v1.0/MonteHua-Windows.zip)

## Funcionalidad

- [x] Menú con Nueva partida, Continuar, Créditos y Salir
- [x] Prólogo de tres páginas y mapa del camino con el estado de cada nivel (bloqueado, disponible o completado con su tiempo)
- [x] Tarjeta al empezar cada nivel con la historia, el objetivo y los controles; objetivo siempre visible y carteles que enseñan cada control
- [x] Nivel 1 · El patio: nueve sellos de tres tipos que lanzan ondas; hay que romperlos esquivando con salto o dash
- [x] Nivel 2 · El acantilado: plataformas, fosos con púas, puente sobre el vacío, dos emboscadas con oleadas y tres altares
- [x] Nivel 3 · La cima: guardias del templo y duelo con el campeón de la secta azul en dos fases
- [x] Mismos controles en todo el juego, con ratón: tajo en tres direcciones, rebote sobre enemigos y púas, Qi para curarse
- [x] HUD común con vidas, puntaje, tiempo y Qi; pausa con Esc
- [x] Guardado en JSON del progreso y de cada altar
- [x] Escena final con el resumen de la partida
- [x] Efectos de sonido de Kenney (CC0, fuentes en `docs/audio`) y música original del juego
- [x] Build para Windows

## Controles

Los tres niveles usan los mismos controles.

| Acción | Tecla |
|---|---|
| Moverse | A / D o flechas |
| Saltar | Espacio (mantener sube más) |
| Dash | Shift |
| Tajo | Clic izquierdo |
| Tajo hacia arriba / abajo | W / S + clic (hacia abajo en el aire rebota) |
| Curarse | Mantener clic derecho quieto en el suelo (gasta Qi) |
| Pausa | Esc |

## Tecnologías

`C#` | `Unity 6.6 (6000.6.8f1)` | `Rigidbody2D` | `Tilemap` | `uGUI` | `JsonUtility`

## Ejecución

```bash
git clone https://github.com/mchavez23MC/Monte-Hua-Game.git
# abrir la carpeta desde Unity Hub con Unity 6000.6.8f1
# abrir Assets/Scenes/Menu.unity y presionar Play
```

Para el ejecutable: **Monte Hua → Compilar para Windows** deja `Builds/MonteHua-Windows.zip`.
Si se cambian los generadores, **Monte Hua → Crear escenas base** vuelve a armar el menú, el HUD, los niveles 2 y 3 y la escena final.

Documentación del Nivel 1: [montaje de los sprites](Assets/Art/Guia/Montaje.txt).

## Estructura

```
Assets/Scripts/
├── Comun/    GameManager, HUD, guardado, inventario, interfaces, Enemigo, sonido
├── Nivel1/   Dojo, Patio, sellos y efectos
└── Nivel2/   Jugador, Espada, enemigos, rival azul, altares, púas, arenas y carteles (niveles 2 y 3)
```

## Módulos

| Módulo | Responsable | Contenido |
|---|---|---|
| A | Mateo Chávez | Nivel 1 (el patio) y Nivel 2 (el acantilado) |
| B | Jeremy Llerena | Nivel final: la cima y el duelo con el jefe |

## Pilares de programación

| # | Pilar | Dónde |
|:-:|---|---|
| 1 | Encapsulamiento y propiedades | `Comun/GameManager.cs` (Vidas, Puntaje), `Nivel1/Dojo.cs`, `Nivel2/Jugador.cs` (Qi) |
| 2 | Herencia y polimorfismo | `Comun/Enemigo.cs` → `Discipulo`, `Espiritu`, `RivalAzul`; `Nivel1/Seal.cs` → `TrainingSeal`, `WaveSeal`, `TwinSeal` |
| 3 | Interfaces | `IDaniable` (sellos del Nivel 1, jugador y enemigos de los niveles 2 y 3), `IRecolectable` (`FlorCiruelo`) |
| 4 | Máquina de estados | `Move` en `Dojo.cs`; `EstadoJugador`, `EstadoEnemigo` y `FaseJefe` en los niveles 2 y 3 |
| 5 | Eventos | `GameManager` (`OnVidasCambiadas`, `OnPuntajeCambiado`, `OnGameOver`, `OnQiCambiado`) → `Hud`; `RivalAzul` → `BarraJefe` |
| 6 | Corrutinas | Paso de nivel en `Patio`; parpadeo, pausa al golpear, oleadas de la `Arena` y ataques del rival |
| 7 | Colecciones y LINQ | `Comun/Inventario.cs`, `PantallaFinal.cs`, enemigos vivos en `Arena.cs` |
| 8 | JSON y excepciones | `Comun/SistemaGuardado.cs` |

## Métricas de Progreso

| Indicador | Valor |
|---|---|
| Niveles | 3 |
| Scripts de juego | 45 |
| Pruebas de la lógica del Nivel 1 | `Tests/Comprobar.ps1` |
| Última actualización | 2026-12-14 |

## Reflexión y Aprendizajes

- Habilidades desarrolladas: física 2D con `Rigidbody2D`, Tilemap, máquinas de estado y una base común que comparten los dos niveles.
- Qué funcionó bien: separar `Comun`, `Nivel1` y `Nivel2` para que cada uno trabaje su nivel sin tocar el del otro.
- Qué se podría mejorar: dibujos propios para los enemigos y un tercer nivel.
- Conceptos clave aplicados de la materia: herencia, interfaces, eventos, corrutinas, LINQ y guardado con manejo de excepciones.
