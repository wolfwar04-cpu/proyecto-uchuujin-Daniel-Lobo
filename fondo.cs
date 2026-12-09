using System;
using System.Numerics;
using Raylib_cs;

namespace Uchuujin
{
    class Fondo
    {
        private struct Estrella
        {
            public Vector2 Posicion;
            public float Tamano;
            public float OpacidadBase;
            public float VelocidadParpadeo;
            public float Fase;
        }

        private readonly Estrella[] estrellas;
        private readonly int anchoMundo;
        private readonly int altoMundo;
        private float tiempo;

        public Fondo(int anchoMundo, int altoMundo, int cantidadEstrellas)
        {
            this.anchoMundo = anchoMundo;
            this.altoMundo = altoMundo;
            estrellas = new Estrella[cantidadEstrellas];

            Random rnd = new Random(42);
            for (int i = 0; i < cantidadEstrellas; i++)
            {
                estrellas[i] = new Estrella
                {
                    Posicion = new Vector2(
                        rnd.Next(-anchoMundo / 2, anchoMundo / 2),
                        rnd.Next(-altoMundo / 2, altoMundo / 2)
                    ),
                    Tamano = rnd.Next(1, 4) * 1.1f,
                    OpacidadBase = 0.35f + (float)rnd.NextDouble() * 0.65f,
                    VelocidadParpadeo = 1.2f + (float)rnd.NextDouble() * 3.0f,
                    Fase = (float)(rnd.NextDouble() * Math.PI * 2)
                };
            }
        }

        public void Actualizar(float tiempoTotal)
        {
            tiempo = tiempoTotal;
        }

        public void Dibujar(Vector2 centroCamara)
        {
            float halfW = anchoMundo / 2f;
            float halfH = altoMundo / 2f;
            Raylib.DrawRectangleLinesEx(new Rectangle(-halfW, -halfH, anchoMundo, altoMundo), 3.3f, Raylib.Fade(new Color(80, 130, 200, 255), 0.35f));

            for (int i = 0; i < estrellas.Length; i++)
            {
                ref readonly Estrella e = ref estrellas[i];
                if (MathF.Abs(e.Posicion.X - centroCamara.X) > 700 || MathF.Abs(e.Posicion.Y - centroCamara.Y) > 550)
                    continue;

                float parpadeo = 0.7f + 0.3f * MathF.Sin(tiempo * e.VelocidadParpadeo + e.Fase);
                float alpha = Math.Clamp(e.OpacidadBase * parpadeo, 0.1f, 1.0f);
                Raylib.DrawRectangle((int)e.Posicion.X, (int)e.Posicion.Y, (int)Math.Ceiling(e.Tamano), (int)Math.Ceiling(e.Tamano), Raylib.Fade(Color.White, alpha));
            }
        }
    }
}