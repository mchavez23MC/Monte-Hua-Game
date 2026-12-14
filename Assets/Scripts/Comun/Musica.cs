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
