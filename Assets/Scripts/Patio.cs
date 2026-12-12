using UnityEngine;

namespace MonteHua
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class Patio : MonoBehaviour
    {
        [SerializeField] Camera stageCamera = null;
        [SerializeField] Sprite[] frames = null;
        [SerializeField] bool startInPractice = false;
        [SerializeField] bool startInSolo = false;
        readonly Dojo game = new Dojo();
        SpriteRenderer hero;
        Garden garden;
        Muestrario muestrario;
        Cinematica movies;
        bool paused;
        float fit;
        Vector2 margin;
        GUIStyle label;

        void Awake()
        {
            if (frames == null || frames.Length != 126 || System.Array.Exists(frames, s => !s) || !stageCamera)
            {
                Debug.LogError("Faltan referencias en la escena. Usa Monte Hua > Verificar proyecto.");
                enabled = false;
                return;
            }
            hero = GetComponent<SpriteRenderer>();
            movies = new Cinematica(gameObject);
            SetMode(startInSolo && !startInPractice, startInPractice);
            Present();
        }

        void SetMode(bool solo, bool practice)
        {
            paused = false;
            if (solo)
            {
                garden?.Dispose();
                garden = null;
                muestrario = new Muestrario();
                game.ResetSolo();
            }
            else
            {
                muestrario = null;
                garden = garden ?? new Garden();
                garden.Clear();
                game.Reset(practice);
            }
        }

        static Controls ReadKeys()
        {
            int left = Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow) ? 1 : 0;
            int right = Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow) ? 1 : 0;
            return new Controls {
                Axis = right - left,
                Sprint = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift),
                Jump = Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow),
                Dash = Input.GetKeyDown(KeyCode.L) || Input.GetKeyDown(KeyCode.X),
                Punch = Input.GetKeyDown(KeyCode.J),
                Special = Input.GetKeyDown(KeyCode.K) || Input.GetKeyDown(KeyCode.I)
            };
        }

        void Update()
        {
            if (movies.Busy)
            {
                movies.Update(Input.GetKeyDown(KeyCode.Escape));
                return;
            }
            if (Input.GetKeyDown(KeyCode.F2))
            {
                SetMode(muestrario == null, false);
            }
            else if (muestrario == null && (Input.GetKeyDown(KeyCode.R) || Input.GetKeyDown(KeyCode.T)))
            {
                SetMode(false, Input.GetKeyDown(KeyCode.T) ? !game.Practice : game.Practice);
            }
            if (muestrario == null && Input.GetKeyDown(KeyCode.Escape) && !game.Finished()) paused = !paused;
            if (!paused && !game.Finished())
            {
                double previous = game.Clock;
                Controls keys = ReadKeys();
                Move previousState = game.State;
                game.Tick(Time.deltaTime, keys);
                if (keys.Special && game.State == Move.Bloom && previousState != Move.Bloom)
                    movies.Begin(Input.GetKeyDown(KeyCode.I), game.Face < 0);
                if (muestrario != null)
                    muestrario.UpdatePreview(game, keys, Input.GetKeyDown(KeyCode.Tab));
                garden?.Advance(game, (float)(game.Clock - previous));
            }
            Present();
        }

        void Present()
        {
            fit = Mathf.Min(Screen.width / 1408f, Screen.height / 792f);
            margin = new Vector2((Screen.width-1408*fit)/2, (Screen.height-792*fit)/2);
            stageCamera.orthographicSize = Screen.height / (200 * Mathf.Max(fit, .001f));
            stageCamera.transform.position = new Vector3((704+(float)game.CameraLeft) / 100, 2.54f, -10);
            transform.position = new Vector3((float)game.X / 100, (float)game.DisplayHeight() / 100, 0);
            float size = game.State == Move.Run ? .562f : .585f;
            transform.localScale = new Vector3(size,size,1);
            hero.sprite = frames[muestrario?.SpriteIndex(game) ?? game.SpriteIndex()];
            hero.flipX = game.Face < 0;
            hero.color = new Color(1,1,1,game.Immunity > 0 && Mathf.Sin((float)game.Clock*32)>0 ? .56f : 1f);
            garden?.Draw(game,frames);
        }

        static readonly Color Dark = new Color(.092f,.06f,.125f,.92f);
        static readonly Color Rose = new Color(1,.54f,.65f);
        static readonly Color Cream = new Color(1,.94f,.87f);
        void Box(float x,float y,float w,float h,Color color)
        {
            GUI.color=color;
            GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);
            GUI.color=Color.white;
        }
        void Text(string message,float x,float y,float width,int size,Color color,TextAnchor anchor=TextAnchor.MiddleLeft)
        {
            label.alignment=anchor;
            label.fontSize=size;
            label.normal.textColor=color;
            GUI.Label(new Rect(x,y,width,size+13),message,label);
        }
        void OnGUI()
        {
            if (Event.current.type != EventType.Repaint || !hero) return;
            if (movies.Busy) { movies.Draw(); return; }
            if (label==null) label=new GUIStyle(GUI.skin.label){fontStyle=FontStyle.Bold,wordWrap=false};
            Matrix4x4 previous=GUI.matrix;
            Color original=GUI.color;
            Box(0,0,margin.x,Screen.height,Color.black);
            Box(Screen.width-margin.x,0,margin.x,Screen.height,Color.black);
            Box(0,0,Screen.width,margin.y,Color.black);
            Box(0,Screen.height-margin.y,Screen.width,margin.y,Color.black);
            GUI.matrix=Matrix4x4.TRS(margin,Quaternion.identity,new Vector3(fit,fit,1));
            if (muestrario != null)
            {
                muestrario.DrawControls(game);
                GUI.matrix=previous;
                GUI.color=original;
                return;
            }
            Box(32,28,306,82,Dark);Box(32,28,4,82,Rose);
            Text("CHUNG MYUNG",55,36,249,20,Cream);
            for(int i=0;i<5;i++)Box(57+i*51,78,45,8,i<game.Health?Rose:new Color(.42f,.32f,.42f));
            Box(1098,28,278,82,Dark);Box(1372,28,4,82,Rose);
            Text(game.Practice?"PRÁCTICA LIBRE":"PATIO DEL CIRUELO",1120,35,234,18,Cream);
            Text(game.Practice?"Sellos rotos   "+game.Seals:"Sellos   "+game.Seals+" / 3",1120,65,242,17,Rose);
            Box(0,683,1408,109,Dark);
            Text("A / D   Caminar      Shift   Correr      Espacio   Saltar      L   Dash      J   Golpe      K / I   Especiales",36,697,1090,20,Cream);
            Text("T   Cambiar modo        R   Reiniciar        Esc   Pausa        F2   Prueba libre",36,739,850,15,Rose);
            Text("DASH",1097,698,112,16,Cream);Text("ESPECIAL",1221,698,156,16,Cream);
            Box(1099,736,96,5,new Color(.35f,.27f,.32f));Box(1099,736,96*(1-(float)game.DashCooldown/.85f),5,Rose);
            Box(1223,736,138,5,new Color(.35f,.27f,.32f));Box(1223,736,138*(1-(float)game.BloomCooldown/1.65f),5,Rose);
            float tx=(float)(game.Target-game.CameraLeft);
            string hint = !game.Started ? "Acércate a la flor y usa J, K o I" :
                tx<40 ? "<   Sello a la izquierda" : tx>1368 ? "Sello a la derecha   >" :
                !game.Practice && game.NextPulse<.78 ? "¡Salta o usa el dash!" : "";
            if(hint!="" && !game.Finished() && game.Strength>0){
                Box(494,68,420,48,Dark);Text(hint,494,76,420,18,Cream,TextAnchor.MiddleCenter);
            }
            if(paused || game.Finished())
            {
                Box(0,0,1408,792,new Color(.07f,.04f,.11f,.54f));Box(427,285,554,222,Dark);
                Text("MONTE HUA",427,307,554,17,Rose,TextAnchor.MiddleCenter);
                Text(paused?"Pausa":game.State==Move.Win?"Tres sellos rotos":"Inténtalo de nuevo",427,356,554,37,Cream,TextAnchor.MiddleCenter);
                Text(paused?"Esc   Continuar":"R   Jugar otra vez      T   Práctica libre",427,438,554,17,Rose,TextAnchor.MiddleCenter);
            }
            GUI.matrix=previous;GUI.color=original;
        }
        void OnDestroy() { garden?.Dispose(); }
    }
}
