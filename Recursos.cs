using System;
using System.Numerics;
using Raylib_cs;

namespace Uchuujin
{
    static class Recursos
    {
        public static Font FuenteJuego;

        // Naves
        public static Texture2D NaveJugador;
        public static Texture2D NaveMorada;
        public static Texture2D NaveVerde;
        public static Texture2D NaveAzul;

        // Jefes - Chasis
        public static Texture2D NodrizaMorada;
        public static Texture2D NodrizaVerde;
        public static Texture2D NodrizaAzul;

        // Jefes - Núcleos
        public static Texture2D NucleoMorado;
        public static Texture2D NucleoVerde;
        public static Texture2D NucleoAzul;

        // Jefes - Gemas / Ojos
        public static Texture2D GemaMorada;
        public static Texture2D GemaRotaMorada;
        public static Texture2D OjoVerde;
        public static Texture2D OjoVerdeRoto;
        public static Texture2D GemaAzul;
        public static Texture2D GemaAzulRota;

        // Jefes - Torretas
        public static Texture2D TorretaNodriza;
        public static Texture2D TorretaNodrizaAzul;

        // Música
        public static Music MusicaMenu;
        public static Music MusicaAmbiente;

        // Efectos de sonido
        public static Sound SonidoClicBoton;
        public static Sound SonidoCursorBoton;
        public static Sound SonidoGameOver;
        public static Sound SonidoExplosionNaves;
        public static Sound SonidoPropulsorEnemigo;
        public static Sound SonidoPropulsorJugador;
        public static Sound SonidoExplosionGemasOjos;
        public static Sound SonidoDisparoJugador;
        public static Sound SonidoDisparoEnemigo;

        public static bool AudioSilenciado { get; private set; }

        private static bool audioInicializado;
        private static float cooldownPropulsorEnemigo;
        private static float cooldownPropulsorJugador;

        private static Texture2D CargarTex(string ruta, bool quitarBlancoFondo = false)
        {
            if (quitarBlancoFondo)
            {
                Image img = Raylib.LoadImage(ruta);
                Raylib.ImageColorReplace(ref img, Color.White, new Color(255, 255, 255, 0));
                Texture2D texTransparente = Raylib.LoadTextureFromImage(img);
                Raylib.UnloadImage(img);
                Raylib.SetTextureFilter(texTransparente, TextureFilter.Bilinear);
                return texTransparente;
            }

            Texture2D tex = Raylib.LoadTexture(ruta);
            Raylib.SetTextureFilter(tex, TextureFilter.Bilinear);
            return tex;
        }

        public static void CargarTodo()
        {
            FuenteJuego = Raylib.LoadFontEx("recursos/BlackOpsOne-Regular.ttf", 96, null, 250);
            Raylib.SetTextureFilter(FuenteJuego.Texture, TextureFilter.Bilinear);

            NaveJugador = CargarTex("recursos/nave jugador.png");
            NaveMorada = CargarTex("recursos/nave morada.png");
            NaveVerde = CargarTex("recursos/nave verde.png");
            NaveAzul = CargarTex("recursos/nave azul.png");

            NodrizaMorada = CargarTex("recursos/nodriza morada.png");
            NodrizaVerde = CargarTex("recursos/nodriza verde.png");
            NodrizaAzul = CargarTex("recursos/nodriza azul.png");

            NucleoMorado = CargarTex("recursos/nucleo morado.png", quitarBlancoFondo: true);
            NucleoVerde = CargarTex("recursos/nucleo verde.png", quitarBlancoFondo: true);
            NucleoAzul = CargarTex("recursos/nucleo azul.png", quitarBlancoFondo: true);

            GemaMorada = CargarTex("recursos/gema morada.png");
            GemaRotaMorada = CargarTex("recursos/gema rota morada.png");
            OjoVerde = CargarTex("recursos/ojo verde.png");
            OjoVerdeRoto = CargarTex("recursos/ojo verde roto.png");
            GemaAzul = CargarTex("recursos/gema azul.png");
            GemaAzulRota = CargarTex("recursos/gema azul rota.png");

            TorretaNodriza = CargarTex("recursos/Torreta nodriza.png");
            TorretaNodrizaAzul = CargarTex("recursos/torreta nodriza azul.png");

            Raylib.InitAudioDevice();
            audioInicializado = Raylib.IsAudioDeviceReady();

            if (audioInicializado)
            {
                MusicaMenu = Raylib.LoadMusicStream("recursos/menu.mp3");
                MusicaAmbiente = Raylib.LoadMusicStream("recursos/ambiente.mp3");

                MusicaMenu.Looping = true;
                MusicaAmbiente.Looping = true;

                Raylib.SetMusicVolume(MusicaMenu, 0.45f);
                Raylib.SetMusicVolume(MusicaAmbiente, 0.35f);

                SonidoClicBoton = Raylib.LoadSound("recursos/clic en boton.mp3");
                SonidoCursorBoton = Raylib.LoadSound("recursos/cursor en boron.mp3");
                SonidoGameOver = Raylib.LoadSound("recursos/game over.mp3");
                SonidoExplosionNaves = Raylib.LoadSound("recursos/explosion naves.mp3");
                SonidoPropulsorEnemigo = Raylib.LoadSound("recursos/propulsor enemigo.mp3");
                SonidoPropulsorJugador = Raylib.LoadSound("recursos/propulsor jugador.mp3");
                SonidoExplosionGemasOjos = Raylib.LoadSound("recursos/explosion gemas_ojos.mp3");
                SonidoDisparoJugador = Raylib.LoadSound("recursos/disparo jugador.mp3");
                SonidoDisparoEnemigo = Raylib.LoadSound("recursos/disparo enemigo.mp3");

                Raylib.SetSoundVolume(SonidoClicBoton, 0.70f);
                Raylib.SetSoundVolume(SonidoCursorBoton, 0.45f);
                Raylib.SetSoundVolume(SonidoGameOver, 0.80f);
                Raylib.SetSoundVolume(SonidoExplosionNaves, 0.65f);
                Raylib.SetSoundVolume(SonidoPropulsorEnemigo, 0.25f);
                Raylib.SetSoundVolume(SonidoPropulsorJugador, 0.35f);
                Raylib.SetSoundVolume(SonidoExplosionGemasOjos, 0.70f);
                Raylib.SetSoundVolume(SonidoDisparoJugador, 0.40f);
                Raylib.SetSoundVolume(SonidoDisparoEnemigo, 0.35f);
            }
        }

        public static void AlternarSilencioAudio(EstadoJuego estadoActual, bool pausado)
        {
            AudioSilenciado = !AudioSilenciado;
            if (!audioInicializado) return;

            if (AudioSilenciado)
            {
                Raylib.SetMasterVolume(0f);

                if (Raylib.IsMusicStreamPlaying(MusicaMenu))
                    Raylib.PauseMusicStream(MusicaMenu);
                if (Raylib.IsMusicStreamPlaying(MusicaAmbiente))
                    Raylib.PauseMusicStream(MusicaAmbiente);
            }
            else
            {
                Raylib.SetMasterVolume(1f);

                if (estadoActual == EstadoJuego.MenuPrincipal)
                {
                    if (Raylib.IsMusicStreamPlaying(MusicaAmbiente))
                        Raylib.StopMusicStream(MusicaAmbiente);

                    if (!Raylib.IsMusicStreamPlaying(MusicaMenu))
                        Raylib.PlayMusicStream(MusicaMenu);
                    else
                        Raylib.ResumeMusicStream(MusicaMenu);
                }
                else
                {
                    if (Raylib.IsMusicStreamPlaying(MusicaMenu))
                        Raylib.StopMusicStream(MusicaMenu);

                    Raylib.SetMusicVolume(MusicaAmbiente, pausado ? 0.12f : 0.35f);
                    if (!Raylib.IsMusicStreamPlaying(MusicaAmbiente))
                        Raylib.PlayMusicStream(MusicaAmbiente);
                    else
                        Raylib.ResumeMusicStream(MusicaAmbiente);
                }
            }
        }

        public static void ActualizarMusica(float dt, EstadoJuego estadoActual, bool pausado)
        {
            if (!audioInicializado) return;

            if (cooldownPropulsorEnemigo > 0f) cooldownPropulsorEnemigo -= dt;
            if (cooldownPropulsorJugador > 0f) cooldownPropulsorJugador -= dt;

            if (AudioSilenciado) return;

            if (estadoActual == EstadoJuego.MenuPrincipal)
            {
                if (Raylib.IsMusicStreamPlaying(MusicaAmbiente))
                    Raylib.StopMusicStream(MusicaAmbiente);

                if (!Raylib.IsMusicStreamPlaying(MusicaMenu))
                    Raylib.PlayMusicStream(MusicaMenu);

                Raylib.UpdateMusicStream(MusicaMenu);
            }
            else
            {
                if (Raylib.IsMusicStreamPlaying(MusicaMenu))
                    Raylib.StopMusicStream(MusicaMenu);

                if (!Raylib.IsMusicStreamPlaying(MusicaAmbiente))
                    Raylib.PlayMusicStream(MusicaAmbiente);

                Raylib.SetMusicVolume(MusicaAmbiente, pausado ? 0.12f : 0.35f);
                Raylib.UpdateMusicStream(MusicaAmbiente);
            }
        }

        public static void ReproducirSonido(Sound sonido, float volumen = -1f)
        {
            if (!audioInicializado || AudioSilenciado) return;
            if (volumen >= 0f)
                Raylib.SetSoundVolume(sonido, volumen);
            Raylib.PlaySound(sonido);
        }

        public static void ReproducirPropulsorJugador()
        {
            if (!audioInicializado || AudioSilenciado || cooldownPropulsorJugador > 0f) return;
            Raylib.PlaySound(SonidoPropulsorJugador);
            cooldownPropulsorJugador = 0.22f;
        }

        public static void ReproducirPropulsorEnemigo()
        {
            if (!audioInicializado || AudioSilenciado || cooldownPropulsorEnemigo > 0f) return;
            Raylib.PlaySound(SonidoPropulsorEnemigo);
            cooldownPropulsorEnemigo = 0.45f;
        }

        public static void DescargarTodo()
        {
            Raylib.UnloadFont(FuenteJuego);

            Raylib.UnloadTexture(NaveJugador);
            Raylib.UnloadTexture(NaveMorada);
            Raylib.UnloadTexture(NaveVerde);
            Raylib.UnloadTexture(NaveAzul);

            Raylib.UnloadTexture(NodrizaMorada);
            Raylib.UnloadTexture(NodrizaVerde);
            Raylib.UnloadTexture(NodrizaAzul);

            Raylib.UnloadTexture(NucleoMorado);
            Raylib.UnloadTexture(NucleoVerde);
            Raylib.UnloadTexture(NucleoAzul);

            Raylib.UnloadTexture(GemaMorada);
            Raylib.UnloadTexture(GemaRotaMorada);
            Raylib.UnloadTexture(OjoVerde);
            Raylib.UnloadTexture(OjoVerdeRoto);
            Raylib.UnloadTexture(GemaAzul);
            Raylib.UnloadTexture(GemaAzulRota);

            Raylib.UnloadTexture(TorretaNodriza);
            Raylib.UnloadTexture(TorretaNodrizaAzul);

            if (audioInicializado)
            {
                Raylib.StopMusicStream(MusicaMenu);
                Raylib.StopMusicStream(MusicaAmbiente);
                Raylib.UnloadMusicStream(MusicaMenu);
                Raylib.UnloadMusicStream(MusicaAmbiente);

                Raylib.UnloadSound(SonidoClicBoton);
                Raylib.UnloadSound(SonidoCursorBoton);
                Raylib.UnloadSound(SonidoGameOver);
                Raylib.UnloadSound(SonidoExplosionNaves);
                Raylib.UnloadSound(SonidoPropulsorEnemigo);
                Raylib.UnloadSound(SonidoPropulsorJugador);
                Raylib.UnloadSound(SonidoExplosionGemasOjos);
                Raylib.UnloadSound(SonidoDisparoJugador);
                Raylib.UnloadSound(SonidoDisparoEnemigo);

                Raylib.CloseAudioDevice();
                audioInicializado = false;
            }
        }

        public static void DibujarSprite(Texture2D tex, Vector2 pos, float ancho, float alto, float rotacionGrados, Color tinte)
        {
            Rectangle origen = new Rectangle(0, 0, tex.Width, tex.Height);
            Rectangle destino = new Rectangle(pos.X, pos.Y, ancho, alto);
            Vector2 pivote = new Vector2(ancho / 2f, alto / 2f);
            Raylib.DrawTexturePro(tex, origen, destino, pivote, rotacionGrados, tinte);
        }

        public static void DibujarSpriteConAspecto(Texture2D tex, Vector2 pos, float anchoObjetivo, float rotacionGrados, Color tinte)
        {
            float ratio = tex.Height / (float)tex.Width;
            DibujarSprite(tex, pos, anchoObjetivo, anchoObjetivo * ratio, rotacionGrados, tinte);
        }

        public static void DibujarLlamaEstilizada(Vector2 basePos, float anguloEmpuje, float ancho, float largo, float tiempoTotal, Color colorExterior)
        {
            float angLlama = anguloEmpuje + MathF.PI;
            Vector2 dir = new Vector2(MathF.Sin(angLlama), -MathF.Cos(angLlama));
            Vector2 perp = new Vector2(MathF.Cos(angLlama), MathF.Sin(angLlama));

            float onda = MathF.Sin(tiempoTotal * 38f) * 0.08f;
            float l = largo * (1f + onda);
            float a = ancho * 0.5f;

            Vector2[] ConstruirPoligono(float escalaA, float escalaL, float puntaExtra)
            {
                float w = a * escalaA;
                float len = l * escalaL;
                float c1 = len * 0.34f;
                float c2 = len * 0.68f;

                return new[]
                {
                    basePos - perp * w + dir * (len * 0.04f),
                    basePos - perp * (w * 1.12f) + dir * c1,
                    basePos - perp * (w * 0.52f) + dir * (c1 * 0.82f),
                    basePos - perp * (w * 0.86f) + dir * c2,
                    basePos - perp * (w * 0.32f) + dir * (c2 * 0.88f),
                    basePos + dir * (len + puntaExtra),
                    basePos + perp * (w * 0.32f) + dir * (c2 * 0.88f),
                    basePos + perp * (w * 0.86f) + dir * c2,
                    basePos + perp * (w * 0.52f) + dir * (c1 * 0.82f),
                    basePos + perp * (w * 1.12f) + dir * c1,
                    basePos + perp * w + dir * (len * 0.04f)
                };
            }

            void RellenarAbanico(Vector2[] pts, Color col)
            {
                for (int i = 1; i < pts.Length - 1; i++)
                {
                    float cross = (pts[i].X - pts[0].X) * (pts[i + 1].Y - pts[0].Y) - (pts[i].Y - pts[0].Y) * (pts[i + 1].X - pts[0].X);
                    if (cross < 0)
                        Raylib.DrawTriangle(pts[0], pts[i], pts[i + 1], col);
                    else
                        Raylib.DrawTriangle(pts[0], pts[i + 1], pts[i], col);
                }
            }

            Color colorMedio = new Color(255, 214, 48, 255);
            Color colorNucleo = new Color(255, 250, 198, 255);

            RellenarAbanico(ConstruirPoligono(1.00f, 1.00f, 1.2f), colorExterior);
            RellenarAbanico(ConstruirPoligono(0.66f, 0.72f, 0.4f), colorMedio);
            RellenarAbanico(ConstruirPoligono(0.34f, 0.42f, 0.0f), colorNucleo);
        }
    }
}