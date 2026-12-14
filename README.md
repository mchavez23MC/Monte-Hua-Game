# Monte Hua · Patio del Ciruelo

**Materia:** Lenguajes de Programación · **Período:** 2026-2 · **Estado:** prototipo jugable, sin audio.

Prototipo 2D para teclado en Unity 6.3 (6000.3.28f1). Incluye un patio lateral, el reto de los tres sellos y un modo de práctica. El audio está desactivado.

## Capturas / Demo

Especiales del juego: [Empalizada](Assets/StreamingAssets/MonteHua/Empalizada.webm) y [Vendaval](Assets/StreamingAssets/MonteHua/Vendaval.webm). Son clips del prototipo, no una versión jugable en el navegador.

## Funcionalidad

- Patio de práctica y reto de tres sellos.
- Movimiento lateral, salto, dash y ataques con estados y recargas en [Dojo.cs](Assets/Scripts/Dojo.cs).
- Dos cinemáticas integradas en la escena; se pueden omitir con Escape.
- Hito: [escenas de prueba](https://github.com/mchavez23MC/Monte-Hua-Game/commit/eddef41c).

## Tecnologías

C#, Unity 6.3, sprites PNG y video WebM.

## Ejecución

1. Clona con `git clone https://github.com/mchavez23MC/Monte-Hua-Game.git` o descarga el ZIP. La carpeta raíz debe contener directamente `Assets`, `Packages` y `ProjectSettings`.
2. En Unity Hub, ve a **Projects → Add → Add project from disk**. Selecciona esa carpeta y usa el editor 6000.3.28f1. Espera a que termine la importación.
3. En Unity, abre **Monte Hua → Abrir patio** o haz doble clic en `Assets/Scenes/MonteHua.unity`. Pulsa **Play** y haz clic en **Game** para darle el foco al teclado.

En Linux también puedes abrir el proyecto y la escena con el siguiente comando si tu editor está instalado en la ruta estándar de Unity Hub.

```bash
bash ./Abrir-en-Linux.sh
```

## Probar los movimientos en el patio

Al pulsar **Play** en el patio, Chung Myung empieza de pie en el valle. El panel derecho muestra los controles y el nombre del movimiento actual.

Usa **A/D** para caminar, **Shift** para correr y **Espacio** para saltar. Puedes practicar el dash y los golpes en cualquier parte del escenario. Pulsa **K** o **I** en el suelo para probar los especiales y **Esc** durante el vídeo para omitirlo. En reposo, **Tab** recorre las poses adicionales. Al moverte vuelves al control normal. **F2** alterna entre la prueba libre y el reto de los sellos.

La [guía de montaje de los sprites](Assets/Art/Guia/Montaje.txt) explica el orden de los dibujos, el pivote y cómo conectarlos al personaje.

## Ver las dos cinemáticas

Desde la prueba libre, pulsa **K**. Al volver al patio, espera a que se llene la barra de especial y pulsa **I**. Prueba también a mirar hacia la izquierda. **Esc** permite omitir un vídeo. Los dos especiales se activan en el suelo y comparten el ataque Floración del prototipo.

Lee [Guia_de_especiales.md](Guia_de_especiales.md) para ver los tiempos, la integración y cómo editar las secuencias de anime 2D.

## Primera partida

Pulsa **F2** para entrar al reto. Avanza a la derecha hasta la flor. Cada sello tiene tres puntos de resistencia. Pulsa **K** para quitar dos y, cuando termine el movimiento, **J** para el último. También puedes usar tres golpes simples. Los dos primeros sellos están hacia la derecha y el último a la izquierda. Cuando el anillo rojo parpadee, salta por encima de la onda o usa el dash para cruzarla. Tienes cinco puntos de vida.

Pulsa **T** si prefieres practicar. Los sellos vuelven a aparecer sin lanzar ondas y puedes probar todos los movimientos sin límite de tiempo.

| Acción | Teclas |
| --- | --- |
| Caminar | A y D o flechas laterales |
| Correr | Mantén Shift al desplazarte |
| Saltar | Espacio, W o flecha arriba |
| Dash terrestre o aéreo | L o X |
| Puño y palma | Pulsa J y vuelve a pulsar J al acabar el golpe |
| Empalizada del Ciruelo | K |
| Vendaval de Pétalos | I |
| Omitir la cinemática | Esc durante el vídeo |
| Pausa y continuar | Esc |
| Cambiar entre reto y práctica | T |
| Reiniciar el modo actual | R |

Las barras inferiores indican la recarga de dash (0,85 s) y especial (1,65 s). El dash aéreo se recupera al tocar el suelo y completar su recarga.

## Editar el juego

- **Escena** · La cámara sigue al personaje y conserva el encuadre 16∶9. Para comenzar siempre en práctica, activa **Start In Practice** en el componente **Patio** del personaje y guarda la escena.
- **Arte** · `Assets/Art` contiene los 126 PNG transparentes y el fondo. Los índices 0–35 corresponden a poses, 36–95 a caminar y 96–125 a correr. `sprites.json` conserva el inventario de la versión aprobada. Cada fotograma mide 704 × 560 a 100 píxeles por unidad. El pivote de Unity está a 352 píxeles del borde izquierdo y 20 del borde inferior. Conserva los archivos `.meta` al reemplazar los dibujos.
- **Movimiento** · `Assets/Scripts/Dojo.cs` define las reglas, tiempos y estados. `SpriteIndex()` elige el dibujo por distancia recorrida o por tiempo. La caminata cubre 240 píxeles del escenario en 60 dibujos y la carrera 360 en 30. El juego utiliza secuencias de sprites por código. Puedes cambiar la duración de los ataques en `Step()` y los dibujos respectivos en `SpriteIndex()`.
- **Controles e interfaz** · `Assets/Scripts/Patio.cs` lee el teclado con UnityEngine.Input y controla cámara, personaje y marcadores. Mantén **Active Input Handling** en **Input Manager (Old)** o **Both**.
- **Efectos** · `Assets/Scripts/Garden.cs` genera y reutiliza pétalos, estelas, ondas y sellos.
- **Nivel** · El suelo es plano. La gravedad, los límites del patio y los impactos se calculan en `Dojo.cs`. Para agregar plataformas en otras alturas hay que ampliar esa lógica.

## Verificar y compilar

Abre la escena y selecciona **Monte Hua → Verificar proyecto**. La consola debe confirmar la cámara, los 126 sprites y sus pivotes. Para probar la lógica fuera del editor, ejecuta `bash Tests/Comprobar.sh` desde la raíz del proyecto en Linux. Ambos scripts admiten la variable `UNITY_EDITOR_DIR` para indicar otra carpeta del editor.

Con el módulo Linux Build Support instalado, elige **Monte Hua → Compilar para Linux**. El ejecutable se genera en `Builds/Linux/MonteHua.x86_64`. Conserva juntos todos los archivos de esa carpeta al distribuir el juego. La compilación y el modo Play requieren que Unity pueda validar su licencia localmente.

## Métricas de progreso

| Indicador | Valor al 14 de diciembre de 2026 |
| --- | --- |
| Commits en main, antes de este README | 2 |
| Último cambio en código | 2026-12-12 |
| Pruebas | Script de lógica en Tests/; cobertura porcentual no medida |

## Reflexión y aprendizajes

Separar las reglas del juego de la lectura del teclado permite comprobar el movimiento, el daño y las recargas sin depender de la interfaz. Los especiales dejaron un reto distinto: una animación puede verse bien por sí sola y aun así romper el ritmo si al terminar no devuelve el control. La mejora pendiente es verificar ese regreso en una compilación y agregar una captura de la escena en Play.
