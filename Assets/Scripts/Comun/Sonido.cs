using System.Collections.Generic;
using UnityEngine;

namespace MonteHua
{
    // Toca los efectos de sonido que están en Resources/Sonidos.
    public static class Sonido
    {
        static readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
        static AudioSource fuente;
        static int paso;
        static readonly Dictionary<string, float> ultimo = new Dictionary<string, float>();

        public static void Paso(float volumen = .28f)
        {
            Tocar("paso" + (1 + paso++ % 3), volumen);
        }

        public static void Tocar(string nombre, float volumen = 1f)
        {
            // Evita acumular impactos idénticos de varios colliders en un mismo fotograma.
            if (ultimo.TryGetValue(nombre, out float tiempo) && Time.unscaledTime - tiempo < .045f) return;
            ultimo[nombre] = Time.unscaledTime;
            if (!fuente)
            {
                var objeto = new GameObject("Sonidos");
                Object.DontDestroyOnLoad(objeto);
                fuente = objeto.AddComponent<AudioSource>();
                fuente.playOnAwake = false;
                fuente.spatialBlend = 0f;
                fuente.volume = .7f;
                fuente.ignoreListenerPause = true;
            }
            if (!clips.TryGetValue(nombre, out AudioClip clip))
            {
                clip = Resources.Load<AudioClip>("Sonidos/" + nombre);
                clips[nombre] = clip;
            }
            if (clip) fuente.PlayOneShot(clip, volumen);
        }
    }
}
