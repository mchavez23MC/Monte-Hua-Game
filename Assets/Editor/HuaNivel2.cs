using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

namespace MonteHua
{
    // Arma el acantilado del Nivel 2 y la cima del Nivel 3: roca, enemigos, altares, arenas y el rival azul.
    public static class HuaNivel2
    {
        const string Arte = "Assets/Art/Nivel2/";
        const string Prefabs = "Assets/Prefabs/Nivel2/";
        const string Enemigos = "Assets/Art/Enemigos/";
        // Los dibujos de personajes tienen los pies a 20 px del borde inferior de un lienzo de 600.
        static readonly Vector2 Pies = new Vector2(.5f, 20f / 600f);

        static HojaSprites hoja;
        static int capaSuelo, capaJugador, capaEnemigo;
        static Tilemap roca;
        static Tile[] tilesRoca, tilesMusgo;
        static Tile tileInvisible;
        static PhysicsMaterial2D sinFriccion;

        [MenuItem("Monte Hua/Crear Nivel 2 y 3")]
        public static void CrearDesdeMenu()
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) Crear();
        }

        // Arma el acantilado (Nivel 2) y la cima (Nivel 3); comparten tiles y enemigos.
        public static void Crear()
        {
            Directory.CreateDirectory(Prefabs);
            Directory.CreateDirectory(Arte);
            hoja = AssetDatabase.LoadAssetAtPath<HojaSprites>(HuaBase.RutaHoja);
            capaSuelo = LayerMask.NameToLayer(HuaBase.CapaSuelo);
            capaJugador = LayerMask.NameToLayer("Jugador");
            capaEnemigo = LayerMask.NameToLayer("Enemigo");
            CrearTiles();
            string rutaMaterial = Arte + "SinFriccion.physicsMaterial2D";
            AssetDatabase.DeleteAsset(rutaMaterial);
            sinFriccion = new PhysicsMaterial2D("SinFriccion") { friction = 0, bounciness = 0 };
            AssetDatabase.CreateAsset(sinFriccion, rutaMaterial);

            var flor = PrefabFlor();
            var onda = PrefabOnda();
            var discipulo = PrefabDiscipulo(flor);
            var espiritu = PrefabEspiritu(flor);
            CrearAcantilado(discipulo, espiritu);
            CrearCima(discipulo, espiritu, onda);
        }

        static Camera NuevaEscena(string musica, float x, float y)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camara = HuaBase.Camara(new Color(.96f, .84f, .8f));
            camara.orthographic = true;
            camara.orthographicSize = 6.5f;
            camara.transform.position = new Vector3(x, y, -10);
            HuaBase.Eventos();
            HuaBase.Musica(musica);
            NuevaRoca();
            return camara;
        }

        static void Guardar(string nombre)
        {
            foreach (var celda in roca.cellBounds.allPositionsWithin)
                if (roca.HasTile(celda) && roca.GetTile(celda) != tileInvisible && !roca.HasTile(celda + Vector3Int.up))
                    roca.SetTile(celda, tilesMusgo[Modulo(celda.x)]);
            PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(HuaBase.RutaHud));
            EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene(), HuaBase.Escenas + nombre + ".unity");
        }

        // El salto sube unas 2,8 casillas y avanza unas 6; con el dash, 3 más.
        // Cada escalón sube 2 como máximo y cada foso mide 4 o menos, salvo el del dash.
        static void CrearAcantilado(GameObject discipulo, GameObject espiritu)
        {
            var camara = NuevaEscena("Acantilado", -3, 3);
            Capas(camara.transform, false);

            // Tramo 1: moverse, saltar y atacar.
            Roca(-14, -6, -10, 22);
            Roca(-10, -6, 14, 0);
            Roca(8, 0, 14, 1);
            Roca(14, -6, 18, -4);
            Puas(16, -4, 4);
            Roca(18, -6, 30, 1);
            Plataforma(31, 2, 35);
            Roca(36, -6, 46, 2);
            Borde(-6, 0); Borde(20, 1); Borde(37, 2);
            Cartel(-4, 0, 7, "A / D  moverse      Espacio  saltar (mantenlo para saltar más alto)");
            Cartel(20, 1, 6, "Clic izquierdo  tajo de espada.  Cada golpe que aciertas te da Qi.");
            Cartel(37.5f, 2, 4, "W + clic  tajo hacia arriba, para los espíritus que flotan.");
            Enemigo(discipulo, 25, 1);
            Enemigo(espiritu, 41, 6);
            Altar(1, 43, 2);

            // Tramo 2: dash, rebote sobre púas y subida.
            Roca(46, -6, 53, -3);
            Puas(49.5f, -3, 7);
            Roca(53, -6, 64, 2);
            Cartel(44.5f, 2, 3, "Shift  dash.  Salta y usa el dash en el aire para cruzar el foso.");
            Roca(64, -6, 80, 0);
            Puas(72, 0, 16);
            Plataforma(66, 3, 69);
            Plataforma(71, 5, 74);
            Plataforma(76, 7, 79);
            Cartel(60, 2, 5, "En el aire, S + clic  tajo hacia abajo: rebotas sobre púas y enemigos.");
            Roca(80, -6, 90, 10);
            Roca(90, -6, 106, 3);
            Puas(98, 3, 16);
            Plataforma(93, 7, 96);
            Plataforma(99, 7, 102);
            Roca(106, -6, 116, 6);
            Borde(56, 2); Borde(81, 10); Borde(107, 6);
            Enemigo(discipulo, 58, 2);
            Enemigo(espiritu, 72.5f, 7);
            Enemigo(discipulo, 86, 10);
            Enemigo(espiritu, 97.5f, 11);
            Enemigo(espiritu, 104, 10);
            Cartel(109, 6, 4, "Quieto en el suelo, mantén clic derecho: gastas Qi y recuperas una vida.");
            Altar(2, 112, 6);

            // Tramo 3: emboscada en la cornisa.
            Roca(116, -6, 138, 6);
            Roca(114, 15, 140, 16);
            Plataforma(121, 8, 124);
            Plataforma(130, 8, 133);
            Cartel(118, 6, 3, "¡Emboscada!  Derrota a todos para que se abra la reja.");
            Arena(127, 2, 3, discipulo, espiritu, 117, 136, (120, 8), (127, 11.5f), (134, 8));

            // Tramo 4: puente de salientes sobre el vacío.
            Plataforma(141, 6, 144);
            Plataforma(147, 7, 150);
            Plataforma(153, 6, 156);
            Borde(137, 6); Borde(142.5f, 7); Borde(148.5f, 8); Borde(154.5f, 7);
            Cartel(136.5f, 6, 3, "Cuidado: si caes al vacío pierdes una vida.");
            Enemigo(espiritu, 148.5f, 12);
            Enemigo(espiritu, 156, 11);

            // Tramo 5: la última prueba y el sendero a la cima.
            Roca(160, -6, 192, 6);
            Roca(166, 15, 186, 16);
            Roca(192, -6, 196, 25);
            Plataforma(170, 8, 173);
            Plataforma(177, 8, 180);
            Borde(161, 6);
            Altar(3, 163, 6);
            Arena(175, 3, 3, discipulo, espiritu, 167, 183, (169, 8), (175, 11.5f), (181, 8));
            Meta(188, 6);

            var jugador = Jugador(new Vector2(-6, 0));
            Poner(camara.gameObject.AddComponent<CamaraNivel2>(), ("objetivo", jugador.transform),
                ("limiteIzquierdo", -1.5f), ("limiteDerecho", 180.5f), ("limiteInferior", 1.5f));
            HuaBase.Intro("NIVEL 2  ·  EL ACANTILADO",
                "El sendero al templo de la cima sube por un acantilado lleno de discípulos de otras sectas y espíritus " +
                "de la montaña. Nadie del Monte Hua lo ha cruzado en años.",
                "Sube el acantilado: cruza los fosos, sobrevive a las dos emboscadas y llega al sendero de la cima.",
                "Sube el acantilado hasta el sendero de la cima");
            Guardar("Nivel2");
        }

        // Nivel 3: patio del templo con dos guardias y el duelo contra el rival azul.
        static void CrearCima(GameObject discipulo, GameObject espiritu, GameObject onda)
        {
            var camara = NuevaEscena("Acantilado", 0, 3);
            Capas(camara.transform, true);

            Roca(-14, -6, -10, 22);
            Roca(-10, -6, 44, 2);
            Plataforma(4, 3, 8);
            Plataforma(12, 5, 16);
            Roca(44, -6, 48, 25);
            Borde(-6, 2);
            Cartel(-4, 2, 6, "Los guardias del templo no te dejarán pasar.  Recuerda: clic derecho para curarte.");
            Enemigo(discipulo, 9, 2);
            Enemigo(discipulo, 14, 2);
            Enemigo(espiritu, 6, 7);
            Altar(1, 19, 2);

            var rival = Rival(onda, 39, 2);
            var centro = new GameObject("Centro de la arena").transform;
            centro.position = new Vector3(33.5f, 6, 0);
            var duelo = new GameObject("Arena del rival");
            duelo.transform.position = new Vector3(27, 4, 0);
            Disparador(duelo, new Vector2(2, 4));
            Poner(duelo.AddComponent<ArenaJefe>(), ("rival", rival), ("centroCamara", centro),
                ("puertas", new Object[] { Puerta("Puerta del duelo", 23, 2) }));
            Cartel(24, 2, 3, "El rival avisa antes de atacar: cuando brille en rojo, salta o haz dash.");
            BarraJefe(rival);

            var jugador = Jugador(new Vector2(-6, 2));
            Poner(camara.gameObject.AddComponent<CamaraNivel2>(), ("objetivo", jugador.transform),
                ("limiteIzquierdo", 1.5f), ("limiteDerecho", 33.5f), ("limiteInferior", 5f));
            HuaBase.Intro("NIVEL 3  ·  LA CIMA",
                "En el templo de la cima espera el campeón de la secta azul. Si Chung Myung lo vence, " +
                "todas las sectas volverán a escuchar el nombre del Monte Hua.",
                "Abre paso entre los guardias y vence al rival en sus dos fases. En la segunda se vuelve más rápido.",
                "Vence al campeón de la secta azul");
            Guardar("Nivel3");
        }

        static void NuevaRoca()
        {
            var rejilla = new GameObject("Rejilla").AddComponent<Grid>();
            var objeto = new GameObject("Roca") { layer = capaSuelo };
            objeto.transform.SetParent(rejilla.transform);
            roca = objeto.AddComponent<Tilemap>();
            objeto.AddComponent<TilemapRenderer>().sortingOrder = 5;
            objeto.AddComponent<TilemapCollider2D>();
        }

        static void Arena(float x, int oleadas, int porOleada, GameObject discipulo, GameObject espiritu, int oeste, int este,
            params (float x, float y)[] apariciones)
        {
            var arena = new GameObject("Arena");
            arena.transform.position = new Vector3(x, 9, 0);
            Disparador(arena, new Vector2(10, 6));
            var puntos = new Transform[apariciones.Length];
            for (int i = 0; i < puntos.Length; i++) puntos[i] = Punto(arena, apariciones[i].x, apariciones[i].y);
            Poner(arena.AddComponent<Arena>(), ("prefabs", new Object[] { discipulo, espiritu }), ("puntos", puntos),
                ("oleadas", oleadas), ("porOleada", porOleada),
                ("puertas", new Object[] { Puerta("Puerta oeste", oeste, 6), Puerta("Puerta este", este, 6) }));
        }

        static void Cartel(float x, float suelo, float ancho, string texto)
        {
            var cartel = new GameObject("Cartel");
            cartel.transform.position = new Vector3(x, suelo + 2, 0);
            Disparador(cartel, new Vector2(ancho, 4));
            Poner(cartel.AddComponent<Cartel>(), ("texto", texto));
        }

        static void Meta(float x, float suelo)
        {
            var meta = new GameObject("Sendero a la cima");
            meta.transform.position = new Vector3(x, suelo, 0);
            var caja = meta.AddComponent<BoxCollider2D>();
            caja.isTrigger = true;
            caja.size = new Vector2(2, 4);
            caja.offset = new Vector2(0, 2);
            var dibujo = meta.AddComponent<SpriteRenderer>();
            dibujo.sprite = HuaBase.CargarSprite(Arte + "Altar1.png", 118, new Vector2(.5f, 2f / 260f));
            dibujo.sortingOrder = 6;
            meta.AddComponent<MetaNivel>();
        }

        static void Plataforma(int x0, int y, int x1)
        {
            for (int x = x0; x < x1; x++) roca.SetTile(new Vector3Int(x, y, 0), tileInvisible);
            var dibujo = new GameObject("Saliente");
            float ancho = x1 - x0 + .5f;
            var sprite = HuaBase.CargarSprite(Arte + "Plataforma.png", 100, new Vector2(.5f, .82f));
            float escala = ancho / sprite.bounds.size.x;
            dibujo.transform.position = new Vector3((x0 + x1) / 2f, y + 1, 0);
            dibujo.transform.localScale = new Vector3(escala, escala, 1);
            var render = dibujo.AddComponent<SpriteRenderer>();
            render.sprite = sprite;
            render.sortingOrder = 6;
        }

        static int Modulo(int valor) => ((valor % 4) + 4) % 4;

        static void Roca(int x0, int y0, int x1, int y1)
        {
            for (int x = x0; x < x1; x++)
                for (int y = y0; y < y1; y++)
                    roca.SetTile(new Vector3Int(x, y, 0), tilesRoca[(3 - Modulo(y)) * 4 + Modulo(x)]);
        }

        // La roca se repite cada 4 x 4 celdas; el musgo cada 4 de ancho.
        static void CrearTiles()
        {
            Directory.CreateDirectory(Arte + "Tiles");
            tilesRoca = new Tile[16];
            for (int f = 0; f < 4; f++)
                for (int c = 0; c < 4; c++) tilesRoca[f * 4 + c] = Tile("Roca" + f + c);
            tilesMusgo = new Tile[4];
            for (int c = 0; c < 4; c++) tilesMusgo[c] = Tile("Musgo" + c);
            tileInvisible = Tile(null);
        }

        static Tile Tile(string nombre)
        {
            var tile = ScriptableObject.CreateInstance<Tile>();
            if (nombre != null) tile.sprite = HuaBase.CargarSprite(Arte + "Tiles/" + nombre + ".png", 128, new Vector2(.5f, .5f));
            tile.colliderType = UnityEngine.Tilemaps.Tile.ColliderType.Grid;
            string rutaTile = Arte + "Tiles/" + (nombre ?? "Invisible") + ".asset";
            AssetDatabase.DeleteAsset(rutaTile);
            AssetDatabase.CreateAsset(tile, rutaTile);
            return tile;
        }

        static Sprite[] Cuadros(string carpeta, string prefijo, int cantidad, float pixelesPorUnidad, Vector2 pivote)
        {
            var cuadros = new Sprite[cantidad];
            for (int i = 0; i < cantidad; i++) cuadros[i] = HuaBase.CargarSprite(carpeta + prefijo + i + ".png", pixelesPorUnidad, pivote);
            return cuadros;
        }

        static Sprite[] Personaje(string nombre)
        {
            var archivos = Directory.GetFiles(Enemigos + nombre, "*.png");
            System.Array.Sort(archivos);
            var cuadros = new Sprite[archivos.Length];
            for (int i = 0; i < archivos.Length; i++) cuadros[i] = HuaBase.CargarSprite(archivos[i].Replace('\\', '/'), 100, Pies);
            return cuadros;
        }

        // Capas de montaña que se mueven a distinta velocidad; en la cima, el templo queda detrás de todo.
        static void Capas(Transform camara, bool cima)
        {
            Capa(camara, "Cielo lejano", "CapaLejana", 16f, 0f, .985f, -100, false, 1.2f);
            if (cima)
            {
                Capa(camara, "Templo del rival", "ArenaJefe", 15f, .5f, 1f, -75, false, 0f);
                return;
            }
            Capa(camara, "Picos", "CapaMedia", 11f, -0.6f, .85f, -90, true, 0f);
            Capa(camara, "Ramas y niebla", "CapaCercana", 13.5f, 0f, .65f, -80, true, 0f);
        }

        static GameObject Capa(Transform camara, string nombre, string imagen, float alto, float bajar, float factor, int orden, bool repetir, float adelanto)
        {
            var sprite = HuaBase.CargarSprite(Arte + imagen + ".png", 100, new Vector2(.5f, .5f));
            float escala = alto / sprite.bounds.size.y;
            var capa = new GameObject(nombre);
            capa.transform.position = new Vector3(camara.position.x + adelanto, camara.position.y + bajar, 5);
            capa.transform.localScale = new Vector3(escala, escala, 1);
            var dibujo = capa.AddComponent<SpriteRenderer>();
            dibujo.sprite = sprite;
            dibujo.sortingOrder = orden;
            if (repetir)
            {
                dibujo.drawMode = SpriteDrawMode.Tiled;
                dibujo.tileMode = SpriteTileMode.Continuous;
                dibujo.size = new Vector2(sprite.bounds.size.x * 8, sprite.bounds.size.y);
            }
            Poner(capa.AddComponent<Fondo>(), ("camara", camara), ("factor", factor));
            return capa;
        }

        static GameObject Jugador(Vector2 posicion)
        {
            var jugador = new GameObject("Chung Myung") { layer = capaJugador, tag = "Player" };
            jugador.transform.position = posicion;
            jugador.transform.localScale = new Vector3(.585f, .585f, 1);
            Dibujo(jugador, Color.white, 10);
            Cuerpo(jugador, 1.62f);
            Caja(jugador, new Vector2(1.4f, 4.2f), new Vector2(0, 2.15f));
            Poner(jugador.AddComponent<Jugador>(), ("hoja", hoja), ("capaSuelo", 1 << capaSuelo));
            Poner(jugador.AddComponent<Espada>(), ("capaGolpeable", ~(1 << capaJugador)),
                ("cuadrosTajo", Cuadros(Arte, "Tajo", 3, 100, new Vector2(.5f, .5f))),
                ("cuadrosImpacto", Cuadros(Arte, "Impacto", 3, 100, new Vector2(.5f, .5f))),
                ("duracionRastro", .16f));
            return jugador;
        }

        static GameObject Prefab(GameObject objeto, string nombre)
        {
            var prefab = PrefabUtility.SaveAsPrefabAsset(objeto, Prefabs + nombre + ".prefab");
            Object.DestroyImmediate(objeto);
            return prefab;
        }

        static GameObject PrefabFlor()
        {
            var flor = new GameObject("Flor de ciruelo") { layer = capaEnemigo };
            var cuadrosFlor = Cuadros(Arte, "Flor", 4, 200, new Vector2(.5f, .5f));
            Dibujo(flor, Color.white, 12).sprite = cuadrosFlor[0];
            var cuerpo = Cuerpo(flor, 1f);
            cuerpo.collisionDetectionMode = CollisionDetectionMode2D.Discrete;
            flor.AddComponent<CircleCollider2D>().radius = .15f;
            Poner(flor.AddComponent<FlorCiruelo>(), ("cuadros", cuadrosFlor));
            return Prefab(flor, "FlorCiruelo");
        }

        static GameObject PrefabOnda()
        {
            var onda = new GameObject("Onda del rival") { layer = capaEnemigo };
            var cuadrosOnda = Cuadros(Arte, "Onda", 3, 160, new Vector2(.5f, 2f / 164f));
            Dibujo(onda, Color.white, 11).sprite = cuadrosOnda[0];
            Poner(onda.AddComponent<OndaRival>(), ("cuadros", cuadrosOnda));
            return Prefab(onda, "OndaRival");
        }

        static GameObject PrefabDiscipulo(GameObject flor)
        {
            var discipulo = new GameObject("Discipulo") { layer = capaEnemigo };
            discipulo.transform.localScale = new Vector3(.5f, .5f, 1);
            var cuadros = Personaje("Discipulo");
            Dibujo(discipulo, Color.white, 9).sprite = cuadros[0];
            Cuerpo(discipulo, 1.62f);
            Caja(discipulo, new Vector2(1.4f, 4.2f), new Vector2(0, 2.15f));
            Poner(discipulo.AddComponent<Discipulo>(), ("cuadros", cuadros), ("prefabFlor", flor.GetComponent<FlorCiruelo>()),
                ("flores", 2), ("capaSuelo", 1 << capaSuelo), ("vidaMaxima", 3), ("puntos", 100));
            return Prefab(discipulo, "Discipulo");
        }

        static GameObject PrefabEspiritu(GameObject flor)
        {
            var espiritu = new GameObject("Espiritu") { layer = capaEnemigo };
            espiritu.transform.localScale = new Vector3(.42f, .42f, 1);
            var cuadros = Personaje("Espiritu");
            Dibujo(espiritu, Color.white, 9).sprite = cuadros[0];
            Cuerpo(espiritu, 0f);
            Caja(espiritu, new Vector2(1.6f, 3.2f), new Vector2(0, 1.9f));
            Poner(espiritu.AddComponent<Espiritu>(), ("cuadros", cuadros), ("prefabFlor", flor.GetComponent<FlorCiruelo>()),
                ("flores", 1), ("vidaMaxima", 2), ("puntos", 150));
            return Prefab(espiritu, "Espiritu");
        }

        static RivalAzul Rival(GameObject onda, float x, float y)
        {
            var rival = new GameObject("Rival azul") { layer = capaEnemigo };
            rival.transform.position = new Vector3(x, y, 0);
            rival.transform.localScale = new Vector3(.62f, .62f, 1);
            var cuadros = Personaje("Rival");
            var dibujo = Dibujo(rival, Color.white, 9);
            dibujo.sprite = cuadros[0];
            dibujo.flipX = true;
            Cuerpo(rival, 1.62f);
            Caja(rival, new Vector2(1.4f, 4.2f), new Vector2(0, 2.15f));
            var componente = rival.AddComponent<RivalAzul>();
            Poner(componente, ("cuadros", cuadros), ("prefabOnda", onda.GetComponent<OndaRival>()), ("capaSuelo", 1 << capaSuelo),
                ("vidaMaxima", 18), ("puntos", 1000));
            return componente;
        }

        static void BarraJefe(RivalAzul rival)
        {
            var lienzo = HuaBase.Lienzo("Barra del rival");
            var marco = HuaBase.Panel(lienzo.transform, "Marco", new Vector2(.5f, 0), new Vector2(0, 60), new Vector2(700, 70), Color.clear);
            var nombre = HuaBase.Texto(marco.transform, "Nombre", "Rival de la secta azul", 22, HuaBase.Crema, new Vector2(0, 18),
                new Vector2(620, 26), TextAnchor.MiddleCenter);
            nombre.gameObject.AddComponent<Outline>().effectColor = new Color(.05f, .05f, .12f, .9f);
            var fondo = HuaBase.Panel(marco.transform, "Fondo", new Vector2(.5f, .5f), new Vector2(0, -14), new Vector2(700, 40), Color.white);
            var imagenFondo = fondo.GetComponent<Image>();
            imagenFondo.sprite = HuaBase.CargarUI("BarraJefe", new Vector4(90, 30, 90, 30));
            imagenFondo.type = Image.Type.Sliced;
            imagenFondo.pixelsPerUnitMultiplier = 1.6f;
            var relleno = HuaBase.Panel(fondo.transform, "Relleno", new Vector2(.5f, .5f), Vector2.zero, new Vector2(590, 12), Color.white)
                .GetComponent<Image>();
            relleno.sprite = HuaBase.CargarUI("BarraRival");
            relleno.type = Image.Type.Filled;
            relleno.fillMethod = Image.FillMethod.Horizontal;
            Poner(lienzo.AddComponent<BarraJefe>(), ("rival", rival), ("relleno", relleno), ("nombre", nombre), ("marco", marco));
        }

        static void Enemigo(GameObject prefab, float x, float y)
        {
            var enemigo = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            enemigo.transform.position = new Vector3(x, y, 0);
        }

        static void Altar(int punto, float x, float y)
        {
            var altar = new GameObject("Altar " + punto);
            altar.transform.position = new Vector3(x, y, 0);
            var caja = altar.AddComponent<BoxCollider2D>();
            caja.isTrigger = true;
            caja.size = new Vector2(1.6f, 2.6f);
            caja.offset = new Vector2(0, 1.3f);
            var pie = new Vector2(.5f, 2f / 260f);
            var dibujo = altar.AddComponent<SpriteRenderer>();
            dibujo.sprite = HuaBase.CargarSprite(Arte + "Altar0.png", 118, pie);
            dibujo.sortingOrder = 6;
            Poner(altar.AddComponent<Altar>(), ("punto", punto), ("apagado", dibujo.sprite),
                ("cuadrosHumo", Cuadros(Arte, "AltarHumo", 4, 118, pie)),
                ("cuadrosCuracion", Cuadros(Arte, "Curacion", 4, 150, new Vector2(.5f, 2f / 388f))));
        }

        static void Borde(float x, float y)
        {
            var borde = new GameObject("Borde seguro");
            borde.transform.position = new Vector3(x, y, 0);
            var caja = borde.AddComponent<BoxCollider2D>();
            caja.isTrigger = true;
            caja.size = new Vector2(2.5f, 2f);
            caja.offset = new Vector2(0, 1f);
            borde.AddComponent<BordeSeguro>();
        }

        static void Puas(float centroX, float suelo, int ancho)
        {
            var puas = new GameObject("Puas");
            puas.transform.position = new Vector3(centroX, suelo + .25f, 0);
            var dibujo = Dibujo(puas, Color.white, 6);
            dibujo.sprite = HuaBase.CargarSprite(Arte + "Estacas.png", 128, new Vector2(.5f, .25f));
            dibujo.drawMode = SpriteDrawMode.Tiled;
            dibujo.size = new Vector2(ancho, 1);
            puas.AddComponent<BoxCollider2D>().isTrigger = true;
            Poner(puas.AddComponent<Puas>(), ("tamano", new Vector2(ancho, .5f)));
        }

        static GameObject Puerta(string nombre, float x, float suelo)
        {
            var puerta = new GameObject(nombre) { layer = capaSuelo };
            puerta.transform.position = new Vector3(x + .5f, suelo + 4.5f, 0);
            var dibujo = Dibujo(puerta, Color.white, 7);
            dibujo.sprite = HuaBase.CargarSprite(Arte + "Reja.png", 128, new Vector2(.5f, .5f));
            dibujo.drawMode = SpriteDrawMode.Tiled;
            dibujo.size = new Vector2(1, 9);
            puerta.AddComponent<BoxCollider2D>().size = new Vector2(1, 9);
            puerta.SetActive(false);
            return puerta;
        }

        static Transform Punto(GameObject padre, float x, float y)
        {
            var punto = new GameObject("Aparicion").transform;
            punto.SetParent(padre.transform);
            punto.position = new Vector3(x, y, 0);
            return punto;
        }

        static void Disparador(GameObject objeto, Vector2 tamano)
        {
            var caja = objeto.AddComponent<BoxCollider2D>();
            caja.isTrigger = true;
            caja.size = tamano;
        }

        static SpriteRenderer Dibujo(GameObject objeto, Color color, int orden)
        {
            var dibujo = objeto.AddComponent<SpriteRenderer>();
            dibujo.sprite = hoja[0];
            dibujo.color = color;
            dibujo.sortingOrder = orden;
            return dibujo;
        }

        static Rigidbody2D Cuerpo(GameObject objeto, float gravedad)
        {
            var cuerpo = objeto.AddComponent<Rigidbody2D>();
            cuerpo.gravityScale = gravedad;
            cuerpo.freezeRotation = true;
            cuerpo.interpolation = RigidbodyInterpolation2D.Interpolate;
            cuerpo.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            return cuerpo;
        }

        static void Caja(GameObject objeto, Vector2 tamano, Vector2 centro)
        {
            var caja = objeto.AddComponent<CapsuleCollider2D>();
            caja.direction = CapsuleDirection2D.Vertical;
            caja.size = tamano;
            caja.offset = centro;
            caja.sharedMaterial = sinFriccion;
        }

        // Asigna campos privados por nombre; avisa si el script no tiene alguno.
        static void Poner(Object componente, params (string campo, object valor)[] valores)
        {
            var datos = new SerializedObject(componente);
            foreach (var (campo, valor) in valores)
            {
                var propiedad = datos.FindProperty(campo);
                if (propiedad == null)
                {
                    Debug.LogWarning($"Monte Hua · {componente.GetType().Name} no tiene el campo '{campo}'.");
                    continue;
                }
                switch (valor)
                {
                    case Object[] lista:
                        propiedad.arraySize = lista.Length;
                        for (int i = 0; i < lista.Length; i++) propiedad.GetArrayElementAtIndex(i).objectReferenceValue = lista[i];
                        break;
                    case Object referencia: propiedad.objectReferenceValue = referencia; break;
                    case int entero: propiedad.intValue = entero; break;
                    case float real: propiedad.floatValue = real; break;
                    case Vector2 vector: propiedad.vector2Value = vector; break;
                    case string texto: propiedad.stringValue = texto; break;
                }
            }
            datos.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
