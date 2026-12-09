using Uchuujin;
using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;

namespace Uchuujin
{
    class TorretaJefe
    {
        public Vector2 OffsetLocal;
        public float Angulo;
        public int Nivel;
        private float cooldown;

        public TorretaJefe(Vector2 offsetLocal, int nivel)
        {
            OffsetLocal = offsetLocal;
            Nivel = nivel;
            cooldown = 3.0f;
            Angulo = nivel == 1 ? MathF.PI : 0f;
        }

        public void Actualizar(float dt, Vector2 posJefe, float escalaJefe, Nave jugador, List<Laser> laseres)
        {
            if (jugador.Vida <= 0) return;

            Vector2 posMundo = posJefe + OffsetLocal * escalaJefe;
            Vector2 dir = jugador.Posicion - posMundo;
            if (dir.LengthSquared() > 0.01f)
            {
                Angulo = MathF.Atan2(dir.X, -dir.Y) + MathF.PI;
            }

            cooldown -= dt;
            if (cooldown <= 0f && dir.Length() < 920f)
            {
                float angDisparo = MathF.Atan2(dir.X, -dir.Y);
                Vector2 frente = new Vector2(MathF.Sin(angDisparo), -MathF.Cos(angDisparo));
                Vector2 derecha = new Vector2(MathF.Cos(angDisparo), MathF.Sin(angDisparo));
                Color c = Nivel == 2
                    ? new Color(20, 165, 255, 255)
                    : (Nivel == 3 ? new Color(95, 235, 35, 255) : new Color(195, 20, 255, 255));

                float sepCanon = 7f * escalaJefe;
                Vector2 origenBala = posMundo + frente * (28f * escalaJefe);
                laseres.Add(new Laser(origenBala - derecha * sepCanon, angDisparo, 580f, 50, false, c));
                laseres.Add(new Laser(origenBala + derecha * sepCanon, angDisparo, 580f, 50, false, c));
                Recursos.ReproducirSonido(Recursos.SonidoDisparoEnemigo);
                cooldown = 3.0f;
            }
        }

        public void Dibujar(Vector2 posJefe, float escalaJefe)
        {
            Vector2 posMundo = posJefe + OffsetLocal * escalaJefe;
            Texture2D tex = Nivel == 2 ? Recursos.TorretaNodrizaAzul : Recursos.TorretaNodriza;
            float ancho = (Nivel == 2 ? 42f : 46f) * escalaJefe;
            float rotacion = Angulo * (180f / MathF.PI);
            Recursos.DibujarSpriteConAspecto(tex, posMundo, ancho, rotacion, Color.White);
        }
    }
}