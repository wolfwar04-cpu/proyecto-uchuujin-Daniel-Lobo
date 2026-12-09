using System;
using System.Numerics;
using Raylib_cs;

namespace Uchuujin
{
    class ItemCuracion
    {
        public Vector2 Posicion;
        public int Curacion;
        public float Tamanio = 28.6f;
        public bool Activo = true;

        public ItemCuracion(Vector2 posicion, int curacion)
        {
            Posicion = posicion;
            Curacion = curacion;
        }

        public void Dibujar(float tiempoTotal)
        {
            float pulso = 1f + MathF.Sin(tiempoTotal * 5f) * 0.1f;
            float r = (Tamanio * 0.5f) * pulso;

            Raylib.DrawCircleV(Posicion, r + 4.4f, Raylib.Fade(new Color(40, 230, 120, 255), 0.28f));
            Raylib.DrawCircleV(Posicion, r, new Color(24, 178, 92, 255));
            Raylib.DrawCircleLines((int)Posicion.X, (int)Posicion.Y, r, Color.White);

            float brazo = r * 0.55f;
            float grosor = 4.4f;
            Raylib.DrawRectangle((int)(Posicion.X - grosor / 2f), (int)(Posicion.Y - brazo), (int)grosor, (int)(brazo * 2f), Color.White);
            Raylib.DrawRectangle((int)(Posicion.X - brazo), (int)(Posicion.Y - grosor / 2f), (int)(brazo * 2f), (int)grosor, Color.White);
        }
    }
}