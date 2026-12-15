using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace MonteHua
{
    // Crea las escenas, el HUD y la hoja de sprites que comparten los niveles.
    public static class HuaBase
    {
        internal const string Escenas = "Assets/Scenes/";
        internal const string RutaHoja = "Assets/Art/HojaSprites.asset";
        internal const string RutaHud = "Assets/Prefabs/Comun/HUD.prefab";
        internal const string RutaBloque = "Assets/Art/Nivel2/Bloque.png";
        internal const string CapaSuelo = "Suelo";
        internal const string ArteUI = "Assets/Art/UI/";
        internal static readonly Color Tinta = new Color(.22f, .13f, .12f);

        internal static readonly Color Oscuro = new Color(.092f, .06f, .125f, .92f);
        internal static readonly Color Rosa = new Color(1, .54f, .65f);
        internal static readonly Color Crema = new Color(1, .94f, .87f);
        internal static readonly Color Boton = new Color(.27f, .2f, .28f);

        [MenuItem("Monte Hua/Crear escenas base")]
        public static void Crear()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Directory.CreateDirectory("Assets/Prefabs/Comun");
            Directory.CreateDirectory("Assets/Art/Nivel2");
            AssetDatabase.Refresh();
            AgregarCapa(CapaSuelo, 6);
            AgregarCapa("Jugador", 7);
            AgregarCapa("Enemigo", 8);
            Physics2D.IgnoreLayerCollision(7, 8, true);
            CrearHoja();
            CrearHud();
            CrearMenu();
            CrearFinal();
            HuaNivel1.ConectarHud();
            HuaNivel2.Crear();
            EditorBuildSettings.scenes = new[] { "Menu", "Nivel1", "Nivel2", "Nivel3", "Final" }
                .Select(n => new EditorBuildSettingsScene(Escenas + n + ".unity", true)).ToArray();
            AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene(Escenas + "Menu.unity");
            Debug.Log("Monte Hua · Escenas base listas.");
        }

        internal static void AgregarCapa(string nombre, int indice)
        {
            var tags = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            var capa = tags.FindProperty("layers").GetArrayElementAtIndex(indice);
            if (capa.stringValue == nombre) return;
            capa.stringValue = nombre;
            tags.ApplyModifiedPropertiesWithoutUndo();
        }

        // Copia los 126 dibujos que ya tiene asignados el Patio del Nivel 1.
        static void CrearHoja()
        {
            EditorSceneManager.OpenScene(Escenas + "Nivel1.unity");
            var hoja = AssetDatabase.LoadAssetAtPath<HojaSprites>(RutaHoja);
            if (!hoja)
            {
                hoja = ScriptableObject.CreateInstance<HojaSprites>();
                AssetDatabase.CreateAsset(hoja, RutaHoja);
            }
            var patio = Object.FindAnyObjectByType<Patio>();
            var cuadros = new SerializedObject(patio).FindProperty("frames");
            var sprites = new Sprite[cuadros.arraySize];
            for (int i = 0; i < sprites.Length; i++)
                sprites[i] = cuadros.GetArrayElementAtIndex(i).objectReferenceValue as Sprite;
            hoja.Asignar(sprites);
            EditorUtility.SetDirty(hoja);
            AssetDatabase.SaveAssets();
        }

        static void CrearHud()
        {
            var lienzo = Lienzo("HUD");
            var hud = lienzo.AddComponent<Hud>();
            var marco = Panel(lienzo.transform, "Marcador", new Vector2(0, 1), new Vector2(24, -24), new Vector2(330, 120), Color.white);
            ConMarco(marco, "Marco", new Vector4(70, 70, 70, 70), 2.6f);
            marco.GetComponent<RectTransform>().pivot = new Vector2(0, 1);
            var vidas = Texto(marco.transform, "Vidas", "Vidas", 22, Crema, new Vector2(0, 30), new Vector2(300, 32));
            var llena = CargarUI("VidaLlena");
            var iconos = new Image[GameManager.VidasMaximas];
            for (int i = 0; i < iconos.Length; i++)
            {
                iconos[i] = Panel(marco.transform, "Vida " + (i + 1), new Vector2(.5f, .5f), new Vector2(-40 + i * 38, 30), new Vector2(34, 34), Color.white)
                    .GetComponent<Image>();
                iconos[i].sprite = llena;
                iconos[i].preserveAspect = true;
            }
            var puntaje = Texto(marco.transform, "Puntaje", "Puntaje  0", 20, Rosa, new Vector2(0, 0), new Vector2(300, 30));
            var tiempo = Texto(marco.transform, "Tiempo", "0:00.00", 20, Crema, new Vector2(0, -30), new Vector2(300, 30));

            var marcoQi = Panel(lienzo.transform, "Qi", new Vector2(0, 1), new Vector2(24, -150), new Vector2(330, 34), Color.clear);
            marcoQi.GetComponent<RectTransform>().pivot = new Vector2(0, 1);
            Texto(marcoQi.transform, "Nombre", "Qi", 20, Crema, new Vector2(-135, 0), new Vector2(50, 26)).gameObject.AddComponent<Outline>();
            var fondoQi = Panel(marcoQi.transform, "Fondo", new Vector2(.5f, .5f), new Vector2(20, 0), new Vector2(270, 24), Color.white);
            ConMarco(fondoQi, "BarraMarco", new Vector4(45, 20, 45, 20), 2.2f);
            var barraQi = Panel(fondoQi.transform, "Barra", new Vector2(.5f, .5f), Vector2.zero, new Vector2(240, 10), Color.white).GetComponent<Image>();
            barraQi.sprite = CargarUI("BarraQi");
            barraQi.type = Image.Type.Filled;
            barraQi.fillMethod = Image.FillMethod.Horizontal;
            barraQi.fillAmount = 0;

            var derrota = Panel(lienzo.transform, "Derrota", new Vector2(.5f, .5f), Vector2.zero, new Vector2(600, 300), Color.white);
            ConMarco(derrota, "Marco", new Vector4(70, 70, 70, 70), 1.6f);
            Texto(derrota.transform, "Titulo", "Inténtalo de nuevo", 38, Crema, new Vector2(0, 70), new Vector2(520, 50), TextAnchor.MiddleCenter);
            var reintentar = BotonCon(derrota.transform, "Reintentar  (Enter)", new Vector2(0, -10));
            var menu = BotonCon(derrota.transform, "Volver al mapa  (Esc)", new Vector2(0, -80));
            UnityEventTools.AddPersistentListener(reintentar.onClick, new UnityAction(hud.Reintentar));
            UnityEventTools.AddPersistentListener(menu.onClick, new UnityAction(hud.IrAlMenu));
            derrota.SetActive(false);

            var pausa = Panel(lienzo.transform, "Pausa", new Vector2(.5f, .5f), Vector2.zero, new Vector2(600, 360), Color.white);
            ConMarco(pausa, "Marco", new Vector4(70, 70, 70, 70), 1.6f);
            Texto(pausa.transform, "Titulo", "Pausa", 40, Crema, new Vector2(0, 110), new Vector2(520, 50), TextAnchor.MiddleCenter);
            var seguir = BotonCon(pausa.transform, "Continuar  (Esc)", new Vector2(0, 30));
            var repetir = BotonCon(pausa.transform, "Reiniciar nivel", new Vector2(0, -40));
            var mapa = BotonCon(pausa.transform, "Volver al mapa", new Vector2(0, -110));
            UnityEventTools.AddPersistentListener(seguir.onClick, new UnityAction(hud.Continuar));
            UnityEventTools.AddPersistentListener(repetir.onClick, new UnityAction(hud.Reintentar));
            UnityEventTools.AddPersistentListener(mapa.onClick, new UnityAction(hud.IrAlMenu));
            pausa.SetActive(false);

            Referencias(hud, ("textoVidas", vidas), ("textoPuntaje", puntaje), ("textoTiempo", tiempo), ("panelDerrota", derrota), ("panelPausa", pausa), ("marcoQi", marcoQi), ("barraQi", barraQi),
                ("vidaLlena", llena), ("vidaVacia", CargarUI("VidaVacia")));
            var datosHud = new SerializedObject(hud);
            var lista = datosHud.FindProperty("iconosVidas");
            lista.arraySize = iconos.Length;
            for (int i = 0; i < iconos.Length; i++) lista.GetArrayElementAtIndex(i).objectReferenceValue = iconos[i];
            datosHud.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.SaveAsPrefabAsset(lienzo, RutaHud);
            Object.DestroyImmediate(lienzo);
        }

        static void CrearMenu()
        {
            var escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Camara(Oscuro);
            Musica("Menu");
            Eventos();
            var lienzo = Lienzo("Menu");
            var menu = lienzo.AddComponent<MenuPrincipal>();
            Fondo(lienzo.transform, "FondoMenu");
            var principal = Grupo(lienzo.transform, "Principal");
            Sombra(Texto(principal, "Titulo", "MONTE HUA", 80, Rosa, new Vector2(0, 250), new Vector2(900, 90), TextAnchor.MiddleCenter));
            var rama = Panel(principal, "Rama", new Vector2(.5f, .5f), new Vector2(0, 190), new Vector2(520, 121), Color.white).GetComponent<Image>();
            rama.sprite = CargarUI("Rama");
            Sombra(Texto(principal, "Subtitulo", "La senda del ciruelo", 28, Crema, new Vector2(0, 135), new Vector2(900, 40), TextAnchor.MiddleCenter));
            var jugar = BotonCon(principal, "Nueva partida", new Vector2(0, 60));
            var continuar = BotonCon(principal, "Continuar", new Vector2(0, -10));
            var creditos = BotonCon(principal, "Créditos", new Vector2(0, -80));
            var salir = BotonCon(principal, "Salir", new Vector2(0, -150));

            // Prólogo: unas páginas cortas antes del mapa.
            var historia = Grupo(lienzo.transform, "Historia");
            var velo = Panel(historia, "Velo", new Vector2(.5f, .5f), Vector2.zero, Vector2.zero, new Color(.05f, .03f, .07f, .72f));
            Estirar(velo);
            var hojaHistoria = Panel(historia, "Marco", new Vector2(.5f, .5f), new Vector2(0, 10), new Vector2(980, 470), Color.white);
            ConMarco(hojaHistoria, "Marco", new Vector4(70, 70, 70, 70), 1.2f);
            Sombra(Texto(historia, "Titulo", "El regreso del Monte Hua", 44, Rosa, new Vector2(0, 290), new Vector2(900, 60), TextAnchor.MiddleCenter));
            var textoHistoria = Texto(hojaHistoria.transform, "Texto", "", 27, Crema, new Vector2(0, 30), new Vector2(820, 320), TextAnchor.MiddleCenter);
            textoHistoria.horizontalOverflow = HorizontalWrapMode.Wrap;
            textoHistoria.lineSpacing = 1.15f;
            var pagina = Texto(hojaHistoria.transform, "Pagina", "", 17, Rosa, new Vector2(0, -190), new Vector2(820, 30), TextAnchor.MiddleCenter);
            var seguir = BotonCon(historia, "Seguir", new Vector2(0, -290));

            // Mapa del camino: los tres niveles con su estado.
            var mapa = Grupo(lienzo.transform, "Mapa");
            var veloMapa = Panel(mapa, "Velo", new Vector2(.5f, .5f), Vector2.zero, Vector2.zero, new Color(.05f, .03f, .07f, .55f));
            Estirar(veloMapa);
            Sombra(Texto(mapa, "Titulo", "El camino a la cima", 50, Rosa, new Vector2(0, 300), new Vector2(900, 60), TextAnchor.MiddleCenter));
            var textoMapa = Texto(mapa, "Mensaje", "", 21, Crema, new Vector2(0, 238), new Vector2(1200, 60), TextAnchor.MiddleCenter);
            textoMapa.horizontalOverflow = HorizontalWrapMode.Wrap;
            Sombra(textoMapa);
            string[] nombres = { "1 · El patio", "2 · El acantilado", "3 · La cima" };
            string[] detalles =
            {
                "Rompe los nueve sellos del ciruelo\ny esquiva sus ondas.",
                "Plataformas, púas y emboscadas\nhasta el sendero de la cima.",
                "Duelo contra el campeón\nde la secta azul.",
            };
            var estados = new Text[3];
            var botones = new Button[3];
            for (int i = 0; i < 3; i++)
            {
                var carta = Panel(mapa, "Nivel " + (i + 1), new Vector2(.5f, .5f), new Vector2(-400 + i * 400, -10), new Vector2(360, 380), Color.white);
                ConMarco(carta, "Marco", new Vector4(70, 70, 70, 70), 1.6f);
                Texto(carta.transform, "Nombre", nombres[i], 28, Rosa, new Vector2(0, 130), new Vector2(320, 40), TextAnchor.MiddleCenter);
                Texto(carta.transform, "Detalle", detalles[i], 19, Crema, new Vector2(0, 60), new Vector2(320, 70), TextAnchor.MiddleCenter);
                estados[i] = Texto(carta.transform, "Estado", "", 20, Crema, new Vector2(0, -30), new Vector2(320, 60), TextAnchor.MiddleCenter);
                botones[i] = BotonCon(carta.transform, "Jugar", new Vector2(0, -125));
                botones[i].GetComponent<RectTransform>().sizeDelta = new Vector2(260, 58);
                UnityEventTools.AddIntPersistentListener(botones[i].onClick, menu.EntrarNivel, i);
            }
            var atras = BotonCon(mapa, "Menú principal  (Esc)", new Vector2(0, -300));

            var panel = Panel(lienzo.transform, "Creditos", new Vector2(.5f, .5f), Vector2.zero, new Vector2(1408, 792), Color.white);
            Estirar(panel);
            panel.GetComponent<Image>().sprite = CargarUI("FondoCreditos");
            Texto(panel.transform, "Titulo", "Créditos", 42, new Color(.6f, .18f, .28f), new Vector2(0, 200), new Vector2(820, 50), TextAnchor.MiddleCenter);
            Texto(panel.transform, "Texto",
                "Proyecto final · Lenguajes de Programación · UEES\n\n"
                + "Nivel 1 (el patio) y Nivel 2 (el acantilado): Mateo Chávez\n"
                + "Nivel final (la cima y el duelo con el jefe): Jeremy Llerena\n"
                + "Historia inspirada en el manhwa Return of the Mount Hua Sect\n\n"
                + "Fondo del valle y sprites de Chung Myung: arte del Nivel 1\n"
                + "Enemigos, acantilado, efectos e interfaz: arte hecho para este juego\n"
                + "Sonidos: Kenney.nl (CC0) · Música original del juego\n"
                + "Fuente: LegacyRuntime de Unity",
                21, Tinta, new Vector2(0, 0), new Vector2(820, 320), TextAnchor.UpperCenter);
            var volver = BotonCon(panel.transform, "Volver  (Esc)", new Vector2(0, -230));

            UnityEventTools.AddPersistentListener(jugar.onClick, new UnityAction(menu.Jugar));
            UnityEventTools.AddPersistentListener(continuar.onClick, new UnityAction(menu.Continuar));
            UnityEventTools.AddBoolPersistentListener(creditos.onClick, menu.MostrarCreditos, true);
            UnityEventTools.AddPersistentListener(salir.onClick, new UnityAction(menu.Salir));
            UnityEventTools.AddBoolPersistentListener(volver.onClick, menu.MostrarCreditos, false);
            UnityEventTools.AddPersistentListener(seguir.onClick, new UnityAction(menu.SiguientePagina));
            UnityEventTools.AddPersistentListener(atras.onClick, new UnityAction(menu.VolverAlMenu));
            Referencias(menu, ("botonContinuar", continuar), ("panelCreditos", panel), ("panelPrincipal", principal.gameObject),
                ("panelHistoria", historia.gameObject), ("textoHistoria", textoHistoria), ("textoPagina", pagina),
                ("panelMapa", mapa.gameObject), ("textoMapa", textoMapa));
            Lista(menu, "estadosNiveles", estados);
            Lista(menu, "botonesNiveles", botones);
            EditorSceneManager.SaveScene(escena, Escenas + "Menu.unity");
        }

        static void CrearFinal()
        {
            var escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Camara(Oscuro);
            Musica("Menu");
            Eventos();
            var lienzo = Lienzo("Final");
            var final = lienzo.AddComponent<PantallaFinal>();
            Fondo(lienzo.transform, "FondoFinal");
            var hoja = Panel(lienzo.transform, "Marco", new Vector2(.5f, .5f), new Vector2(0, 0), new Vector2(880, 420), Color.white);
            ConMarco(hoja, "Marco", new Vector4(70, 70, 70, 70), 1.2f);
            Sombra(Texto(lienzo.transform, "Titulo", "El Monte Hua ha vuelto", 56, Rosa, new Vector2(0, 300), new Vector2(900, 70), TextAnchor.MiddleCenter));
            var resumen = Texto(lienzo.transform, "Resumen", "", 26, Crema, new Vector2(0, 20), new Vector2(800, 360), TextAnchor.UpperCenter);
            var volver = BotonCon(lienzo.transform, "Volver al menú", new Vector2(0, -275));
            UnityEventTools.AddPersistentListener(volver.onClick, new UnityAction(final.VolverAlMenu));
            Referencias(final, ("textoResumen", resumen));
            EditorSceneManager.SaveScene(escena, Escenas + "Final.unity");
        }

        internal static Sprite Bloque()
        {
            if (!File.Exists(RutaBloque))
            {
                var textura = new Texture2D(4, 4);
                textura.SetPixels(Enumerable.Repeat(Color.white, 16).ToArray());
                File.WriteAllBytes(RutaBloque, textura.EncodeToPNG());
                Object.DestroyImmediate(textura);
                AssetDatabase.ImportAsset(RutaBloque);
                var importador = (TextureImporter)AssetImporter.GetAtPath(RutaBloque);
                importador.textureType = TextureImporterType.Sprite;
                importador.spriteImportMode = SpriteImportMode.Single;
                importador.spritePixelsPerUnit = 4;
                importador.filterMode = FilterMode.Point;
                importador.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(RutaBloque);
        }

        internal static Camera Camara(Color fondo)
        {
            var camara = new GameObject("Main Camera") { tag = "MainCamera" }.AddComponent<Camera>();
            camara.gameObject.AddComponent<AudioListener>();
            camara.clearFlags = CameraClearFlags.SolidColor;
            camara.backgroundColor = fondo;
            camara.transform.position = new Vector3(0, 0, -10);
            return camara;
        }

        internal static void Musica(string pista)
        {
            var objeto = new GameObject("Musica");
            objeto.AddComponent<AudioSource>().playOnAwake = false;
            var datos = new SerializedObject(objeto.AddComponent<MonteHua.Musica>());
            datos.FindProperty("pista").stringValue = pista;
            datos.ApplyModifiedPropertiesWithoutUndo();
        }

        internal static void Eventos()
        {
            var eventos = new GameObject("EventSystem");
            eventos.AddComponent<EventSystem>();
            eventos.AddComponent<StandaloneInputModule>();
        }

        internal static GameObject Lienzo(string nombre)
        {
            var lienzo = new GameObject(nombre, typeof(RectTransform));
            lienzo.AddComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var escala = lienzo.AddComponent<CanvasScaler>();
            escala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            escala.referenceResolution = new Vector2(1408, 792);
            escala.matchWidthOrHeight = .5f;
            lienzo.AddComponent<GraphicRaycaster>();
            return lienzo;
        }

        internal static GameObject Panel(Transform padre, string nombre, Vector2 ancla, Vector2 posicion, Vector2 tamano, Color color)
        {
            var panel = new GameObject(nombre, typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(padre, false);
            var rect = panel.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = ancla;
            rect.anchoredPosition = posicion;
            rect.sizeDelta = tamano;
            panel.GetComponent<Image>().color = color;
            return panel;
        }

        internal static Text Texto(Transform padre, string nombre, string contenido, int tamano, Color color, Vector2 posicion, Vector2 caja,
            TextAnchor alineacion = TextAnchor.MiddleLeft)
        {
            var objeto = new GameObject(nombre, typeof(RectTransform), typeof(Text));
            objeto.transform.SetParent(padre, false);
            var rect = objeto.GetComponent<RectTransform>();
            rect.anchoredPosition = posicion;
            rect.sizeDelta = caja;
            var texto = objeto.GetComponent<Text>();
            texto.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            texto.text = contenido;
            texto.fontSize = tamano;
            texto.fontStyle = FontStyle.Bold;
            texto.color = color;
            texto.alignment = alineacion;
            texto.horizontalOverflow = HorizontalWrapMode.Overflow;
            texto.verticalOverflow = VerticalWrapMode.Overflow;
            return texto;
        }

        internal static Button BotonCon(Transform padre, string contenido, Vector2 posicion)
        {
            var objeto = Panel(padre, "Boton " + contenido, new Vector2(.5f, .5f), posicion, new Vector2(320, 58), Color.white);
            ConMarco(objeto, "Boton", new Vector4(110, 40, 110, 40), 2.6f);
            var boton = objeto.AddComponent<Button>();
            boton.transition = Selectable.Transition.SpriteSwap;
            var activo = CargarUI("BotonActivo", new Vector4(110, 40, 110, 40));
            boton.spriteState = new SpriteState { highlightedSprite = activo, selectedSprite = activo, pressedSprite = activo };
            Texto(objeto.transform, "Texto", contenido, 24, Crema, Vector2.zero, new Vector2(300, 50), TextAnchor.MiddleCenter);
            return boton;
        }

        // Importa una imagen como sprite con su pivote y bordes para estirarla sin deformar las esquinas.
        internal static Sprite CargarSprite(string ruta, float pixelesPorUnidad, Vector2 pivote, Vector4 borde = default)
        {
            var importador = (TextureImporter)AssetImporter.GetAtPath(ruta);
            if (!importador)
            {
                AssetDatabase.ImportAsset(ruta);
                importador = (TextureImporter)AssetImporter.GetAtPath(ruta);
            }
            importador.textureType = TextureImporterType.Sprite;
            importador.spriteImportMode = SpriteImportMode.Single;
            importador.spritePixelsPerUnit = pixelesPorUnidad;
            var ajustes = new TextureImporterSettings();
            importador.ReadTextureSettings(ajustes);
            ajustes.spriteAlignment = (int)SpriteAlignment.Custom;
            ajustes.spritePivot = pivote;
            ajustes.spriteMeshType = SpriteMeshType.FullRect;
            ajustes.spriteBorder = borde;
            importador.SetTextureSettings(ajustes);
            importador.filterMode = FilterMode.Bilinear;
            importador.wrapMode = TextureWrapMode.Clamp;
            importador.mipmapEnabled = false;
            importador.alphaIsTransparency = true;
            importador.maxTextureSize = 4096;
            importador.textureCompression = TextureImporterCompression.CompressedHQ;
            importador.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(ruta);
        }

        internal static Sprite CargarUI(string nombre, Vector4 borde = default) =>
            CargarSprite(ArteUI + nombre + ".png", 100, new Vector2(.5f, .5f), borde);

        // Pone una imagen con bordes que se estira al tamaño del panel.
        static void ConMarco(GameObject panel, string nombre, Vector4 borde, float reduccion)
        {
            var imagen = panel.GetComponent<Image>();
            imagen.sprite = CargarUI(nombre, borde);
            imagen.type = Image.Type.Sliced;
            imagen.pixelsPerUnitMultiplier = reduccion;
        }

        static void Estirar(GameObject objeto)
        {
            var rect = objeto.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = Vector2.zero;
        }

        static void Fondo(Transform lienzo, string nombre)
        {
            var fondo = Panel(lienzo, "Fondo", new Vector2(.5f, .5f), Vector2.zero, Vector2.zero, Color.white);
            Estirar(fondo);
            var imagen = fondo.GetComponent<Image>();
            imagen.sprite = CargarUI(nombre);
            var ajuste = fondo.AddComponent<AspectRatioFitter>();
            ajuste.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            ajuste.aspectRatio = 16f / 9f;
        }

        // Contenedor a pantalla completa para mostrar u ocultar un grupo de elementos.
        static Transform Grupo(Transform padre, string nombre)
        {
            var grupo = new GameObject(nombre, typeof(RectTransform));
            grupo.transform.SetParent(padre, false);
            Estirar(grupo);
            return grupo.transform;
        }

        static void Lista(Object componente, string campo, Object[] valores)
        {
            var datos = new SerializedObject(componente);
            var lista = datos.FindProperty(campo);
            lista.arraySize = valores.Length;
            for (int i = 0; i < valores.Length; i++) lista.GetArrayElementAtIndex(i).objectReferenceValue = valores[i];
            datos.ApplyModifiedPropertiesWithoutUndo();
        }

        internal const string Controles =
            "A / D  moverse      Espacio  saltar      Shift  dash\n"
            + "Clic izquierdo  tajo      W / S + clic  tajo arriba / abajo (en el aire, rebota)\n"
            + "Mantener clic derecho  curarse con Qi      Esc  pausa";

        // Tarjeta de inicio del nivel, objetivo arriba y avisos abajo.
        internal static void Intro(string titulo, string historia, string objetivo, string objetivoCorto, string controles = Controles)
        {
            var lienzo = Lienzo("Intro del nivel");
            lienzo.GetComponent<Canvas>().sortingOrder = 20;
            var intro = lienzo.AddComponent<IntroNivel>();

            var marcoObjetivo = Panel(lienzo.transform, "Objetivo", new Vector2(.5f, 1), new Vector2(0, -50), new Vector2(560, 52), Color.white);
            ConMarco(marcoObjetivo, "BarraMarco", new Vector4(45, 20, 45, 20), 1.4f);
            var textoObjetivo = Texto(marcoObjetivo.transform, "Texto", objetivoCorto, 19, Crema, Vector2.zero, new Vector2(520, 40), TextAnchor.MiddleCenter);
            Sombra(textoObjetivo);

            var marcoAviso = Panel(lienzo.transform, "Aviso", new Vector2(.5f, 0), new Vector2(0, 130), new Vector2(940, 70), Color.white);
            ConMarco(marcoAviso, "Marco", new Vector4(70, 70, 70, 70), 2.6f);
            var textoAviso = Texto(marcoAviso.transform, "Texto", "", 20, Crema, Vector2.zero, new Vector2(880, 56), TextAnchor.MiddleCenter);
            textoAviso.horizontalOverflow = HorizontalWrapMode.Wrap;

            var panel = Panel(lienzo.transform, "Tarjeta", new Vector2(.5f, .5f), Vector2.zero, Vector2.zero, new Color(.05f, .03f, .07f, .8f));
            Estirar(panel);
            var hoja = Panel(panel.transform, "Marco", new Vector2(.5f, .5f), new Vector2(0, -10), new Vector2(1060, 560), Color.white);
            ConMarco(hoja, "Marco", new Vector4(70, 70, 70, 70), 1.2f);
            Sombra(Texto(panel.transform, "Titulo", titulo, 44, Rosa, new Vector2(0, 320), new Vector2(1100, 60), TextAnchor.MiddleCenter));
            var textoHistoria = Texto(hoja.transform, "Historia", historia, 23, Crema, new Vector2(0, 175), new Vector2(920, 110), TextAnchor.MiddleCenter);
            textoHistoria.horizontalOverflow = HorizontalWrapMode.Wrap;
            textoHistoria.fontStyle = FontStyle.Italic;
            Texto(hoja.transform, "Meta titulo", "OBJETIVO", 18, Rosa, new Vector2(0, 85), new Vector2(920, 30), TextAnchor.MiddleCenter);
            var textoMeta = Texto(hoja.transform, "Meta", objetivo, 23, Crema, new Vector2(0, 45), new Vector2(920, 60), TextAnchor.MiddleCenter);
            textoMeta.horizontalOverflow = HorizontalWrapMode.Wrap;
            Texto(hoja.transform, "Controles titulo", "CONTROLES", 18, Rosa, new Vector2(0, -25), new Vector2(920, 30), TextAnchor.MiddleCenter);
            Texto(hoja.transform, "Controles", controles, 20, Crema, new Vector2(0, -95), new Vector2(940, 100), TextAnchor.MiddleCenter).lineSpacing = 1.2f;
            Texto(hoja.transform, "Empezar", "Clic, Espacio o Enter para empezar", 20, Rosa, new Vector2(0, -210), new Vector2(920, 30), TextAnchor.MiddleCenter);

            Referencias(intro, ("panel", panel), ("marcoObjetivo", marcoObjetivo), ("textoObjetivo", textoObjetivo),
                ("marcoAviso", marcoAviso), ("textoAviso", textoAviso));
        }

        static void Sombra(Text texto)
        {
            var sombra = texto.gameObject.AddComponent<Outline>();
            sombra.effectColor = new Color(.1f, .05f, .08f, .85f);
            sombra.effectDistance = new Vector2(2, -2);
        }

        internal static void Referencias(Object componente, params (string campo, Object valor)[] valores)
        {
            var datos = new SerializedObject(componente);
            foreach (var (campo, valor) in valores) datos.FindProperty(campo).objectReferenceValue = valor;
            datos.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
