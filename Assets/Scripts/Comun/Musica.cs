using UnityEngine;

namespace MonteHua
{
    // Música de fondo de la escena, en bucle.
    [RequireComponent(typeof(AudioSource))]
    public sealed class Musica : MonoBehaviour
    {
        [SerializeField] string pista = "Acantilado";
        [SerializeField, Range(0, 1)] float volumen = .45f;

        AudioSource fuente;

        public static Musica Actual { get; private set; }

        void Awake() { Actual = this; }

        void Start() => Cambiar(pista);

        void Update()
        {
            if (!fuente) return;
            bool atenuar = Time.timeScale == 0f || GameManager.Existe && !GameManager.Instancia.EnJuego
                && GameManager.Instancia.NivelActual >= 0;
            fuente.volume = Mathf.MoveTowards(fuente.volume, volumen * (atenuar ? .3f : 1f), Time.unscaledDeltaTime);
        }

        void OnDestroy() { if (Actual == this) Actual = null; }

        public void Cambiar(string nueva)
        {
            fuente = fuente ? fuente : GetComponent<AudioSource>();
            pista = nueva;
            fuente.Stop();
            fuente.clip = Resources.Load<AudioClip>("Musica/" + pista);
            fuente.loop = true;
            fuente.volume = volumen;
            if (fuente.clip) fuente.Play();
        }
    }
}
