# Monte Hua · Especiales en movimiento

La secuencia empieza en el patio de combate. Los ocho planos ilustrados de la versión anterior se eliminaron de la reproducción y de la carpeta de producción. Ambos personajes permanecen en el plano durante los cruces, los giros y los remates.

| Tecla | Especial | Duración | Fotogramas |
| --- | --- | --- | --- |
| K | Empalizada del Ciruelo | 7,60 s | 365 |
| I | Vendaval de Pétalos | 9,79 s | 470 |

Los archivos WebM están en `Assets/StreamingAssets/MonteHua`. Son vídeos VP8 de 1920 × 1080 a 48 fps, con fondo negro opaco, destellos y sin sonido. La prueba conserva la jugabilidad del proyecto anterior. El patio se abre en prueba libre. **F2** abre el reto y, dentro del reto, **T** cambia al modo de práctica con sellos. Con el personaje en el suelo pulsa **K** o **I**. **Esc** permite omitir el vídeo. El rival azul forma parte de la grabación. Al terminar, el patio reanuda el ataque Floración y comprueba el alcance. Los dos especiales comparten daño y recarga.

## Coreografía

- **Empalizada** empieza con la aproximación y el choque. El cambio de altura prepara la combinación, el ascenso y la voltereta. Tras la caída diagonal, la empalizada se abre y el rival cae.
- **Vendaval** comienza con una esquiva baja. Chung Myung cambia de lado, regresa con una patada y gira por encima del rival. Las estelas se cierran en una flor de ciruelo que se deshace en pétalos mientras Chung Myung se incorpora.

## Dibujos intermedios

El código calcula la postura de los dos personajes en cada fotograma. Las curvas de posición mantienen la continuidad de la cadera. A partir de ella se resuelven los apoyos, la inclinación del torso y las posiciones de codos y rodillas. Los contornos de la tela, las cintas y los mechones se vuelven a dibujar con cada variación. Las caras conservan el dibujo de los sprites de referencia. Al girar de lado se cambia la orientación del perfil.

Esta edición conserva el uniforme y las caras de las referencias, con pliegues y contornos más simples que los dibujos originales. El código de Unity y los vídeos se comprobaron por separado. La reproducción en Play queda pendiente de verificación en el editor.

## Volver a renderizar

`Produccion2D` contiene los dibujos de referencia y el código de producción. Se puede jugar sin compilar esta carpeta. `animar.h` controla los perfiles, las posturas, los movimientos intermedios y la tela. `silueta.h` dibuja el pantalón y las botas. `shot.cpp` y `vent.h` definen las secuencias de ataque. `render.h` convierte los tiempos de la coreografía anterior al montaje continuo. Para cambiar la duración, revisa también el número de fotogramas en `film`.

Desde Linux, con g++, pkg-config, Cairo, libjpeg y FFmpeg con libx264 y libvpx, ejecuta los siguientes comandos desde la carpeta del proyecto. Los dos últimos sobrescriben los WebM y generan copias en MP4.

```bash
cd Produccion2D
bash build
bash film 0
bash film 1
```
