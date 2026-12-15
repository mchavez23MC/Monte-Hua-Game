using System.Collections;
using UnityEngine;

namespace MonteHua
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class Patio : MonoBehaviour
    {
        [SerializeField] Camera stageCamera = null;
        [SerializeField] Sprite[] frames = null;
        readonly Dojo game = new Dojo();
        SpriteRenderer hero;
        Garden garden;
        bool paused;
        float fit;
        double distanciaPasos;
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
            garden = new Garden();
            game.Reset(false, GameManager.Instancia.Vidas);
            Present();
        }

        // Mismos controles que en el acantilado y la cima.
        static Controls ReadKeys()
        {
            int left = Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow) ? 1 : 0;
            int right = Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow) ? 1 : 0;
            return new Controls {
                Axis = right - left,
                Jump = Input.GetKeyDown(KeyCode.Space),
                Dash = Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift)
                    || Input.GetKeyDown(KeyCode.L) || Input.GetKeyDown(KeyCode.X),
                Punch = Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.J)
            };
        }

        void Update()
        {
            if (IntroNivel.Abierta || Time.timeScale <= 0f && !paused) return;
            if (Input.GetKeyDown(KeyCode.R) && !game.Finished()) GameManager.Instancia.ReintentarNivel();
            if (Input.GetKeyDown(KeyCode.Escape) && !game.Finished())
            {
                paused = !paused;
                Sonido.Tocar(paused ? "pausa" : "continuar", .6f);
                Time.timeScale = paused ? 0f : 1f;
            }
            if (!paused && !game.Finished())
            {
                double previous = game.Clock;
                Move previousState = game.State;
                int previousSeals = game.Seals;
                int previousHealth = game.Health;
                int previousStrength = game.Strength;
                bool previousWave = game.Wave;
                double previousX = game.X;
                game.Tick(Time.deltaTime, ReadKeys());
                Report(previousState, previousSeals, previousHealth);
                if (game.Seals == previousSeals && game.Strength < previousStrength) Sonido.Tocar("golpe", .6f);
                if (!previousWave && game.Wave) Sonido.Tocar("onda", .45f);
                if (game.State == Move.Walk || game.State == Move.Run)
                {
                    distanciaPasos += System.Math.Abs(game.X - previousX);
                    if (distanciaPasos >= 105) { Sonido.Paso(); distanciaPasos %= 105; }
                }
                else distanciaPasos = 0;
                garden.Advance(game, (float)(game.Clock - previous));
            }
            Present();
        }

        // Avisa al GameManager de vidas perdidas, sellos rotos y del final del reto.
        void Report(Move previousState, int previousSeals, int previousHealth)
        {
            if (game.State != previousState)
            {
                switch (game.State)
                {
                    case Move.Jump: if (previousState != Move.Dash) Sonido.Tocar("salto", .5f); break;
                    case Move.Dash: Sonido.Tocar("dash", .6f); break;
                    case Move.Fist: Sonido.Tocar("tajo", .7f); break;
                    case Move.Land: Sonido.Tocar("aterrizar", .4f); break;
                    case Move.Win: Sonido.Tocar("gong", .7f); break;
                }
            }
            if (game.Health < previousHealth)
            {
                Sonido.Tocar("danio");
                GameManager.Instancia.PerderVida(previousHealth - game.Health);
            }
            if (game.Seals > previousSeals)
            {
                GameManager.Instancia.SumarPuntaje(100 * (game.Seals - previousSeals));
                Sonido.Tocar("sello");
            }
            if (game.State == Move.Win && previousState != Move.Win) StartCoroutine(NextLevel());
        }

        IEnumerator NextLevel()
        {
            yield return new WaitForSeconds(2.5f);
            GameManager.Instancia.CompletarNivel();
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
            hero.sprite = frames[game.SpriteIndex()];
            hero.flipX = game.Face < 0;
            hero.color = new Color(1,1,1,game.Immunity > 0 && Mathf.Sin((float)game.Clock*32)>0 ? .56f : 1f);
            garden.Draw(game,frames);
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
            if (Event.current.type != EventType.Repaint || !hero || IntroNivel.Abierta) return;
            if (label==null) label=new GUIStyle(GUI.skin.label){fontStyle=FontStyle.Bold,wordWrap=false};
            Matrix4x4 previous=GUI.matrix;
            Color original=GUI.color;
            Box(0,0,margin.x,Screen.height,Color.black);
            Box(Screen.width-margin.x,0,margin.x,Screen.height,Color.black);
            Box(0,0,Screen.width,margin.y,Color.black);
            Box(0,Screen.height-margin.y,Screen.width,margin.y,Color.black);
            GUI.matrix=Matrix4x4.TRS(margin,Quaternion.identity,new Vector3(fit,fit,1));
            Box(1098,28,278,104,Dark);Box(1372,28,4,104,Rose);
            Text("PATIO DEL CIRUELO",1120,35,234,18,Cream);
            Text("Sellos   "+game.Seals+" / "+Dojo.TotalSeals,1120,65,242,17,Rose);
            Text(game.Current.Name,1120,93,242,14,Cream);
            Box(0,722,1408,70,Dark);
            Text("A / D   Moverse      Espacio   Saltar      Shift   Dash      Clic izquierdo   Tajo      R   Reiniciar      Esc   Pausa",36,738,1040,17,Cream);
            Text("DASH",1120,732,112,15,Cream);
            Box(1190,742,150,5,new Color(.35f,.27f,.32f));Box(1190,742,150*(1-(float)game.DashCooldown/.85f),5,Rose);
            float tx=(float)(game.Target-game.CameraLeft);
            string hint = !game.Started ? "Acércate al sello y golpéalo con clic izquierdo" :
                tx<40 ? "<   El siguiente sello está a la izquierda" : tx>1368 ? "El siguiente sello está a la derecha   >" :
                game.Current.Pulses && game.NextPulse<.78 ? "¡Viene una onda! Salta o usa el dash para cruzarla" :
                game.Seals==1 && game.Current.Pulses ? "Este sello lanza ondas: esquívalas y sigue golpeando" : "";
            if(hint!="" && !game.Finished() && game.Strength>0){
                Box(404,140,600,48,Dark);Text(hint,404,148,600,18,Cream,TextAnchor.MiddleCenter);
            }
            if(paused || game.State==Move.Win)
            {
                Box(0,0,1408,792,new Color(.07f,.04f,.11f,.54f));Box(427,285,554,222,Dark);
                Text("MONTE HUA",427,307,554,17,Rose,TextAnchor.MiddleCenter);
                Text(paused?"Pausa":"Nueve sellos rotos",427,356,554,37,Cream,TextAnchor.MiddleCenter);
                Text(paused?"Esc   Continuar      R   Reiniciar":"El cuerpo vuelve a responder…",427,438,554,17,Rose,TextAnchor.MiddleCenter);
            }
            GUI.matrix=previous;GUI.color=original;
        }
        void OnDestroy()
        {
            garden?.Dispose();
            if (paused) Time.timeScale = 1f;
        }
    }
}
