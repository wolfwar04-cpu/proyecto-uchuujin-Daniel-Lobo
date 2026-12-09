using System;
using System.Collections.Generic;
using System.Numerics;
using Raylib_cs;

namespace Uchuujin
{
    class Program
    {
        static void ConfigurarNivel(
            int nivel,
            Nave jugador,
            List<Enemigo> enemigos,
            List<Laser> laseres,
            List<ItemCuracion> itemsCuracion,
            Jefe jefe,
            ref Camera2D camara,
            ref float tiempoPartida,
            ref float tiempoMensajeMision,
            ref bool avisoJefeIniciado,
            ref float tiempoAvisoJefe,
            ref bool mensajeFaseNucleoMostrado,
            ref float tiempoMensajeFaseNucleo,
            ref bool gameOverSonidoReproducido)
        {
            jugador.Reiniciar(new Vector2(0, 520));
            enemigos.Clear();

            int vidaEnemigoInicial = nivel == 3 ? 200 : (nivel == 2 ? 150 : 100);
            enemigos.Add(new Enemigo(new Vector2(360, -240), MathF.PI, vidaEnemigoInicial, false, nivel));
            enemigos.Add(new Enemigo(new Vector2(-950, -680), 0.5f, vidaEnemigoInicial, false, nivel));
            enemigos.Add(new Enemigo(new Vector2(1150, 720), 2.1f, vidaEnemigoInicial, false, nivel));
            enemigos.Add(new Enemigo(new Vector2(-1250, 1100), -0.8f, vidaEnemigoInicial, false, nivel));
            enemigos.Add(new Enemigo(new Vector2(1400, -1150), 1.4f, vidaEnemigoInicial, false, nivel));
            enemigos.Add(new Enemigo(new Vector2(0, -1450), MathF.PI, vidaEnemigoInicial, false, nivel));

            jefe.ConfigurarNivel(nivel);
            laseres.Clear();
            itemsCuracion.Clear();
            camara.Target = jugador.Posicion;
            tiempoPartida = 0f;
            tiempoMensajeMision = 0f;
            avisoJefeIniciado = false;
            tiempoAvisoJefe = 0f;
            mensajeFaseNucleoMostrado = false;
            tiempoMensajeFaseNucleo = 0f;
            gameOverSonidoReproducido = false;
        }

        static void ActualizarLaseres(float dt, List<Laser> laseres, Nave jugador, List<Enemigo> enemigos, List<ItemCuracion> itemsCuracion, Jefe jefe, Random random, int anchoMundo, int altoMundo, bool jefeDerrotado)
        {
            const float radioImpactoNave = Enemigo.RadioColision;

            for (int i = laseres.Count - 1; i >= 0; i--)
            {
                Laser laser = laseres[i];
                Vector2 posAnterior = laser.Posicion;
                laser.Actualizar(dt, anchoMundo, altoMundo);

                if (laser.Activo)
                {
                    if (laser.EsDelJugador)
                    {
                        foreach (var enemigo in enemigos)
                        {
                            if (enemigo.Vida <= 0) continue;

                            if (Vector2.DistanceSquared(laser.Posicion, enemigo.Posicion) <= radioImpactoNave * radioImpactoNave)
                            {
                                bool eliminado = enemigo.RecibirDanio(laser.Danio);
                                if (eliminado)
                                {
                                    Recursos.ReproducirSonido(Recursos.SonidoExplosionNaves);

                                    double probabilidadCuracion = enemigo.EsDelJefe ? 0.5 : 0.5;
                                    int cantidadCuracion = enemigo.EsDelJefe ? 50 : 50;

                                    if (random.NextDouble() < probabilidadCuracion)
                                        itemsCuracion.Add(new ItemCuracion(enemigo.Posicion, cantidadCuracion));
                                }

                                laser.Activo = false;
                                break;
                            }
                        }

                        if (laser.Activo && jefe.Activo && jefe.VidaNucleo > 0)
                        {
                            if (jefe.ProcesarImpactoLaser(posAnterior, laser.Posicion, laser.Danio, esDelJugador: true))
                                laser.Activo = false;
                        }
                    }
                    else if (jugador.Vida > 0 && !jefeDerrotado)
                    {
                        if (Vector2.DistanceSquared(laser.Posicion, jugador.Posicion) <= Nave.RadioImpactoLaser * Nave.RadioImpactoLaser)
                        {
                            jugador.RecibirDanio(laser.Danio, aplicarInmunidad: false);
                            laser.Activo = false;
                        }
                    }
                }

                if (!laser.Activo)
                    laseres.RemoveAt(i);
            }
        }

        static void ActualizarItemsCuracion(Nave jugador, List<ItemCuracion> itemsCuracion)
        {
            if (jugador.Vida <= 0) return;
            const float radioRecoleccionNave = 34f;

            for (int i = itemsCuracion.Count - 1; i >= 0; i--)
            {
                ItemCuracion item = itemsCuracion[i];
                float distanciaMinima = radioRecoleccionNave + (item.Tamanio * 0.5f);

                if (Vector2.DistanceSquared(jugador.Posicion, item.Posicion) <= distanciaMinima * distanciaMinima)
                {
                    jugador.Curar(item.Curacion);
                    item.Activo = false;
                    itemsCuracion.RemoveAt(i);
                }
            }
        }

        static void DibujarPoligonoHUD(Vector2[] pts, Color relleno, Color borde, float grosorBorde)
        {
            for (int i = 1; i < pts.Length - 1; i++)
            {
                float cross = (pts[i].X - pts[0].X) * (pts[i + 1].Y - pts[0].Y) - (pts[i].Y - pts[0].Y) * (pts[i + 1].X - pts[0].X);
                if (cross < 0)
                    Raylib.DrawTriangle(pts[0], pts[i], pts[i + 1], relleno);
                else
                    Raylib.DrawTriangle(pts[0], pts[i + 1], pts[i], relleno);
            }

            for (int i = 0; i < pts.Length; i++)
                Raylib.DrawLineEx(pts[i], pts[(i + 1) % pts.Length], grosorBorde, borde);
        }

        static void DibujarOctagonoHUD(Vector2 centro, float radio, Color relleno, Color borde, float grosorBorde)
        {
            Vector2[] pts = new Vector2[8];
            for (int i = 0; i < 8; i++)
            {
                float ang = (MathF.PI / 8f) + (i * MathF.PI / 4f);
                pts[i] = new Vector2(centro.X + MathF.Cos(ang) * radio, centro.Y + MathF.Sin(ang) * radio);
            }
            DibujarPoligonoHUD(pts, relleno, borde, grosorBorde);
        }

        static string FormatearTiempo(float segundos)
        {
            int mins = (int)(segundos / 60f);
            float segs = segundos % 60f;
            return $"{mins:00}:{segs:00.00}";
        }

        static void DibujarTextoCentrado(Font fuente, string texto, float centroX, float y, float tamanio, float espaciado, Color color)
        {
            Vector2 medidas = Raylib.MeasureTextEx(fuente, texto, tamanio, espaciado);
            Raylib.DrawTextEx(fuente, texto, new Vector2(centroX - medidas.X / 2f, y), tamanio, espaciado, color);
        }

        static float CalcularAlphaDesvanecimiento(float tiempo, float duracionVisible = 3.0f, float duracionDesvanecimiento = 1.5f)
        {
            float duracionTotal = duracionVisible + duracionDesvanecimiento;
            if (tiempo >= duracionTotal) return 0f;
            return tiempo <= duracionVisible ? 1.0f : 1.0f - ((tiempo - duracionVisible) / duracionDesvanecimiento);
        }

        static void DibujarLineaMisionSuperior(Font fuente, string texto, float centroX, float y, float tamanio, float espaciado, Color colorBase, float alpha)
        {
            if (alpha <= 0f) return;
            DibujarTextoCentrado(fuente, texto, centroX + 2f, y + 2f, tamanio, espaciado, Raylib.Fade(Color.Black, 0.85f * alpha));
            DibujarTextoCentrado(fuente, texto, centroX, y, tamanio, espaciado, Raylib.Fade(colorBase, alpha));
        }

        static bool DibujarBotonUI(Rectangle rect, string texto, int tamTexto, Color colorHover, Vector2 mousePos, ref bool hoverPrevio)
        {
            bool hover = Raylib.CheckCollisionPointRec(mousePos, rect);
            if (hover && !hoverPrevio)
                Recursos.ReproducirSonido(Recursos.SonidoCursorBoton);
            hoverPrevio = hover;

            Color colorFondo = hover ? colorHover : new Color(22, 26, 38, 235);
            Color colorBorde = hover ? Color.White : new Color(158, 197, 232, 255);

            Raylib.DrawRectangleRounded(rect, 0.28f, 10, colorFondo);
            Raylib.DrawRectangleRoundedLinesEx(rect, 0.28f, 10, 2.2f, colorBorde);

            int anchoTexto = Raylib.MeasureText(texto, tamTexto);
            Raylib.DrawText(texto, (int)(rect.X + (rect.Width - anchoTexto) / 2f), (int)(rect.Y + (rect.Height - tamTexto) / 2f), tamTexto, Color.White);

            bool clic = hover && Raylib.IsMouseButtonPressed(MouseButton.Left);
            if (clic)
                Recursos.ReproducirSonido(Recursos.SonidoClicBoton);

            return clic;
        }

        static void DibujarBotonAudio(Rectangle rectBtn, Vector2 mousePos, ref bool hoverMute, EstadoJuego estadoActual, bool pausado)
        {
            bool hoverActualMute = Raylib.CheckCollisionPointRec(mousePos, rectBtn);
            if (hoverActualMute && !hoverMute)
                Recursos.ReproducirSonido(Recursos.SonidoCursorBoton);
            hoverMute = hoverActualMute;

            bool muteActivo = Recursos.AudioSilenciado;
            Raylib.DrawRectangleRounded(rectBtn, 0.24f, 8, (hoverActualMute || muteActivo) ? new Color(138, 46, 68, 240) : Raylib.Fade(new Color(14, 18, 26, 255), 0.85f));
            Raylib.DrawRectangleRoundedLinesEx(rectBtn, 0.24f, 8, 1.8f, (hoverActualMute || muteActivo) ? Color.White : Raylib.Fade(new Color(120, 150, 190, 255), 0.7f));

            float mx = rectBtn.X + rectBtn.Width / 2f - 4f;
            float my = rectBtn.Y + rectBtn.Height / 2f;
            Raylib.DrawRectangle((int)(mx - 5f), (int)(my - 4f), 5, 8, Color.White);
            Raylib.DrawTriangle(
                new Vector2(mx, my - 4f),
                new Vector2(mx, my + 4f),
                new Vector2(mx + 6f, my + 8f),
                Color.White
            );
            Raylib.DrawTriangle(
                new Vector2(mx, my - 4f),
                new Vector2(mx + 6f, my + 8f),
                new Vector2(mx + 6f, my - 8f),
                Color.White
            );

            if (muteActivo)
            {
                Raylib.DrawLineEx(
                    new Vector2(rectBtn.X + 9f, rectBtn.Y + 9f),
                    new Vector2(rectBtn.X + rectBtn.Width - 9f, rectBtn.Y + rectBtn.Height - 9f),
                    2.5f,
                    new Color(255, 90, 90, 255)
                );
            }

            if (hoverActualMute && Raylib.IsMouseButtonPressed(MouseButton.Left))
            {
                Recursos.AlternarSilencioAudio(estadoActual, pausado);
                if (!Recursos.AudioSilenciado)
                    Recursos.ReproducirSonido(Recursos.SonidoClicBoton);
            }
        }

        static int DibujarMenuPrincipal(
            Font fuenteTitulo,
            ref bool mostrarSelectorNiveles,
            ref bool hoverPlay,
            ref bool hoverNiveles,
            ref bool hoverNivel1,
            ref bool hoverNivel2,
            ref bool hoverNivel3,
            ref bool hoverMute,
            int anchoVentana,
            int altoVentana)
        {
            float centroX = anchoVentana / 2f;
            Vector2 mousePos = Raylib.GetMousePosition();

            Rectangle rectBtnAudioMenu = new Rectangle(anchoVentana - 58f, 20f, 38f, 38f);
            DibujarBotonAudio(rectBtnAudioMenu, mousePos, ref hoverMute, EstadoJuego.MenuPrincipal, false);

            string titulo = "UCHUUJIN";
            float tamTitulo = 96f;
            float espaciadoTitulo = 4f;
            float yTitulo = altoVentana / 2f - 155f;

            DibujarTextoCentrado(fuenteTitulo, titulo, centroX + 4f, yTitulo + 4f, tamTitulo, espaciadoTitulo, Raylib.Fade(Color.Black, 0.75f));
            DibujarTextoCentrado(fuenteTitulo, titulo, centroX, yTitulo, tamTitulo, espaciadoTitulo, Color.White);

            string autor = "by Daniel Lobo";
            float tamAutor = 24f;
            float espaciadoAutor = 1.5f;
            float yAutor = yTitulo + tamTitulo + 4f;

            DibujarTextoCentrado(fuenteTitulo, autor, centroX + 2f, yAutor + 2f, tamAutor, espaciadoAutor, Raylib.Fade(Color.Black, 0.75f));
            DibujarTextoCentrado(fuenteTitulo, autor, centroX, yAutor, tamAutor, espaciadoAutor, new Color(158, 197, 232, 255));

            float btnAncho = 190f;
            float btnAlto = 48f;

            Rectangle rectPlay = new Rectangle(centroX - btnAncho / 2f, yAutor + 56f, btnAncho, btnAlto);
            if (DibujarBotonUI(rectPlay, "PLAY", 24, new Color(172, 16, 198, 255), mousePos, ref hoverPlay))
                return 1;

            Rectangle rectNiveles = new Rectangle(centroX - btnAncho / 2f, rectPlay.Y + btnAlto + 14f, btnAncho, btnAlto);
            if (DibujarBotonUI(rectNiveles, "NIVELES", 22, new Color(32, 128, 196, 255), mousePos, ref hoverNiveles))
                mostrarSelectorNiveles = !mostrarSelectorNiveles;

            if (mostrarSelectorNiveles)
            {
                float subAncho = 148f;
                float subAlto = 42f;
                float separacion = 16f;
                float inicioX = centroX - ((subAncho * 3f) + (separacion * 2f)) / 2f;
                float filaY = rectNiveles.Y + btnAlto + 18f;

                if (DibujarBotonUI(new Rectangle(inicioX, filaY, subAncho, subAlto), "NIVEL 1", 20, new Color(172, 16, 198, 255), mousePos, ref hoverNivel1)) return 1;
                if (DibujarBotonUI(new Rectangle(inicioX + subAncho + separacion, filaY, subAncho, subAlto), "NIVEL 2", 20, new Color(16, 166, 68, 255), mousePos, ref hoverNivel2)) return 2;
                if (DibujarBotonUI(new Rectangle(inicioX + (subAncho + separacion) * 2f, filaY, subAncho, subAlto), "NIVEL 3", 20, new Color(24, 146, 242, 255), mousePos, ref hoverNivel3)) return 3;
            }
            else
            {
                hoverNivel1 = false;
                hoverNivel2 = false;
                hoverNivel3 = false;
            }

            return 0;
        }

        static (bool continuarNivel, bool togglePausa, bool regresarMenu, bool reiniciarNivel) DibujarHUDJugador(
            Nave jugador,
            Jefe jefe,
            Font fuente,
            float tiempoPartida,
            int nivelActual,
            bool pausado,
            float tiempoMensajeMision,
            bool avisoJefeIniciado,
            float tiempoAvisoJefe,
            bool mensajeFaseNucleoMostrado,
            float tiempoMensajeFaseNucleo,
            ref bool hoverPausa,
            ref bool hoverMute,
            ref bool hoverPausaMenu,
            ref bool hoverPausaReiniciar,
            ref bool hoverPausaReanudar,
            ref bool hoverFinContinuar,
            ref bool hoverFinReiniciar,
            ref bool hoverFinMenu,
            Rectangle areaMinimapa,
            int anchoVentana,
            int altoVentana)
        {
            bool continuarPresionado = false;
            bool pausaPresionada = false;
            bool regresarMenuPresionado = false;
            bool reiniciarNivelPresionado = false;
            Vector2 mousePos = Raylib.GetMousePosition();

            float porcentaje = Math.Clamp((float)jugador.Vida / jugador.VidaMaxima, 0f, 1f);
            Color colorVida = porcentaje > 0.5f
                ? new Color(0, 178, 86, 255)
                : (porcentaje > 0.25f ? new Color(242, 182, 48, 255) : new Color(224, 58, 58, 255));

            Color grisMarco = new Color(84, 84, 84, 255);
            Color fondoBarraVacia = new Color(34, 40, 48, 255);
            Color negroBorde = new Color(18, 18, 18, 255);

            Vector2 centroOct = new Vector2(48f, 44f);
            float barraX = centroOct.X + 20f;
            float barraAncho = 195f;
            float barraAlto = 18f;
            float barraY = centroOct.Y - barraAlto / 2f;

            Rectangle rectBarra = new Rectangle(barraX, barraY, barraAncho, barraAlto);
            Raylib.DrawRectangleRounded(rectBarra, 0.35f, 10, fondoBarraVacia);

            if (porcentaje > 0f)
                Raylib.DrawRectangleRounded(new Rectangle(barraX, barraY, barraAncho * porcentaje, barraAlto), 0.35f, 10, colorVida);

            Raylib.DrawRectangleRoundedLinesEx(rectBarra, 0.35f, 10, 2.8f, negroBorde);
            DibujarOctagonoHUD(centroOct, 30f, grisMarco, negroBorde, 2.0f);
            DibujarOctagonoHUD(centroOct, 22.5f, colorVida, negroBorde, 1.6f);

            Nave.DibujarModeloNave(new Vector2(centroOct.X + 1.5f, centroOct.Y - 1.5f), MathF.PI / 4f, 0.14f, false, 0f, 1.0f);

            Raylib.DrawTextEx(fuente, $"HP: {jugador.Vida} / {jugador.VidaMaxima}", new Vector2(barraX + 14f, barraY + barraAlto + 5f), 16f, 1.2f, Raylib.Fade(Color.White, 0.90f));

            int cronoX = (int)(barraX + barraAncho + 22f);
            int cronoY = (int)(centroOct.Y - 16f);
            Rectangle rectCrono = new Rectangle(cronoX, cronoY, 128, 32);
            Raylib.DrawRectangleRounded(rectCrono, 0.25f, 8, Raylib.Fade(new Color(14, 18, 26, 255), 0.82f));
            Raylib.DrawRectangleRoundedLinesEx(rectCrono, 0.25f, 8, 1.5f, Raylib.Fade(new Color(120, 150, 190, 255), 0.6f));
            DibujarTextoCentrado(fuente, FormatearTiempo(tiempoPartida), cronoX + 64f, cronoY + 6f, 20f, 1.2f, Color.White);

            float tamBtnPausa = 38f;
            Rectangle rectBtnPausa = new Rectangle(areaMinimapa.X - tamBtnPausa - 12f, areaMinimapa.Y, tamBtnPausa, tamBtnPausa);
            bool hoverActualPausa = Raylib.CheckCollisionPointRec(mousePos, rectBtnPausa);
            if (hoverActualPausa && !hoverPausa)
                Recursos.ReproducirSonido(Recursos.SonidoCursorBoton);
            hoverPausa = hoverActualPausa;

            Raylib.DrawRectangleRounded(rectBtnPausa, 0.24f, 8, (hoverActualPausa || pausado) ? new Color(54, 88, 138, 240) : Raylib.Fade(new Color(14, 18, 26, 255), 0.85f));
            Raylib.DrawRectangleRoundedLinesEx(rectBtnPausa, 0.24f, 8, 1.8f, (hoverActualPausa || pausado) ? Color.White : Raylib.Fade(new Color(120, 150, 190, 255), 0.7f));

            int barY = (int)(rectBtnPausa.Y + (rectBtnPausa.Height - 16) / 2f);
            int centroPausaX = (int)(rectBtnPausa.X + rectBtnPausa.Width / 2f);
            Raylib.DrawRectangle(centroPausaX - 7, barY, 4, 16, Color.White);
            Raylib.DrawRectangle(centroPausaX + 3, barY, 4, 16, Color.White);

            if (hoverActualPausa && Raylib.IsMouseButtonPressed(MouseButton.Left))
            {
                Recursos.ReproducirSonido(Recursos.SonidoClicBoton);
                pausaPresionada = true;
            }

            Rectangle rectBtnMute = new Rectangle(rectBtnPausa.X - tamBtnPausa - 8f, areaMinimapa.Y, tamBtnPausa, tamBtnPausa);
            DibujarBotonAudio(rectBtnMute, mousePos, ref hoverMute, EstadoJuego.Jugando, pausado);

            if (jugador.Vida > 0 && !(jefe.Activo && jefe.VidaNucleo <= 0))
            {
                float centroMisionX = anchoVentana / 2f;
                float yMisionSuperior = 122f;
                float duracionVisibleMision = 6.0f;

                float alphaControles = CalcularAlphaDesvanecimiento(tiempoPartida, 10.0f, 1.5f);
                DibujarLineaMisionSuperior(fuente, "USA LA TECLA ESPACIO PARA USAR EL PROPULSOR", centroMisionX, altoVentana - 78f, 24f, 1.4f, Color.White, alphaControles);
                DibujarLineaMisionSuperior(fuente, "USA CLIC IZQUIERDO PARA DISPARAR", centroMisionX, altoVentana - 48f, 24f, 1.4f, Color.White, alphaControles);

                if (!avisoJefeIniciado)
                {
                    float alphaMision = CalcularAlphaDesvanecimiento(tiempoMensajeMision, duracionVisibleMision);
                    DibujarLineaMisionSuperior(fuente, "MISION: ACABAR CON LAS NAVES ENEMIGAS", centroMisionX, yMisionSuperior, 24f, 1.4f, Color.White, alphaMision);
                }
                else if (!jefe.Activo)
                {
                    float alphaNodriza = CalcularAlphaDesvanecimiento(tiempoAvisoJefe);
                    if (alphaNodriza > 0f)
                    {
                        float centroCentroX = anchoVentana / 2f;
                        float yCentro = altoVentana / 2f - 85f;
                        Color colorAvisoNodriza = nivelActual == 2
                            ? new Color(96, 216, 255, 255)
                            : (nivelActual == 3 ? new Color(146, 206, 82, 255) : new Color(252, 134, 252, 255));

                        DibujarTextoCentrado(fuente, "NODRIZA EN CAMINO...", centroCentroX + 3f, yCentro + 3f, 34f, 1.6f, Raylib.Fade(Color.Black, 0.85f * alphaNodriza));
                        DibujarTextoCentrado(fuente, "NODRIZA EN CAMINO...", centroCentroX, yCentro, 34f, 1.6f, Raylib.Fade(colorAvisoNodriza, alphaNodriza));
                    }
                }
                else if (!jefe.NucleoActivo)
                {
                    float alphaFase = CalcularAlphaDesvanecimiento(tiempoAvisoJefe, duracionVisibleMision);
                    if (nivelActual == 1)
                    {
                        DibujarLineaMisionSuperior(fuente, "MISION: DESTRUIR LAS GEMAS DE LAS ALAS", centroMisionX, yMisionSuperior, 24f, 1.4f, Color.White, alphaFase);
                    }
                    else if (nivelActual == 2)
                    {
                        DibujarLineaMisionSuperior(fuente, "MISION: DESTRUIR LAS GEMAS", centroMisionX, yMisionSuperior, 24f, 1.4f, Color.White, alphaFase);
                    }
                    else if (nivelActual == 3)
                    {
                        DibujarLineaMisionSuperior(fuente, "MISION: DESTRUIR LAS NAVES ENEMIGAS PARA DESACTIVAR PROTECCION", centroMisionX, yMisionSuperior, 20f, 1.2f, Color.White, alphaFase);
                        DibujarLineaMisionSuperior(fuente, "MISION: DESTRUIR OJOS", centroMisionX, yMisionSuperior + 26f, 20f, 1.2f, Color.White, alphaFase);
                    }
                }
                else if (mensajeFaseNucleoMostrado)
                {
                    float alphaNucleo = CalcularAlphaDesvanecimiento(tiempoMensajeFaseNucleo, duracionVisibleMision);
                    DibujarLineaMisionSuperior(fuente, "MISION: DESTRUIR EL NUCLEO", centroMisionX, yMisionSuperior, 24f, 1.4f, Color.White, alphaNucleo);
                }
            }

            if (jefe.Activo && jefe.VidaNucleo > 0)
            {
                int jAncho = 320;
                int jAlto = 15;
                int jx = (anchoVentana - jAncho) / 2;
                int jy = 74;

                if (!jefe.NucleoActivo)
                {
                    int restantes = jefe.GemasRestantes;
                    string titulo = jefe.Nivel == 2
                        ? $"NAVE NODRIZA - GEMAS: {restantes} / 12"
                        : (jefe.Nivel == 3 ? $"NAVE NODRIZA - OJOS: {restantes} / 4" : $"NAVE NODRIZA - GEMAS: {restantes} / 14");

                    Color colorTitulo = jefe.Nivel == 2 ? new Color(96, 216, 255, 255) : (jefe.Nivel == 3 ? new Color(146, 206, 82, 255) : new Color(252, 134, 252, 255));
                    Color colorFondoBarra = jefe.Nivel == 2 ? new Color(18, 38, 68, 255) : (jefe.Nivel == 3 ? new Color(24, 52, 28, 255) : new Color(48, 22, 68, 255));
                    Color colorRellenoBarra = jefe.Nivel == 2 ? new Color(24, 146, 242, 255) : (jefe.Nivel == 3 ? new Color(84, 178, 58, 255) : new Color(172, 16, 198, 255));

                    float totalObjetivos = jefe.Nivel == 2 ? 12f : (jefe.Nivel == 3 ? 4f : 14f);
                    DibujarTextoCentrado(fuente, titulo, jx + jAncho / 2f, jy, 16f, 1.2f, colorTitulo);

                    Raylib.DrawRectangle(jx - 2, jy + 22, jAncho + 4, jAlto + 4, Raylib.Fade(new Color(14, 18, 26, 255), 0.85f));
                    Raylib.DrawRectangle(jx, jy + 24, jAncho, jAlto, colorFondoBarra);
                    Raylib.DrawRectangle(jx, jy + 24, (int)(jAncho * (restantes / totalObjetivos)), jAlto, colorRellenoBarra);
                }
                else
                {
                    string titulo = $"NUCLEO CENTRAL: {jefe.VidaNucleo} / {jefe.VidaNucleoMaxima}";
                    Color colorNucleoHud = jefe.Nivel == 2 ? new Color(96, 216, 255, 255) : (jefe.Nivel == 3 ? new Color(146, 206, 82, 255) : new Color(242, 24, 148, 255));

                    DibujarTextoCentrado(fuente, titulo, jx + jAncho / 2f, jy, 16f, 1.2f, colorNucleoHud);

                    Raylib.DrawRectangle(jx - 2, jy + 22, jAncho + 4, jAlto + 4, Raylib.Fade(new Color(14, 18, 26, 255), 0.85f));
                    Raylib.DrawRectangle(jx, jy + 24, jAncho, jAlto, new Color(22, 34, 48, 255));
                    Raylib.DrawRectangle(jx, jy + 24, (int)(jAncho * ((float)jefe.VidaNucleo / jefe.VidaNucleoMaxima)), jAlto, colorNucleoHud);
                }
            }

            if (pausado)
            {
                hoverFinContinuar = false;
                hoverFinReiniciar = false;
                hoverFinMenu = false;

                Raylib.DrawRectangle(0, 0, anchoVentana, altoVentana, Raylib.Fade(Color.Black, 0.58f));
                DibujarTextoCentrado(fuente, "PAUSA", anchoVentana / 2f, altoVentana / 2f - 125f, 44f, 2f, Color.White);

                Rectangle rectRegresarMenu = new Rectangle(anchoVentana / 2f - 170f, altoVentana / 2f - 52f, 340f, 50f);
                if (DibujarBotonUI(rectRegresarMenu, "REGRESAR AL MENU PRINCIPAL", 20, new Color(196, 48, 68, 255), mousePos, ref hoverPausaMenu))
                    regresarMenuPresionado = true;

                Rectangle rectReiniciarNivel = new Rectangle(anchoVentana / 2f - 170f, rectRegresarMenu.Y + 62f, 340f, 46f);
                if (DibujarBotonUI(rectReiniciarNivel, "REINICIAR NIVEL", 20, new Color(24, 146, 242, 255), mousePos, ref hoverPausaReiniciar))
                    reiniciarNivelPresionado = true;

                Rectangle rectReanudar = new Rectangle(anchoVentana / 2f - 170f, rectReiniciarNivel.Y + 60f, 340f, 46f);
                if (DibujarBotonUI(rectReanudar, "REANUDAR", 20, new Color(16, 166, 68, 255), mousePos, ref hoverPausaReanudar))
                    pausaPresionada = true;

                return (continuarPresionado, pausaPresionada, regresarMenuPresionado, reiniciarNivelPresionado);
            }

            hoverPausaMenu = false;
            hoverPausaReiniciar = false;
            hoverPausaReanudar = false;

            if (jugador.Vida <= 0)
            {
                hoverFinContinuar = false;

                float btnAncho = 340f;
                float btnAlto = 48f;
                float centroX = anchoVentana / 2f;
                float yReiniciar = altoVentana / 2f + 12f;

                DibujarTextoCentrado(fuente, "NAVE DESTRUIDA", centroX, altoVentana / 2f - 54f, 42f, 2f, new Color(235, 78, 78, 255));

                if (DibujarBotonUI(new Rectangle(centroX - btnAncho / 2f, yReiniciar, btnAncho, btnAlto), "REINICIAR NIVEL", 20, new Color(24, 146, 242, 255), mousePos, ref hoverFinReiniciar))
                    reiniciarNivelPresionado = true;

                if (DibujarBotonUI(new Rectangle(centroX - btnAncho / 2f, yReiniciar + btnAlto + 14f, btnAncho, btnAlto), "REGRESAR AL MENU PRINCIPAL", 20, new Color(196, 48, 68, 255), mousePos, ref hoverFinMenu))
                    regresarMenuPresionado = true;
            }
            else if (jefe.Activo && jefe.VidaNucleo <= 0)
            {
                DibujarTextoCentrado(fuente, "JEFE DERROTADO", anchoVentana / 2f, altoVentana / 2f - 98f, 42f, 2f, new Color(95, 232, 145, 255));
                DibujarTextoCentrado(fuente, $"Tiempo final: {FormatearTiempo(tiempoPartida)}", anchoVentana / 2f, altoVentana / 2f - 46f, 24f, 1.5f, new Color(252, 233, 148, 255));

                if (nivelActual == 1 || nivelActual == 2)
                {
                    float btnAncho = 340f;
                    float btnAlto = 44f;
                    float centroX = anchoVentana / 2f;
                    float yContinuar = altoVentana / 2f + 4f;

                    Color colorHoverContinuar = (nivelActual == 1) ? new Color(16, 166, 68, 255) : new Color(24, 146, 242, 255);
                    if (DibujarBotonUI(new Rectangle(centroX - btnAncho / 2f, yContinuar, btnAncho, btnAlto), "CONTINUAR", 22, colorHoverContinuar, mousePos, ref hoverFinContinuar))
                        continuarPresionado = true;

                    if (DibujarBotonUI(new Rectangle(centroX - btnAncho / 2f, yContinuar + btnAlto + 12f, btnAncho, btnAlto), "REINICIAR NIVEL", 20, new Color(32, 128, 196, 255), mousePos, ref hoverFinReiniciar))
                        reiniciarNivelPresionado = true;

                    if (DibujarBotonUI(new Rectangle(centroX - btnAncho / 2f, yContinuar + (btnAlto + 12f) * 2f, btnAncho, btnAlto), "REGRESAR AL MENU PRINCIPAL", 20, new Color(196, 48, 68, 255), mousePos, ref hoverFinMenu))
                        regresarMenuPresionado = true;
                }
                else
                {
                    hoverFinContinuar = false;

                    float btnAncho = 340f;
                    float btnAlto = 48f;
                    float centroX = anchoVentana / 2f;
                    float yMenu = altoVentana / 2f + 16f;

                    if (DibujarBotonUI(new Rectangle(centroX - btnAncho / 2f, yMenu, btnAncho, btnAlto), "REGRESAR AL MENU PRINCIPAL", 20, new Color(196, 48, 68, 255), mousePos, ref hoverFinMenu))
                        regresarMenuPresionado = true;

                    if (DibujarBotonUI(new Rectangle(centroX - btnAncho / 2f, yMenu + btnAlto + 14f, btnAncho, btnAlto), "REINICIAR NIVEL", 20, new Color(24, 146, 242, 255), mousePos, ref hoverFinReiniciar))
                        reiniciarNivelPresionado = true;
                }
            }
            else
            {
                hoverFinContinuar = false;
                hoverFinReiniciar = false;
                hoverFinMenu = false;
            }

            return (continuarPresionado, pausaPresionada, regresarMenuPresionado, reiniciarNivelPresionado);
        }

        static void Main()
        {
            const int anchoVentana = 1000;
            const int altoVentana = 700;
            const int anchoMundo = 4000;
            const int altoMundo = 4000;

            Raylib.InitWindow(anchoVentana, altoVentana, "UCHUUJIN");
            Raylib.SetExitKey(KeyboardKey.Null);
            Raylib.SetTargetFPS(60);

            Recursos.CargarTodo();

            Random random = new Random();
            Fondo fondo = new Fondo(anchoMundo, altoMundo, 1200);
            Nave jugador = new Nave(new Vector2(0, 520));
            List<Laser> laseres = new List<Laser>();
            List<ItemCuracion> itemsCuracion = new List<ItemCuracion>();
            Jefe jefe = new Jefe(Vector2.Zero, nivel: 1);
            List<Enemigo> enemigos = new List<Enemigo>();

            float tiempoPartida = 0f;
            int nivelActual = 1;
            bool pausado = false;
            bool mostrarSelectorNiveles = false;
            float tiempoMensajeMision = 0f;
            bool avisoJefeIniciado = false;
            float tiempoAvisoJefe = 0f;
            bool mensajeFaseNucleoMostrado = false;
            float tiempoMensajeFaseNucleo = 0f;
            bool gameOverSonidoReproducido = false;

            bool hoverPlay = false, hoverNiveles = false, hoverNivel1 = false, hoverNivel2 = false, hoverNivel3 = false;
            bool hoverPausa = false, hoverMute = false, hoverPausaMenu = false, hoverPausaReiniciar = false, hoverPausaReanudar = false;
            bool hoverFinContinuar = false, hoverFinReiniciar = false, hoverFinMenu = false;

            EstadoJuego estadoActual = EstadoJuego.MenuPrincipal;

            Minimapa minimapa = new Minimapa(anchoVentana - 148, 20, 128, 128, anchoMundo, altoMundo);
            Camera2D camara = new Camera2D
            {
                Offset = new Vector2(anchoVentana / 2f, altoVentana / 2f),
                Target = Vector2.Zero,
                Rotation = 0f,
                Zoom = 1.44f
            };

            while (!Raylib.WindowShouldClose())
            {
                float dt = Raylib.GetFrameTime();
                float tiempoTotal = (float)Raylib.GetTime();

                Recursos.ActualizarMusica(dt, estadoActual, pausado);

                if (estadoActual == EstadoJuego.MenuPrincipal)
                {
                    hoverPausa = hoverPausaMenu = hoverPausaReiniciar = hoverPausaReanudar = false;
                    hoverFinContinuar = hoverFinReiniciar = hoverFinMenu = false;

                    fondo.Actualizar(tiempoTotal);
                    camara.Zoom = 1.0f;
                    camara.Target = new Vector2(MathF.Cos(tiempoTotal * 0.15f) * 180f, MathF.Sin(tiempoTotal * 0.15f) * 180f);

                    Raylib.BeginDrawing();
                    Raylib.ClearBackground(Color.Black);

                    Raylib.BeginMode2D(camara);
                    fondo.Dibujar(camara.Target);
                    Raylib.EndMode2D();

                    int nivelSeleccionado = DibujarMenuPrincipal(
                        Recursos.FuenteJuego,
                        ref mostrarSelectorNiveles,
                        ref hoverPlay,
                        ref hoverNiveles,
                        ref hoverNivel1,
                        ref hoverNivel2,
                        ref hoverNivel3,
                        ref hoverMute,
                        anchoVentana,
                        altoVentana
                    );
                    if (nivelSeleccionado > 0)
                    {
                        nivelActual = nivelSeleccionado;
                        pausado = false;
                        mostrarSelectorNiveles = false;
                        camara.Zoom = 1.44f;
                        ConfigurarNivel(nivelActual, jugador, enemigos, laseres, itemsCuracion, jefe, ref camara, ref tiempoPartida, ref tiempoMensajeMision, ref avisoJefeIniciado, ref tiempoAvisoJefe, ref mensajeFaseNucleoMostrado, ref tiempoMensajeFaseNucleo, ref gameOverSonidoReproducido);
                        estadoActual = EstadoJuego.Jugando;
                    }

                    Raylib.EndDrawing();
                }
                else
                {
                    hoverPlay = hoverNiveles = hoverNivel1 = hoverNivel2 = hoverNivel3 = false;

                    if (Raylib.IsKeyPressed(KeyboardKey.Escape) || Raylib.IsKeyPressed(KeyboardKey.P))
                    {
                        Recursos.ReproducirSonido(Recursos.SonidoClicBoton);
                        pausado = !pausado;
                    }

                    if (!pausado)
                    {
                        fondo.Actualizar(tiempoTotal);

                        bool jefeDerrotado = jefe.Activo && jefe.VidaNucleo <= 0;
                        bool partidaTerminada = jugador.Vida <= 0 || jefeDerrotado;
                        if (!partidaTerminada)
                        {
                            tiempoPartida += dt;
                            tiempoMensajeMision += dt;
                        }
                        else if (jugador.Vida <= 0 && !gameOverSonidoReproducido)
                        {
                            gameOverSonidoReproducido = true;
                            Recursos.ReproducirSonido(Recursos.SonidoGameOver);
                        }

                        Vector2 posicionRatonMundo = Raylib.GetScreenToWorld2D(Raylib.GetMousePosition(), camara);
                        jugador.Actualizar(dt, posicionRatonMundo, laseres, anchoMundo, altoMundo);

                        int inicialesVivos = 0;
                        foreach (var enemigo in enemigos)
                        {
                            enemigo.Actualizar(dt, jugador, enemigos, laseres, anchoMundo, altoMundo, jefeDerrotado);
                            if (!enemigo.EsDelJefe && enemigo.Vida > 0)
                                inicialesVivos++;
                        }

                        if (inicialesVivos == 0 && !avisoJefeIniciado)
                        {
                            avisoJefeIniciado = true;
                            tiempoAvisoJefe = 0f;
                        }

                        if (avisoJefeIniciado && !partidaTerminada)
                        {
                            tiempoAvisoJefe += dt;
                            if (!jefe.Activo && tiempoAvisoJefe >= 2.0f)
                            {
                                jefe.Activar(enemigos);
                                tiempoAvisoJefe = 0f;
                            }
                        }

                        jefe.Actualizar(dt, tiempoTotal, jugador, enemigos, laseres);

                        if (jefe.Activo && jefe.VidaNucleo > 0 && jefe.NucleoActivo && !mensajeFaseNucleoMostrado)
                        {
                            mensajeFaseNucleoMostrado = true;
                            tiempoMensajeFaseNucleo = 0f;
                        }
                        else if (mensajeFaseNucleoMostrado && !partidaTerminada)
                        {
                            tiempoMensajeFaseNucleo += dt;
                        }

                        jefe.ResolverColisionConJugador(jugador);
                        ActualizarLaseres(dt, laseres, jugador, enemigos, itemsCuracion, jefe, random, anchoMundo, altoMundo, jefeDerrotado);
                        ActualizarItemsCuracion(jugador, itemsCuracion);

                        camara.Target = jugador.Posicion;
                    }

                    Raylib.BeginDrawing();
                    Raylib.ClearBackground(Color.Black);

                    Raylib.BeginMode2D(camara);
                    fondo.Dibujar(camara.Target);
                    jefe.Dibujar(tiempoTotal);

                    foreach (var item in itemsCuracion) item.Dibujar(tiempoTotal);
                    foreach (var laser in laseres) laser.Dibujar();
                    foreach (var enemigo in enemigos) enemigo.Dibujar(tiempoTotal);
                    jugador.Dibujar(tiempoTotal);
                    Raylib.EndMode2D();

                    minimapa.Dibujar(jugador, enemigos, jefe, anchoVentana, altoVentana, camara.Zoom);
                    var (avanzarNivel, togglePausa, regresarMenu, reiniciarNivel) = DibujarHUDJugador(
                        jugador, jefe, Recursos.FuenteJuego, tiempoPartida, nivelActual, pausado,
                        tiempoMensajeMision, avisoJefeIniciado, tiempoAvisoJefe,
                        mensajeFaseNucleoMostrado, tiempoMensajeFaseNucleo,
                        ref hoverPausa, ref hoverMute, ref hoverPausaMenu, ref hoverPausaReiniciar, ref hoverPausaReanudar,
                        ref hoverFinContinuar, ref hoverFinReiniciar, ref hoverFinMenu,
                        minimapa.Area, anchoVentana, altoVentana
                    );

                    if (togglePausa) pausado = !pausado;

                    if (regresarMenu)
                    {
                        pausado = false;
                        mostrarSelectorNiveles = false;
                        estadoActual = EstadoJuego.MenuPrincipal;
                    }
                    else if (reiniciarNivel)
                    {
                        pausado = false;
                        ConfigurarNivel(nivelActual, jugador, enemigos, laseres, itemsCuracion, jefe, ref camara, ref tiempoPartida, ref tiempoMensajeMision, ref avisoJefeIniciado, ref tiempoAvisoJefe, ref mensajeFaseNucleoMostrado, ref tiempoMensajeFaseNucleo, ref gameOverSonidoReproducido);
                    }
                    else if (avanzarNivel && (nivelActual == 1 || nivelActual == 2))
                    {
                        nivelActual++;
                        pausado = false;
                        ConfigurarNivel(nivelActual, jugador, enemigos, laseres, itemsCuracion, jefe, ref camara, ref tiempoPartida, ref tiempoMensajeMision, ref avisoJefeIniciado, ref tiempoAvisoJefe, ref mensajeFaseNucleoMostrado, ref tiempoMensajeFaseNucleo, ref gameOverSonidoReproducido);
                    }

                    Raylib.EndDrawing();
                }
            }

            Recursos.DescargarTodo();
            Raylib.CloseWindow();
        }
    }
}