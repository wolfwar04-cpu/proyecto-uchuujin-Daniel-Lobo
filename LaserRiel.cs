using System;
using System.Numerics;
using Raylib_cs;

namespace Uchuujin
{
    class LaserRiel
    {
        public Vector2 InicioLocal;
        public Vector2 FinLocal;
        public Color ColorHaz;
        public int Danio;
        public bool EsHorizontal;

        public LaserRiel(Vector2 inicioLocal, Vector2 finLocal, Color colorHaz, int danio, bool esHorizontal)
        {
            InicioLocal = inicioLocal;
            FinLocal = finLocal;
            ColorHaz = colorHaz;
            Danio = danio;
            EsHorizontal = esHorizontal;
        }

        public void ObtenerSegmentoMundo(Vector2 posJefe, float escala, out Vector2 inicio, out Vector2 fin)
        {
            inicio = posJefe + InicioLocal * escala;
            fin = posJefe + FinLocal * escala;
        }

        public static float DistanciaPuntoASegmento(Vector2 p, Vector2 a, Vector2 b)
        {
            Vector2 ab = b - a;
            float lenSq = ab.LengthSquared();
            if (lenSq <= 0.0001f)
                return Vector2.Distance(p, a);

            float t = Math.Clamp(Vector2.Dot(p - a, ab) / lenSq, 0f, 1f);
            Vector2 proyeccion = a + ab * t;
            return Vector2.Distance(p, proyeccion);
        }

        public bool ColisionaConCirculo(Vector2 posJefe, float escala, Vector2 centro, float radio)
        {
            ObtenerSegmentoMundo(posJefe, escala, out Vector2 inicio, out Vector2 fin);
            return DistanciaPuntoASegmento(centro, inicio, fin) <= radio;
        }

        public void ResolverBloqueoCirculo(Vector2 posJefe, float escala, ref Vector2 posCirculo, ref Vector2 velCirculo, float radio)
        {
            ObtenerSegmentoMundo(posJefe, escala, out Vector2 inicio, out Vector2 fin);
            Vector2 ab = fin - inicio;
            float lenSq = ab.LengthSquared();
            Vector2 masCercano = lenSq <= 0.0001f
                ? inicio
                : inicio + ab * Math.Clamp(Vector2.Dot(posCirculo - inicio, ab) / lenSq, 0f, 1f);

            Vector2 delta = posCirculo - masCercano;
            float distSq = delta.LengthSquared();
            if (distSq >= radio * radio)
                return;

            float dist = MathF.Sqrt(distSq);
            Vector2 normal = dist > 0.0001f
                ? delta / dist
                : (EsHorizontal
                    ? new Vector2(0f, posCirculo.Y < masCercano.Y ? -1f : 1f)
                    : new Vector2(posCirculo.X < masCercano.X ? -1f : 1f, 0f));

            float penetracion = radio - dist;
            posCirculo += normal * penetracion;

            float velHaciaBarrera = Vector2.Dot(velCirculo, -normal);
            if (velHaciaBarrera > 0f)
                velCirculo += normal * velHaciaBarrera;
        }

        public void Dibujar(Vector2 posJefe, float escala, float tiempoTotal, bool encendido)
        {
            ObtenerSegmentoMundo(posJefe, escala, out Vector2 inicio, out Vector2 fin);

            float radioTope = 5.2f * escala;

            if (encendido)
            {
                float pulso = 0.85f + 0.15f * MathF.Sin(tiempoTotal * 32f);
                Raylib.DrawLineEx(inicio, fin, 13f * escala * pulso, Raylib.Fade(ColorHaz, 0.25f));
                Raylib.DrawLineEx(inicio, fin, 7f * escala * pulso, Raylib.Fade(ColorHaz, 0.72f));
                Raylib.DrawLineEx(inicio, fin, 3f * escala, Color.White);
            }

            Raylib.DrawCircleV(inicio, radioTope, new Color(60, 70, 80, 255));
            Raylib.DrawCircleV(fin, radioTope, new Color(60, 70, 80, 255));
            Raylib.DrawCircleLines((int)inicio.X, (int)inicio.Y, radioTope, Color.White);
            Raylib.DrawCircleLines((int)fin.X, (int)fin.Y, radioTope, Color.White);
        }
    }
}