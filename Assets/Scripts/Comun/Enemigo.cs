using System;
using UnityEngine;

namespace MonteHua
{
    // Base de los enemigos de cada nivel: vida, daño y puntos al morir.
    public abstract class Enemigo : MonoBehaviour, IDaniable
    {
        [SerializeField] int vidaMaxima = 3;
        [SerializeField] int puntos = 100;
        int vida;

        public int Vida
        {
            get => vida;
            protected set => vida = Mathf.Clamp(value, 0, vidaMaxima);
        }

        public event Action<Enemigo> OnMorir;

        public bool Vivo => vida > 0;
        protected int VidaMaxima => vidaMaxima;
        public int Puntos => puntos;

        protected virtual void Awake()
        {
            vida = Mathf.Max(1, vidaMaxima);
        }

        protected virtual void Update()
        {
            if (Vivo) Actuar();
        }

        // Cada enemigo decide aquí cómo se mueve o ataca.
        protected abstract void Actuar();

        public virtual void RecibirDanio(int cantidad)
        {
            if (!Vivo || cantidad <= 0) return;
            Vida -= cantidad;
            if (!Vivo) Morir();
        }

        // Lo usa el golpe del jugador; cada enemigo decide cuánto se mueve.
        public virtual void Empujar(Vector2 fuerza) { }

        protected virtual void Morir()
        {
            AvisarMuerte();
            Destroy(gameObject);
        }

        // Suma los puntos y avisa a quien cuenta los enemigos.
        protected void AvisarMuerte()
        {
            OnMorir?.Invoke(this);
            GameManager.Instancia.SumarPuntaje(puntos);
        }
    }
}
