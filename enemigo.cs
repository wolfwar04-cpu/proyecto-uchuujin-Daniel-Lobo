using Uchuujin;
using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;

namespace Uchuujin
{
    class Enemigo
    {
        public const float AnchoSprite = 98.496f;
        public const float RadioColision = 24f;

        public Vector2 Posicion;
        public Vector2 PosicionAncla;
        public Vector2 Velocidad;
        public float Angulo;
        public int Vida;
        public int VidaMaxima;
        public bool EsDelJefe;
        public int TipoNivel;

        private float cooldownDisparo;
        private float tiempoFlashDanio;

        public Enemigo(Vector2 pos, float angulo, int vidaMaxima, bool esDelJefe, int tipoNivel)
        {
            Posicion = pos;
            PosicionAncla = pos;
            Angulo = angulo;
            Vida = vidaMaxima;
            VidaMaxima = vidaMaxima;
            EsDelJefe = esDelJefe;
            TipoNivel = tipoNivel;
            cooldownDisparo = 0.8f;
        }

        private Color ObtenerColorTema() => TipoNivel == 2
            ? new Color(20, 165, 255, 255)
            : (TipoNivel == 3 ? new Color(95, 235, 35, 255) : new Color(195, 20, 255, 255));

        public bool RecibirDanio(int danio)
        {
            if (Vida <= 0) return false;
            Vida = Math.Max(0, Vida - danio);
            tiempoFlashDanio = 0.12f;
            return Vida == 0;
        }

        public void Actualizar(float dt, Nave jugador, List<Enemigo> enemigos, List<Laser> laseres, int anchoMundo, int altoMundo, bool jefeDerrotado)
        {
            if (Vida <= 0) return;
            if (tiempoFlashDanio > 0f) tiempoFlashDanio -= dt;
            if (cooldownDisparo > 0f) cooldownDisparo -= dt;

            if (jugador.Vida <= 0 || jefeDerrotado)
            {
                Velocidad = Vector2.Lerp(Velocidad, Vector2.Zero, 6f * dt);
                Posicion += Velocidad * dt;
                return;
            }

            Vector2 haciaJugador = jugador.Posicion - Posicion;
            float dist = haciaJugador.Length();
            if (dist > 0.01f)
            {
                Angulo = MathF.Atan2(haciaJugador.X, -haciaJugador.Y);
                Vector2 dir = haciaJugador / dist;

                float distDeseada = 175f;
                float rapidez = TipoNivel == 2 ? 255f : (TipoNivel == 3 ? 240f : 220f);

                Vector2 velDeseada;
                if (dist > distDeseada + 30f)
                    velDeseada = dir * rapidez;
                else if (dist < distDeseada - 30f)
                    velDeseada = -dir * (rapidez * 0.65f);
                else
                    velDeseada = new Vector2(-dir.Y, dir.X) * (rapidez * 0.55f);

                foreach (var otro in enemigos)
                {
                    if (otro == this || otro.Vida <= 0) continue;
                    Vector2 sep = Posicion - otro.Posicion;
                    float dSep = sep.Length();
                    if (dSep > 0.01f && dSep < 75f)
                    {
                        velDeseada += (sep / dSep) * 180f;
                    }
                }

                Velocidad = Vector2.Lerp(Velocidad, velDeseada, 4f * dt);
                Posicion += Velocidad * dt;

                if (dist < 620f && Velocidad.Length() > 70f)
                    Recursos.ReproducirPropulsorEnemigo();
            }

            float limiteX = anchoMundo / 2f - 50f;
            float limiteY = altoMundo / 2f - 50f;
            Posicion.X = Math.Clamp(Posicion.X, -limiteX, limiteX);
            Posicion.Y = Math.Clamp(Posicion.Y, -limiteY, limiteY);

            if (dist < 720f && cooldownDisparo <= 0f)
            {
                Vector2 frente = new Vector2(MathF.Sin(Angulo), -MathF.Cos(Angulo));
                Vector2 derecha = new Vector2(MathF.Cos(Angulo), MathF.Sin(Angulo));
                Color colorLaser = ObtenerColorTema();

                if (TipoNivel == 1)
                {
                    float sepCanon = 16f;
                    float rapidezBala = 560f * 0.83f;
                    laseres.Add(new Laser(Posicion - derecha * sepCanon + frente * 32f, Angulo, rapidezBala, 15, false, colorLaser));
                    laseres.Add(new Laser(Posicion + derecha * sepCanon + frente * 32f, Angulo, rapidezBala, 15, false, colorLaser));
                    cooldownDisparo = 1.35f;
                }
                else if (TipoNivel == 2)
                {
                    float sepAla = 34f;
                    float rapidezBala = 580f * 0.83f;
                    laseres.Add(new Laser(Posicion - derecha * sepAla + frente * 18f, Angulo, rapidezBala, 15, false, colorLaser));
                    laseres.Add(new Laser(Posicion + derecha * sepAla + frente * 18f, Angulo, rapidezBala, 15, false, colorLaser));
                    cooldownDisparo = 1.15f;
                }
                else
                {
                    float sepCanon = 18f;
                    float rapidezBala = 600f * 0.83f;
                    laseres.Add(new Laser(Posicion - derecha * sepCanon + frente * 30f, Angulo, rapidezBala, 20, false, colorLaser));
                    laseres.Add(new Laser(Posicion + derecha * sepCanon + frente * 30f, Angulo, rapidezBala, 20, false, colorLaser));
                    cooldownDisparo = 1.25f;
                }

                if (dist < 620f)
                    Recursos.ReproducirSonido(Recursos.SonidoDisparoEnemigo);
            }
        }

        public void Dibujar(float tiempoTotal)
        {
            if (Vida <= 0) return;

            Texture2D tex = TipoNivel == 2
                ? Recursos.NaveAzul
                : (TipoNivel == 3 ? Recursos.NaveVerde : Recursos.NaveMorada);

            Color tinte = tiempoFlashDanio > 0f ? new Color(255, 140, 140, 255) : Color.White;
            float grados = Angulo * (180f / MathF.PI);

            Vector2 atras = new Vector2(-MathF.Sin(Angulo), MathF.Cos(Angulo));
            Vector2 derecha = new Vector2(MathF.Cos(Angulo), MathF.Sin(Angulo));
            float rapidezActual = Velocidad.Length();
            float largoLlama = 13.5f + Math.Min(6.5f, rapidezActual * 0.02f);
            Color colorLlama = ObtenerColorTema();

            float offsetAtras;
            float offsetIzq;
            float offsetDer;

            if (TipoNivel == 1)
            {
                offsetAtras = 15.5f;
                offsetIzq = -20.5f;
                offsetDer = 20.5f;
            }
            else if (TipoNivel == 3)
            {
                offsetAtras = 18f;
                offsetIzq = -10.5f;
                offsetDer = 7.5f;
            }
            else
            {
                offsetAtras = 18f;
                offsetIzq = -7.5f;
                offsetDer = 7.5f;
            }

            Vector2 basePropulsores = Posicion + atras * offsetAtras;

            Recursos.DibujarLlamaEstilizada(
                basePropulsores + derecha * offsetIzq,
                Angulo,
                9.5f,
                largoLlama,
                tiempoTotal,
                colorLlama
            );
            Recursos.DibujarLlamaEstilizada(
                basePropulsores + derecha * offsetDer,
                Angulo,
                9.5f,
                largoLlama,
                tiempoTotal + 0.17f,
                colorLlama
            );

            Recursos.DibujarSpriteConAspecto(tex, Posicion, AnchoSprite, grados, tinte);

            if (Vida < VidaMaxima)
            {
                float ancho = 62f;
                float alto = 6f;
                int bx = (int)(Posicion.X - ancho / 2f);
                int by = (int)(Posicion.Y - 56f);
                float pct = Math.Clamp((float)Vida / VidaMaxima, 0f, 1f);

                Raylib.DrawRectangle(bx - 1, by - 1, (int)ancho + 2, (int)alto + 2, Raylib.Fade(Color.Black, 0.8f));
                Raylib.DrawRectangle(bx, by, (int)ancho, (int)alto, new Color(40, 40, 48, 255));
                Raylib.DrawRectangle(bx, by, (int)(ancho * pct), (int)alto, new Color(235, 72, 72, 255));
            }
        }
    }
}