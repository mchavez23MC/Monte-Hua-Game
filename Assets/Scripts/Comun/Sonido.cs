using System.Collections.Generic;
using UnityEngine;

namespace MonteHua
{
    // Toca los efectos de sonido que están en Resources/Sonidos.
    public static class Sonido
    {
        static readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
        static AudioSource fuente;

        public static void Tocar(string nombre, float volumen = 1f)
        {
            if (!fuente)
            {
                var objeto = new GameObject("Sonidos");
                Object.DontDestroyOnLoad(objeto);
                fuente = objeto.AddComponent<AudioSource>();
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
