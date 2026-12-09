using Uchuujin;
using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;

namespace Uchuujin
{
    class Nave
    {
        public const float RadioColision = 20f;
        public const float RadioImpactoLaser = 22f;

        public Vector2 Posicion;
        public Vector2 Velocidad;
        public float Angulo;
        public int Vida = 1200;
        public int VidaMaxima = 1200;

        private float cooldownDisparo;
        private float tiempoInmunidad;
        private bool impulsando;

        public Nave(Vector2 posInicial)
        {
            Reiniciar(posInicial);
        }

        public void Reiniciar(Vector2 posInicial)
        {
            Posicion = posInicial;
            Velocidad = Vector2.Zero;
            Angulo = 0f;
            Vida = VidaMaxima;
            cooldownDisparo = 0f;
            tiempoInmunidad = 0f;
            impulsando = false;
        }

        public void RecibirDanio(int danio, bool aplicarInmunidad = false)
        {
            if (Vida <= 0 || tiempoInmunidad > 0f) return;
            Vida = Math.Max(0, Vida - danio);
            if (aplicarInmunidad)
                tiempoInmunidad = 0.6f;
        }

        public void Curar(int cantidad)
        {
            if (Vida <= 0) return;
            Vida = Math.Min(VidaMaxima, Vida + cantidad);
        }

        public void Actualizar(float dt, Vector2 ratonMundo, List<Laser> laseres, int anchoMundo, int altoMundo)
        {
            if (Vida <= 0) return;

            if (cooldownDisparo > 0f) cooldownDisparo -= dt;
            if (tiempoInmunidad > 0f) tiempoInmunidad -= dt;

            Vector2 dirRaton = ratonMundo - Posicion;
            if (dirRaton.LengthSquared() > 0.01f)
            {
                Angulo = MathF.Atan2(dirRaton.X, -dirRaton.Y);
            }

            impulsando = Raylib.IsKeyDown(KeyboardKey.Space);
            if (impulsando)
            {
                Vector2 frente = new Vector2(MathF.Sin(Angulo), -MathF.Cos(Angulo));
                Velocidad += frente * 1220f * dt;
                Recursos.ReproducirPropulsorJugador();
            }

            Velocidad *= MathF.Pow(0.08f, dt);
            float maxVel = 520f;
            if (Velocidad.Length() > maxVel)
                Velocidad = Vector2.Normalize(Velocidad) * maxVel;

            Posicion += Velocidad * dt;

            float limiteX = anchoMundo / 2f - 45f;
            float limiteY = altoMundo / 2f - 45f;
            Posicion.X = Math.Clamp(Posicion.X, -limiteX, limiteX);
            Posicion.Y = Math.Clamp(Posicion.Y, -limiteY, limiteY);

            if (Raylib.IsMouseButtonDown(MouseButton.Left) && cooldownDisparo <= 0f)
            {
                Vector2 frente = new Vector2(MathF.Sin(Angulo), -MathF.Cos(Angulo));
                laseres.Add(new Laser(Posicion + frente * 36.4f, Angulo, 880f, 25, true, new Color(255, 24, 38, 255)));
                Recursos.ReproducirSonido(Recursos.SonidoDisparoJugador);
                cooldownDisparo = 0.16f;
            }
        }

        public static void DibujarModeloNave(Vector2 pos, float angulo, float escala, bool impulsando, float tiempoTotal, float grosorBorde = 1.5f)
        {
            float anchoSprite = 286f * escala;
            if (impulsando)
            {
                Vector2 atras = new Vector2(-MathF.Sin(angulo), MathF.Cos(angulo));
                Recursos.DibujarLlamaEstilizada(
                    pos + atras * (108f * escala),
                    angulo,
                    42f * escala,
                    64f * escala,
                    tiempoTotal,
                    new Color(245, 132, 34, 255)
                );
            }
            Recursos.DibujarSpriteConAspecto(Recursos.NaveJugador, pos, anchoSprite, angulo * (180f / MathF.PI), Color.White);
        }

        public void Dibujar(float tiempoTotal)
        {
            if (Vida <= 0) return;

            Color tinte = (tiempoInmunidad > 0f && ((int)(tiempoTotal * 20) % 2 == 0))
                ? Raylib.Fade(Color.White, 0.45f)
                : Color.White;

            if (impulsando)
            {
                Vector2 atras = new Vector2(-MathF.Sin(Angulo), MathF.Cos(Angulo));
                Recursos.DibujarLlamaEstilizada(
                    Posicion + atras * 26f,
                    Angulo,
                    13f,
                    19f,
                    tiempoTotal,
                    new Color(245, 132, 34, 255)
                );
            }

            Recursos.DibujarSpriteConAspecto(Recursos.NaveJugador, Posicion, 78.26f, Angulo * (180f / MathF.PI), tinte);
        }
    }
}