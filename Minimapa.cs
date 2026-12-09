using Uchuujin;
using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;

namespace Uchuujin
{
    class Minimapa
    {
        public Rectangle Area => area;
        private Rectangle area;
        private int anchoMundo;
        private int altoMundo;

        public Minimapa(int x, int y, int ancho, int alto, int anchoMundo, int altoMundo)
        {
            area = new Rectangle(x, y, ancho, alto);
            this.anchoMundo = anchoMundo;
            this.altoMundo = altoMundo;
        }

        private Vector2 MundoAMinimapa(Vector2 posMundo)
        {
            float normX = (posMundo.X + anchoMundo / 2f) / anchoMundo;
            float normY = (posMundo.Y + altoMundo / 2f) / altoMundo;

            return new Vector2(
                area.X + Math.Clamp(normX, 0f, 1f) * area.Width,
                area.Y + Math.Clamp(normY, 0f, 1f) * area.Height
            );
        }

        private void DibujarIconoNave(Vector2 posMini, float angulo, float tam, Color color)
        {
            float cos = MathF.Cos(angulo);
            float sin = MathF.Sin(angulo);

            Vector2 Rotar(float lx, float ly) => new Vector2(
                posMini.X + (lx * cos - ly * sin),
                posMini.Y + (lx * sin + ly * cos)
            );

            Vector2 punta = Rotar(0, -tam * 1.3f);
            Vector2 izq = Rotar(-tam * 0.85f, tam);
            Vector2 der = Rotar(tam * 0.85f, tam);

            Raylib.DrawTriangle(punta, izq, der, color);
            Raylib.DrawTriangle(punta, der, izq, color);
        }

        public void Dibujar(Nave jugador, List<Enemigo> enemigos, Jefe jefe, int anchoVentana, int altoVentana, float zoomCamara)
        {
            Raylib.DrawRectangleRec(area, Raylib.Fade(new Color(14, 18, 26, 255), 0.82f));
            Raylib.DrawRectangleLinesEx(area, 1.5f, Raylib.Fade(new Color(120, 150, 190, 255), 0.6f));

            Raylib.DrawLine((int)(area.X + area.Width / 2f), (int)area.Y, (int)(area.X + area.Width / 2f), (int)(area.Y + area.Height), Raylib.Fade(Color.White, 0.08f));
            Raylib.DrawLine((int)area.X, (int)(area.Y + area.Height / 2f), (int)(area.X + area.Width), (int)(area.Y + area.Height / 2f), Raylib.Fade(Color.White, 0.08f));

            if (jefe.Activo && jefe.VidaNucleo > 0)
            {
                Vector2 posJefeMini = MundoAMinimapa(jefe.Posicion);
                Color colorJefeMini = jefe.Nivel == 2
                    ? new Color(36, 178, 252, 255)
                    : (jefe.Nivel == 3 ? new Color(84, 206, 68, 255) : new Color(242, 24, 148, 255));
                Raylib.DrawCircleV(posJefeMini, 11f, colorJefeMini);
            }

            foreach (var enemigo in enemigos)
            {
                if (enemigo.Vida <= 0) continue;

                Color colorEnemigoMini = enemigo.TipoNivel == 2
                    ? new Color(42, 168, 246, 255)
                    : (enemigo.TipoNivel == 3 ? new Color(76, 198, 64, 255) : new Color(208, 62, 232, 255));

                Vector2 posEnemigoMini = MundoAMinimapa(enemigo.Posicion);
                DibujarIconoNave(posEnemigoMini, enemigo.Angulo, 3.1f, colorEnemigoMini);
            }

            Vector2 posJugadorMini = MundoAMinimapa(jugador.Posicion);
            float camW = ((anchoVentana / zoomCamara) / anchoMundo) * area.Width;
            float camH = ((altoVentana / zoomCamara) / altoMundo) * area.Height;
            Raylib.DrawRectangleLines((int)(posJugadorMini.X - camW / 2f), (int)(posJugadorMini.Y - camH / 2f), (int)camW, (int)camH, Raylib.Fade(Color.White, 0.25f));

            if (jugador.Vida > 0)
            {
                DibujarIconoNave(posJugadorMini, jugador.Angulo, 3.8f, new Color(158, 197, 232, 255));
            }
        }
    }
}