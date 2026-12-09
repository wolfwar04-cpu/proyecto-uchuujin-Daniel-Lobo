using System;
using System.Numerics;
using Raylib_cs;

namespace Uchuujin
{
    class Laser
    {
        public Vector2 Posicion;
        public Vector2 Velocidad;
        public float Angulo;
        public int Danio;
        public bool EsDelJugador;
        public Color ColorLaser;
        public bool Activo = true;

        public Laser(Vector2 pos, float angulo, float rapidez, int danio, bool esDelJugador, Color color)
        {
            Posicion = pos;
            Angulo = angulo;
            Velocidad = new Vector2(MathF.Sin(angulo), -MathF.Cos(angulo)) * rapidez;
            Danio = danio;
            EsDelJugador = esDelJugador;
            ColorLaser = color;
        }

        public void Actualizar(float dt, int anchoMundo, int altoMundo)
        {
            Posicion += Velocidad * dt;
            float halfW = anchoMundo / 2f + 100f;
            float halfH = altoMundo / 2f + 100f;
            if (MathF.Abs(Posicion.X) > halfW || MathF.Abs(Posicion.Y) > halfH)
                Activo = false;
        }

        public void Dibujar()
        {
            Vector2 dir = new Vector2(MathF.Sin(Angulo), -MathF.Cos(Angulo));
            float mediaLongitud = EsDelJugador ? 8.6f : 7.4f;
            float grosorHalo = EsDelJugador ? 5.6f : 4.8f;
            float grosorCuerpo = EsDelJugador ? 3.2f : 2.8f;
            float grosorNucleo = EsDelJugador ? 1.4f : 1.2f;

            Vector2 inicio = Posicion - dir * mediaLongitud;
            Vector2 fin = Posicion + dir * mediaLongitud;

            Raylib.DrawLineEx(inicio, fin, grosorHalo, Raylib.Fade(ColorLaser, 0.45f));
            Raylib.DrawLineEx(inicio, fin, grosorCuerpo, ColorLaser);
            Raylib.DrawLineEx(inicio, fin, grosorNucleo, Raylib.Fade(Color.White, 0.75f));
        }
    }
}