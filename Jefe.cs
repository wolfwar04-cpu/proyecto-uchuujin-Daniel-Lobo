using Uchuujin;
using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;

namespace Uchuujin
{
    class Jefe
    {
        private struct CajaRotada
        {
            public Vector2 Centro;
            public Vector2 EjeX;
            public Vector2 EjeY;
            public float MedioAncho;
            public float MedioAlto;
        }

        public Vector2 Posicion;
        public int Nivel;
        public float Escala = 1.30f;
        public bool Activo;
        public int VidaNucleo;
        public int VidaNucleoMaxima;

        public List<GemaJefe> Gemas = new List<GemaJefe>();
        private List<TorretaJefe> torretas = new List<TorretaJefe>();
        private List<LaserRiel> laseresRiel = new List<LaserRiel>();
        private float cooldownSpawn;
        private bool esperandoCooldownOleada;
        private bool nucleoYaActivado;
        private float timerLaseresDesactivadosNivel3;
        private bool esperandoSpawnTrasLaserNivel3;
        private Vector2 jugadorVelocidadFallback = new Vector2(0f, 1f);

        private static readonly Vector2[] ZonasAmarillasNivel1 =
        {
            new Vector2(-415f, -52f),
            new Vector2(-315f, -52f),
            new Vector2(-215f, -52f),
            new Vector2(215f, -52f),
            new Vector2(315f, -52f),
            new Vector2(415f, -52f)
        };

        private static readonly Vector2[] ZonasNucleoNivel2 =
        {
            new Vector2(-118f, -138f),
            new Vector2(118f, -138f),
            new Vector2(-118f, 138f),
            new Vector2(118f, 138f)
        };

        private static readonly Vector2[] ZonasCianNivel2 =
        {
            new Vector2(-118f, -86f),
            new Vector2(0f, -138f),
            new Vector2(118f, -86f),
            new Vector2(-118f, 86f),
            new Vector2(0f, 138f),
            new Vector2(118f, 86f)
        };

        private static readonly Vector2[] ZonasMoradasNivel3 =
        {
            new Vector2(-238f, -238f),
            new Vector2(238f, -238f),
            new Vector2(-238f, 238f),
            new Vector2(238f, 238f)
        };

        private static readonly Vector2[] ZonasNucleoNivel3 =
        {
            new Vector2(238f, -238f),
            new Vector2(-238f, 238f)
        };

        private static readonly Vector2[] HuecosVerdesNivel3 =
        {
            new Vector2(0f, -252f),
            new Vector2(0f, 252f),
            new Vector2(-252f, 0f),
            new Vector2(252f, 0f)
        };

        public bool NucleoActivo
        {
            get
            {
                foreach (var g in Gemas)
                    if (!g.Destruido) return false;
                return true;
            }
        }

        public int GemasRestantes
        {
            get
            {
                int c = 0;
                foreach (var g in Gemas)
                    if (!g.Destruido) c++;
                return c;
            }
        }

        public bool LaseresNivel3Activos => Nivel == 3 && !NucleoActivo && timerLaseresDesactivadosNivel3 <= 0f;

        public Jefe(Vector2 pos, int nivel)
        {
            Posicion = pos;
            ConfigurarNivel(nivel);
        }

        public void ConfigurarNivel(int nivel)
        {
            Nivel = nivel;
            Posicion = Vector2.Zero;
            Activo = false;
            Gemas.Clear();
            torretas.Clear();
            laseresRiel.Clear();
            cooldownSpawn = 0f;
            esperandoCooldownOleada = false;
            nucleoYaActivado = false;
            timerLaseresDesactivadosNivel3 = 0f;
            esperandoSpawnTrasLaserNivel3 = false;

            if (nivel == 1)
            {
                VidaNucleoMaxima = 600;
                VidaNucleo = VidaNucleoMaxima;

                float ratio = 1058f / 920f;
                float[] xsArriba = { 237f * ratio, 304f * ratio, 371f * ratio };
                float[] xsAbajo = { 203f * ratio, 270f * ratio, 337f * ratio, 404f * ratio };
                float tamGema = 54f;

                foreach (int signo in new[] { -1, 1 })
                {
                    float ajusteX = (signo == 1) ? -12f * ratio : 14f * ratio;
                    float ajusteY = (signo == -1) ? -1.5f * ratio : 0f;

                    foreach (float x in xsArriba)
                        Gemas.Add(new GemaJefe(new Vector2(x * signo + ajusteX, (9.5f + ajusteY) * ratio), 80, tamGema));

                    foreach (float x in xsAbajo)
                        Gemas.Add(new GemaJefe(new Vector2(x * signo + ajusteX, (32.5f + ajusteY) * ratio), 80, tamGema));
                }

                torretas.Add(new TorretaJefe(new Vector2(-114f, 90f), 1));
                torretas.Add(new TorretaJefe(new Vector2(114f, 90f), 1));
            }
            else if (nivel == 2)
            {
                VidaNucleoMaxima = 1100;
                VidaNucleo = VidaNucleoMaxima;

                (float x, float y, float tam)[] puntosAlaArriba =
                {
                    (280f, -93f, 78f),
                    (365f, -99f, 66f),
                    (442f, -105f, 55f)
                };

                (float x, float y, float tam)[] puntosAlaAbajo =
                {
                    (280f, 85f, 78f),
                    (365f, 91f, 66f),
                    (442f, 97f, 55f)
                };

                foreach (int sx in new[] { -1, 1 })
                {
                    float ajusteX = (sx == 1) ? -9f : 0f;

                    foreach (var p in puntosAlaArriba)
                        Gemas.Add(new GemaJefe(new Vector2(p.x * sx + ajusteX, p.y), 110, p.tam));

                    foreach (var p in puntosAlaAbajo)
                        Gemas.Add(new GemaJefe(new Vector2(p.x * sx + ajusteX, p.y), 110, p.tam));
                }

                torretas.Add(new TorretaJefe(new Vector2(-196f, -137f), 2));
                torretas.Add(new TorretaJefe(new Vector2(191f, -137f), 2));
                torretas.Add(new TorretaJefe(new Vector2(-196f, 129f), 2));
                torretas.Add(new TorretaJefe(new Vector2(191f, 129f), 2));
            }
            else
            {
                VidaNucleoMaxima = 850;
                VidaNucleo = VidaNucleoMaxima;

                Gemas.Add(new GemaJefe(new Vector2(0f, -176f), 140, 42f, 0f));
                Gemas.Add(new GemaJefe(new Vector2(0f, 167f), 140, 42f, 0f));
                Gemas.Add(new GemaJefe(new Vector2(-176f, 0f), 140, 42f, 0f));
                Gemas.Add(new GemaJefe(new Vector2(176f, 0f), 140, 42f, 0f));

                torretas.Add(new TorretaJefe(new Vector2(-248f, -228f), 3));
                torretas.Add(new TorretaJefe(new Vector2(248f, -228f), 3));
                torretas.Add(new TorretaJefe(new Vector2(-248f, 218f), 3));
                torretas.Add(new TorretaJefe(new Vector2(248f, 218f), 3));

                Color colorLaserVerde = new Color(152, 214, 68, 255);
                laseresRiel.Add(new LaserRiel(new Vector2(-96f, -290f), new Vector2(96f, -290f), colorLaserVerde, 18, true));
                laseresRiel.Add(new LaserRiel(new Vector2(-96f, 275f), new Vector2(96f, 275f), colorLaserVerde, 18, true));
                laseresRiel.Add(new LaserRiel(new Vector2(-305f, -76f), new Vector2(-305f, 76f), colorLaserVerde, 18, false));
                laseresRiel.Add(new LaserRiel(new Vector2(305f, -76f), new Vector2(305f, 76f), colorLaserVerde, 18, false));
            }
        }

        private Rectangle CrearRectanguloCentrado(float offsetLocalX, float offsetLocalY, float anchoLocal, float altoLocal)
        {
            float anchoMundo = anchoLocal * Escala;
            float altoMundo = altoLocal * Escala;
            float centroX = Posicion.X + offsetLocalX * Escala;
            float centroY = Posicion.Y + offsetLocalY * Escala;
            return new Rectangle(centroX - anchoMundo / 2f, centroY - altoMundo / 2f, anchoMundo, altoMundo);
        }

        private Rectangle[] ObtenerHitboxesAlas()
        {
            if (Nivel == 1)
            {
                float anchoAla = 300f;
                float altoAla = 100f;
                float offsetX = 315f;
                float offsetY = 45f;

                return new[]
                {
                    CrearRectanguloCentrado(-offsetX, offsetY, anchoAla, altoAla),
                    CrearRectanguloCentrado(offsetX, offsetY, anchoAla, altoAla)
                };
            }

            if (Nivel == 2)
            {
                float anchoAla = 400f;
                float altoAla = 110f;
                float offsetX = 285f;
                float offsetYArriba = -99f;
                float offsetYAbajo = 91f;

                return new[]
                {
                    CrearRectanguloCentrado(-offsetX, offsetYArriba, anchoAla, altoAla),
                    CrearRectanguloCentrado(offsetX, offsetYArriba, anchoAla, altoAla),
                    CrearRectanguloCentrado(-offsetX, offsetYAbajo, anchoAla, altoAla),
                    CrearRectanguloCentrado(offsetX, offsetYAbajo, anchoAla, altoAla)
                };
            }

            return Array.Empty<Rectangle>();
        }

        private CajaRotada CrearCajaDiagonal(float offsetLocalX, float offsetLocalY, float anchoLocal, float altoLocal, float anguloRad)
        {
            float c = MathF.Cos(anguloRad);
            float s = MathF.Sin(anguloRad);
            return new CajaRotada
            {
                Centro = P(offsetLocalX, offsetLocalY),
                EjeX = new Vector2(c, s),
                EjeY = new Vector2(-s, c),
                MedioAncho = (anchoLocal * 0.5f) * Escala,
                MedioAlto = (altoLocal * 0.5f) * Escala
            };
        }

        private CajaRotada[] ObtenerModulosDiagonalesNivel3()
        {
            if (Nivel != 3)
                return Array.Empty<CajaRotada>();

            float anchoModulo = 280f;
            float altoModulo = 75f;
            float distCentro = 225f;
            float ang45 = MathF.PI / 4f;

            return new[]
            {
                CrearCajaDiagonal(-distCentro, -distCentro, anchoModulo, altoModulo, -ang45),
                CrearCajaDiagonal(distCentro, -distCentro, anchoModulo, altoModulo, ang45),
                CrearCajaDiagonal(-distCentro, distCentro, anchoModulo, altoModulo, ang45),
                CrearCajaDiagonal(distCentro, distCentro, anchoModulo, altoModulo, -ang45)
            };
        }

        private static bool PuntoDentroCajaRotada(Vector2 punto, in CajaRotada caja)
        {
            Vector2 rel = punto - caja.Centro;
            float lx = MathF.Abs(Vector2.Dot(rel, caja.EjeX));
            float ly = MathF.Abs(Vector2.Dot(rel, caja.EjeY));
            return lx <= caja.MedioAncho && ly <= caja.MedioAlto;
        }

        private static void ResolverColisionCirculoCajaRotada(ref Vector2 posCirculo, ref Vector2 velCirculo, float radio, in CajaRotada caja)
        {
            Vector2 rel = posCirculo - caja.Centro;
            float lx = Vector2.Dot(rel, caja.EjeX);
            float ly = Vector2.Dot(rel, caja.EjeY);

            float clampedX = Math.Clamp(lx, -caja.MedioAncho, caja.MedioAncho);
            float clampedY = Math.Clamp(ly, -caja.MedioAlto, caja.MedioAlto);

            float dx = lx - clampedX;
            float dy = ly - clampedY;
            float distSq = dx * dx + dy * dy;

            if (distSq >= radio * radio)
                return;

            Vector2 normalMundo;
            float penetracion;

            if (distSq > 0.000001f)
            {
                float dist = MathF.Sqrt(distSq);
                Vector2 normalLocal = new Vector2(dx / dist, dy / dist);
                normalMundo = caja.EjeX * normalLocal.X + caja.EjeY * normalLocal.Y;
                penetracion = radio - dist;
            }
            else
            {
                float penX = caja.MedioAncho - Math.Abs(lx);
                float penY = caja.MedioAlto - Math.Abs(ly);
                if (penX < penY)
                {
                    float signoX = lx >= 0f ? 1f : -1f;
                    normalMundo = caja.EjeX * signoX;
                    penetracion = penX + radio;
                }
                else
                {
                    float signoY = ly >= 0f ? 1f : -1f;
                    normalMundo = caja.EjeY * signoY;
                    penetracion = penY + radio;
                }
            }

            posCirculo += normalMundo * penetracion;
            float velHaciaCaja = Vector2.Dot(velCirculo, -normalMundo);
            if (velHaciaCaja > 0f)
                velCirculo += normalMundo * velHaciaCaja;
        }

        public void Activar(List<Enemigo> enemigos)
        {
            Posicion = Vector2.Zero;
            Activo = true;
            cooldownSpawn = 0f;
            esperandoCooldownOleada = false;
            nucleoYaActivado = false;
            timerLaseresDesactivadosNivel3 = 0f;
            esperandoSpawnTrasLaserNivel3 = false;

            if (Nivel == 2)
            {
                for (int i = 0; i < ZonasCianNivel2.Length; i++)
                {
                    Vector2 posSpawn = P(ZonasCianNivel2[i].X, ZonasCianNivel2[i].Y);
                    enemigos.Add(new Enemigo(posSpawn, MathF.PI, 150, esDelJefe: true, tipoNivel: 2));
                }
            }
            else if (Nivel == 3)
            {
                for (int i = 0; i < ZonasMoradasNivel3.Length; i++)
                {
                    Vector2 posSpawn = P(ZonasMoradasNivel3[i].X, ZonasMoradasNivel3[i].Y);
                    enemigos.Add(new Enemigo(posSpawn, MathF.PI, 200, esDelJefe: true, tipoNivel: 3));
                }
            }
        }

        private void SpawnearCuatroNavesNucleoNivel1(List<Enemigo> enemigos)
        {
            int[] indicesLados = { 1, 2, 3, 4 };
            for (int i = 0; i < indicesLados.Length; i++)
            {
                Vector2 offset = ZonasAmarillasNivel1[indicesLados[i]];
                enemigos.Add(new Enemigo(P(offset.X, offset.Y), MathF.PI, 100, esDelJefe: true, tipoNivel: 1));
            }
        }

        private void SpawnearCuatroNavesNucleoNivel2(List<Enemigo> enemigos)
        {
            for (int i = 0; i < ZonasNucleoNivel2.Length; i++)
            {
                Vector2 offset = ZonasNucleoNivel2[i];
                enemigos.Add(new Enemigo(P(offset.X, offset.Y), MathF.PI, 150, esDelJefe: true, tipoNivel: 2));
            }
        }

        private void SpawnearDosNavesNucleoNivel3(List<Enemigo> enemigos)
        {
            for (int i = 0; i < ZonasNucleoNivel3.Length; i++)
            {
                Vector2 offset = ZonasNucleoNivel3[i];
                enemigos.Add(new Enemigo(P(offset.X, offset.Y), MathF.PI, 200, esDelJefe: true, tipoNivel: 3));
            }
        }

        private int ContarNavesVivasDelJefe(List<Enemigo> enemigos, int tipoNivel)
        {
            int vivos = 0;
            foreach (var e in enemigos)
            {
                if (e.EsDelJefe && e.TipoNivel == tipoNivel && e.Vida > 0)
                    vivos++;
            }
            return vivos;
        }

        private Vector2 ObtenerDireccionExpulsionNivel3(Vector2 deltaDesdeCentro)
        {
            if (deltaDesdeCentro.LengthSquared() > 0.0001f)
                return Vector2.Normalize(deltaDesdeCentro);

            if (jugadorVelocidadFallback.LengthSquared() > 0.0001f)
                return Vector2.Normalize(jugadorVelocidadFallback);

            return new Vector2(0f, 1f);
        }

        private bool JugadorAtrapadoEnHitboxNodrizaNivel3(Nave jugador, float radioCascoNivel3, CajaRotada[] modulos)
        {
            Vector2 delta = jugador.Posicion - Posicion;
            if (delta.LengthSquared() < (radioCascoNivel3 + Nave.RadioColision * 0.5f) * (radioCascoNivel3 + Nave.RadioColision * 0.5f))
                return true;

            foreach (var modulo in modulos)
            {
                if (PuntoDentroCajaRotada(jugador.Posicion, in modulo))
                    return true;
            }

            return false;
        }

        public void ResolverColisionConJugador(Nave jugador)
        {
            if (!Activo || VidaNucleo <= 0 || jugador.Vida <= 0) return;

            jugadorVelocidadFallback = jugador.Velocidad;

            if (Nivel == 3)
            {
                float radioCascoNivel3 = 295f * Escala;
                float minDistNivel3 = radioCascoNivel3 + Nave.RadioColision + 6f;
                Vector2 deltaN3 = jugador.Posicion - Posicion;
                float distN3 = deltaN3.Length();
                CajaRotada[] modulosN3 = ObtenerModulosDiagonalesNivel3();

                if (!NucleoActivo && JugadorAtrapadoEnHitboxNodrizaNivel3(jugador, radioCascoNivel3, modulosN3))
                {
                    Vector2 normalSalida = ObtenerDireccionExpulsionNivel3(deltaN3);
                    jugador.Posicion = Posicion + normalSalida * (minDistNivel3 + 10f);
                    jugador.Velocidad = normalSalida * 280f;
                    return;
                }

                if (distN3 < minDistNivel3)
                {
                    Vector2 normalSalida = ObtenerDireccionExpulsionNivel3(deltaN3);
                    jugador.Posicion = Posicion + normalSalida * minDistNivel3;

                    float velHaciaCentro = Vector2.Dot(jugador.Velocidad, -normalSalida);
                    if (velHaciaCentro > 0f)
                        jugador.Velocidad += normalSalida * velHaciaCentro;

                    if (Vector2.Dot(jugador.Velocidad, normalSalida) < 220f)
                        jugador.Velocidad = normalSalida * 240f;
                }
            }
            else
            {
                float radioNucleoMundo = (Nivel == 1 ? 58f : 40f) * Escala;
                float radioNodriza = radioNucleoMundo + 30f;

                Vector2 delta = jugador.Posicion - Posicion;
                float dist = delta.Length();
                float minDist = radioNodriza + Nave.RadioColision;

                if (dist < minDist)
                {
                    Vector2 normal = dist > 0.0001f ? delta / dist : new Vector2(0f, 1f);
                    jugador.Posicion = Posicion + normal * minDist;

                    float velHaciaCentro = Vector2.Dot(jugador.Velocidad, -normal);
                    if (velHaciaCentro > 0f)
                    {
                        jugador.Velocidad += normal * velHaciaCentro;
                    }
                }
            }

            foreach (var ala in ObtenerHitboxesAlas())
            {
                float closestX = Math.Clamp(jugador.Posicion.X, ala.X, ala.X + ala.Width);
                float closestY = Math.Clamp(jugador.Posicion.Y, ala.Y, ala.Y + ala.Height);
                Vector2 diff = jugador.Posicion - new Vector2(closestX, closestY);
                float dSq = diff.LengthSquared();

                if (dSq < Nave.RadioColision * Nave.RadioColision)
                {
                    float d = MathF.Sqrt(dSq);
                    Vector2 normal = d > 0.0001f
                        ? diff / d
                        : new Vector2(0f, jugador.Posicion.Y < ala.Y + ala.Height / 2f ? -1f : 1f);

                    float penetracion = Nave.RadioColision - d;
                    jugador.Posicion += normal * penetracion;

                    float velHaciaAla = Vector2.Dot(jugador.Velocidad, -normal);
                    if (velHaciaAla > 0f)
                        jugador.Velocidad += normal * velHaciaAla;
                }
            }

            if (Nivel == 3)
            {
                foreach (var modulo in ObtenerModulosDiagonalesNivel3())
                {
                    ResolverColisionCirculoCajaRotada(ref jugador.Posicion, ref jugador.Velocidad, Nave.RadioColision, in modulo);
                }

                if (LaseresNivel3Activos)
                {
                    float radioBarreraLaser = 7f * Escala + Nave.RadioColision;
                    foreach (var lr in laseresRiel)
                    {
                        lr.ResolverBloqueoCirculo(Posicion, Escala, ref jugador.Posicion, ref jugador.Velocidad, radioBarreraLaser);
                    }
                }
            }
        }

        private static bool SegmentosSeCruzan(Vector2 p1, Vector2 p2, Vector2 q1, Vector2 q2)
        {
            static float Orientacion(Vector2 a, Vector2 b, Vector2 c)
                => (b.X - a.X) * (c.Y - a.Y) - (b.Y - a.Y) * (c.X - a.X);

            float o1 = Orientacion(p1, p2, q1);
            float o2 = Orientacion(p1, p2, q2);
            float o3 = Orientacion(q1, q2, p1);
            float o4 = Orientacion(q1, q2, p2);

            return ((o1 > 0f && o2 < 0f) || (o1 < 0f && o2 > 0f)) &&
                   ((o3 > 0f && o4 < 0f) || (o3 < 0f && o4 > 0f));
        }

        private bool BalaPasaPorHuecoVerde(Vector2 prevPos, Vector2 currPos, float radioBala)
        {
            if (NucleoActivo)
                return true;

            float radioHueco = 34f * Escala;
            for (int i = 0; i < HuecosVerdesNivel3.Length; i++)
            {
                if (i < laseresRiel.Count && LaseresNivel3Activos)
                    continue;

                Vector2 centroHueco = P(HuecosVerdesNivel3[i].X, HuecosVerdesNivel3[i].Y);
                if (Vector2.Distance(currPos, centroHueco) <= radioHueco + radioBala ||
                    Vector2.Distance(prevPos, centroHueco) <= radioHueco + radioBala)
                {
                    return true;
                }
            }
            return false;
        }

        public bool ProcesarImpactoLaser(Vector2 prevPos, Vector2 posLaser, int danio, bool esDelJugador)
        {
            if (!Activo || VidaNucleo <= 0 || !esDelJugador) return false;

            if (Nivel == 3)
            {
                if (LaseresNivel3Activos)
                {
                    float radioBloqueoHaz = 7f * Escala + 3f;
                    Vector2 midPos = (prevPos + posLaser) * 0.5f;

                    foreach (var lr in laseresRiel)
                    {
                        lr.ObtenerSegmentoMundo(Posicion, Escala, out Vector2 a, out Vector2 b);
                        if (SegmentosSeCruzan(prevPos, posLaser, a, b) ||
                            LaserRiel.DistanciaPuntoASegmento(posLaser, a, b) <= radioBloqueoHaz ||
                            LaserRiel.DistanciaPuntoASegmento(prevPos, a, b) <= radioBloqueoHaz ||
                            LaserRiel.DistanciaPuntoASegmento(midPos, a, b) <= radioBloqueoHaz)
                        {
                            return true;
                        }
                    }
                }
                else if (!NucleoActivo)
                {
                    foreach (var gema in Gemas)
                    {
                        if (gema.Destruido) continue;
                        Vector2 posGemaMundo = Posicion + gema.OffsetLocal * Escala;
                        float r = gema.RadioHitbox * Escala + 4f;
                        if (LaserRiel.DistanciaPuntoASegmento(posGemaMundo, prevPos, posLaser) <= r ||
                            Vector2.DistanceSquared(posLaser, posGemaMundo) <= r * r)
                        {
                            gema.Vida = Math.Max(0, gema.Vida - danio);
                            if (gema.Destruido)
                                Recursos.ReproducirSonido(Recursos.SonidoExplosionGemasOjos);
                            return true;
                        }
                    }
                }

                foreach (var modulo in ObtenerModulosDiagonalesNivel3())
                {
                    if (PuntoDentroCajaRotada(posLaser, in modulo) || PuntoDentroCajaRotada(prevPos, in modulo))
                    {
                        return true;
                    }
                }

                if (!BalaPasaPorHuecoVerde(prevPos, posLaser, 4f))
                {
                    float radioEscudoVerde = 182f * Escala;
                    if (Vector2.DistanceSquared(posLaser, Posicion) <= radioEscudoVerde * radioEscudoVerde)
                    {
                        return true;
                    }
                }
            }

            if (!NucleoActivo)
            {
                foreach (var gema in Gemas)
                {
                    if (gema.Destruido) continue;
                    Vector2 posGemaMundo = Posicion + gema.OffsetLocal * Escala;
                    float r = gema.RadioHitbox * Escala + 4f;
                    if (LaserRiel.DistanciaPuntoASegmento(posGemaMundo, prevPos, posLaser) <= r ||
                        Vector2.DistanceSquared(posLaser, posGemaMundo) <= r * r)
                    {
                        gema.Vida = Math.Max(0, gema.Vida - danio);
                        if (gema.Destruido)
                            Recursos.ReproducirSonido(Recursos.SonidoExplosionGemasOjos);
                        return true;
                    }
                }

                Vector2 centroNucleoBloqueado = (Nivel == 1)
                    ? P(4.5f, 11f)
                    : (Nivel == 2 ? P(-5f, -3f) : P(0f, -6f));
                float radioNucleoBloqueado = (Nivel == 1 ? 52f : (Nivel == 2 ? 38f : 48f)) * Escala;
                if (Vector2.DistanceSquared(posLaser, centroNucleoBloqueado) <= radioNucleoBloqueado * radioNucleoBloqueado)
                {
                    return true;
                }
            }
            else
            {
                Vector2 centroNucleo = (Nivel == 1)
                    ? P(4.5f, 11f)
                    : (Nivel == 2 ? P(-5f, -3f) : P(0f, -6f));
                float radioNucleo = (Nivel == 1 ? 52f : (Nivel == 2 ? 38f : 48f)) * Escala;
                if (Vector2.DistanceSquared(posLaser, centroNucleo) <= radioNucleo * radioNucleo)
                {
                    VidaNucleo = Math.Max(0, VidaNucleo - 25);
                    if (VidaNucleo == 0)
                        Recursos.ReproducirSonido(Recursos.SonidoExplosionNaves, 0.90f);
                    return true;
                }
            }

            return false;
        }

        public void Actualizar(float dt, float tiempoTotal, Nave jugador, List<Enemigo> enemigos, List<Laser> laseres)
        {
            if (!Activo || VidaNucleo <= 0) return;

            Posicion.X = 0f;
            Posicion.Y = MathF.Sin(tiempoTotal * 2.2f) * 10f;

            if (Nivel == 3)
            {
                if (NucleoActivo)
                {
                    timerLaseresDesactivadosNivel3 = 0f;
                    esperandoSpawnTrasLaserNivel3 = false;

                    if (!nucleoYaActivado)
                    {
                        nucleoYaActivado = true;
                        esperandoCooldownOleada = false;
                        cooldownSpawn = 0f;
                        SpawnearDosNavesNucleoNivel3(enemigos);
                    }
                    else
                    {
                        int vivosNucleo3 = ContarNavesVivasDelJefe(enemigos, 3);

                        if (vivosNucleo3 == 0 && !esperandoCooldownOleada)
                        {
                            esperandoCooldownOleada = true;
                            cooldownSpawn = 5.0f;
                        }

                        if (esperandoCooldownOleada)
                        {
                            cooldownSpawn -= dt;
                            if (cooldownSpawn <= 0f && VidaNucleo > 0)
                            {
                                SpawnearDosNavesNucleoNivel3(enemigos);
                                esperandoCooldownOleada = false;
                            }
                        }
                    }
                }
                else
                {
                    int vivosNivel3 = ContarNavesVivasDelJefe(enemigos, 3);

                    if (LaseresNivel3Activos)
                    {
                        if (vivosNivel3 == 0)
                        {
                            timerLaseresDesactivadosNivel3 = 5.0f;
                            esperandoSpawnTrasLaserNivel3 = true;
                        }
                        else if (jugador.Vida > 0)
                        {
                            float radioColision = 18f * Escala;
                            foreach (var lr in laseresRiel)
                            {
                                if (lr.ColisionaConCirculo(Posicion, Escala, jugador.Posicion, radioColision))
                                {
                                    jugador.RecibirDanio(lr.Danio, aplicarInmunidad: true);
                                }
                            }
                        }
                    }
                    else
                    {
                        timerLaseresDesactivadosNivel3 = Math.Max(0f, timerLaseresDesactivadosNivel3 - dt);
                        if (timerLaseresDesactivadosNivel3 <= 0f && esperandoSpawnTrasLaserNivel3)
                        {
                            esperandoSpawnTrasLaserNivel3 = false;
                            for (int i = 0; i < ZonasMoradasNivel3.Length; i++)
                            {
                                Vector2 posSpawn = P(ZonasMoradasNivel3[i].X, ZonasMoradasNivel3[i].Y);
                                enemigos.Add(new Enemigo(posSpawn, MathF.PI, 200, esDelJefe: true, tipoNivel: 3));
                            }
                        }
                    }
                }
            }

            if (!(Nivel == 1 && !NucleoActivo))
            {
                foreach (var t in torretas)
                {
                    t.Actualizar(dt, Posicion, Escala, jugador, laseres);
                }
            }

            if (Nivel == 1)
            {
                if (!NucleoActivo)
                {
                    int vivosJefe = ContarNavesVivasDelJefe(enemigos, 1);

                    if (vivosJefe == 0 && !esperandoCooldownOleada)
                    {
                        esperandoCooldownOleada = true;
                        cooldownSpawn = 5.0f;
                    }

                    if (esperandoCooldownOleada)
                    {
                        cooldownSpawn -= dt;
                        if (cooldownSpawn <= 0f)
                        {
                            for (int i = 0; i < ZonasAmarillasNivel1.Length; i++)
                            {
                                Vector2 posSpawn = P(ZonasAmarillasNivel1[i].X, ZonasAmarillasNivel1[i].Y);
                                enemigos.Add(new Enemigo(posSpawn, MathF.PI, 100, esDelJefe: true, tipoNivel: 1));
                            }
                            esperandoCooldownOleada = false;
                        }
                    }
                }
                else
                {
                    if (!nucleoYaActivado)
                    {
                        nucleoYaActivado = true;
                        esperandoCooldownOleada = false;
                        cooldownSpawn = 0f;
                        SpawnearCuatroNavesNucleoNivel1(enemigos);
                    }
                    else
                    {
                        int vivosNucleo1 = ContarNavesVivasDelJefe(enemigos, 1);

                        if (vivosNucleo1 == 0 && !esperandoCooldownOleada)
                        {
                            esperandoCooldownOleada = true;
                            cooldownSpawn = 5.0f;
                        }

                        if (esperandoCooldownOleada)
                        {
                            cooldownSpawn -= dt;
                            if (cooldownSpawn <= 0f && VidaNucleo > 0)
                            {
                                SpawnearCuatroNavesNucleoNivel1(enemigos);
                                esperandoCooldownOleada = false;
                            }
                        }
                    }
                }
            }
            else if (Nivel == 2)
            {
                if (!NucleoActivo)
                {
                    int vivosNivel2 = ContarNavesVivasDelJefe(enemigos, 2);

                    if (vivosNivel2 == 0 && !esperandoCooldownOleada)
                    {
                        esperandoCooldownOleada = true;
                        cooldownSpawn = 5.0f;
                    }

                    if (esperandoCooldownOleada)
                    {
                        cooldownSpawn -= dt;
                        if (cooldownSpawn <= 0f)
                        {
                            for (int i = 0; i < ZonasCianNivel2.Length; i++)
                            {
                                Vector2 zona = ZonasCianNivel2[i];
                                enemigos.Add(new Enemigo(P(zona.X, zona.Y), MathF.PI, 150, esDelJefe: true, tipoNivel: 2));
                            }
                            esperandoCooldownOleada = false;
                        }
                    }
                }
                else
                {
                    if (!nucleoYaActivado)
                    {
                        nucleoYaActivado = true;
                        esperandoCooldownOleada = false;
                        cooldownSpawn = 0f;
                        SpawnearCuatroNavesNucleoNivel2(enemigos);
                    }
                    else
                    {
                        int vivosNucleo2 = ContarNavesVivasDelJefe(enemigos, 2);

                        if (vivosNucleo2 == 0 && !esperandoCooldownOleada)
                        {
                            esperandoCooldownOleada = true;
                            cooldownSpawn = 5.0f;
                        }

                        if (esperandoCooldownOleada)
                        {
                            cooldownSpawn -= dt;
                            if (cooldownSpawn <= 0f && VidaNucleo > 0)
                            {
                                SpawnearCuatroNavesNucleoNivel2(enemigos);
                                esperandoCooldownOleada = false;
                            }
                        }
                    }
                }
            }
        }

        private Vector2 P(float lx, float ly) => Posicion + new Vector2(lx, ly) * Escala;

        private void DibujarBarraVidaElemento(Vector2 offsetLocal, float offsetLocalY, float anchoBarra, float altoBarra, int vida, int vidaMaxima, Color colorRelleno, Color colorFondo)
        {
            Vector2 pos = P(offsetLocal.X, offsetLocal.Y + offsetLocalY);
            int bx = (int)(pos.X - anchoBarra / 2f);
            int by = (int)pos.Y;
            float pct = Math.Clamp((float)vida / vidaMaxima, 0f, 1f);

            Raylib.DrawRectangle(bx - 1, by - 1, (int)anchoBarra + 2, (int)altoBarra + 2, Raylib.Fade(Color.Black, 0.85f));
            Raylib.DrawRectangle(bx, by, (int)anchoBarra, (int)altoBarra, colorFondo);
            Raylib.DrawRectangle(bx, by, (int)(anchoBarra * pct), (int)altoBarra, colorRelleno);
        }

        public void Dibujar(float tiempoTotal)
        {
            if (!Activo || VidaNucleo <= 0) return;

            if (Nivel == 1)
            {
                if (NucleoActivo)
                {
                    foreach (var t in torretas)
                        t.Dibujar(Posicion, Escala);
                }

                Recursos.DibujarSpriteConAspecto(Recursos.NodrizaMorada, Posicion, 1058f * Escala, 0f, Color.White);
                Recursos.DibujarSpriteConAspecto(Recursos.NucleoMorado, P(4.5f, 11f), 116f * Escala, 0f, Color.White);

                foreach (var gema in Gemas)
                {
                    Vector2 posG = P(gema.OffsetLocal.X, gema.OffsetLocal.Y);
                    Texture2D texG = gema.Destruido ? Recursos.GemaRotaMorada : Recursos.GemaMorada;

                    Recursos.DibujarSpriteConAspecto(texG, posG, gema.TamanioSprite * Escala, gema.RotacionGrados, Color.White);

                    if (gema.FueImpactado)
                        DibujarBarraVidaElemento(gema.OffsetLocal, -24f, 44f, 5f, gema.Vida, gema.VidaMaxima, new Color(242, 24, 148, 255), new Color(55, 18, 65, 255));
                }

                DibujarBarraNucleo(new Color(242, 24, 148, 255), new Color(55, 18, 65, 255), -115f);
            }
            else if (Nivel == 2)
            {
                Recursos.DibujarSpriteConAspecto(Recursos.NodrizaAzul, Posicion, 1056f * Escala, 0f, Color.White);
                Recursos.DibujarSpriteConAspecto(Recursos.NucleoAzul, P(-5f, -3f), 80f * Escala, 0f, Color.White);

                foreach (var gema in Gemas)
                {
                    Vector2 posG = P(gema.OffsetLocal.X, gema.OffsetLocal.Y);
                    Texture2D texG = gema.Destruido ? Recursos.GemaAzulRota : Recursos.GemaAzul;
                    Recursos.DibujarSpriteConAspecto(texG, posG, gema.TamanioSprite * Escala, gema.RotacionGrados, Color.White);

                    if (gema.FueImpactado)
                        DibujarBarraVidaElemento(gema.OffsetLocal, -26f, 48f, 5f, gema.Vida, gema.VidaMaxima, new Color(96, 216, 255, 255), new Color(18, 38, 68, 255));
                }

                foreach (var t in torretas)
                    t.Dibujar(Posicion, Escala);

                DibujarBarraNucleo(new Color(96, 216, 255, 255), new Color(18, 38, 68, 255), -155f);
            }
            else
            {
                foreach (var t in torretas)
                    t.Dibujar(Posicion, Escala);

                Recursos.DibujarSpriteConAspecto(Recursos.NodrizaVerde, Posicion, 640f * Escala, 0f, Color.White);
                Recursos.DibujarSpriteConAspecto(Recursos.NucleoVerde, P(0f, -6f), 102f * Escala, 0f, Color.White);

                foreach (var ojo in Gemas)
                {
                    Vector2 posO = P(ojo.OffsetLocal.X, ojo.OffsetLocal.Y);
                    Texture2D texO = ojo.Destruido ? Recursos.OjoVerdeRoto : Recursos.OjoVerde;
                    Recursos.DibujarSpriteConAspecto(texO, posO, ojo.TamanioSprite * Escala, ojo.RotacionGrados, Color.White);

                    if (ojo.FueImpactado)
                        DibujarBarraVidaElemento(ojo.OffsetLocal, -28f, 56f, 5f, ojo.Vida, ojo.VidaMaxima, new Color(152, 214, 68, 255), new Color(24, 52, 28, 255));
                }

                bool laseresEncendidos = LaseresNivel3Activos;
                foreach (var lr in laseresRiel)
                {
                    lr.Dibujar(Posicion, Escala, tiempoTotal, laseresEncendidos);
                }

                DibujarBarraNucleo(new Color(152, 214, 68, 255), new Color(24, 52, 28, 255), -172f);
            }
        }

        private void DibujarBarraNucleo(Color colorBarra, Color colorFondo, float offsetY)
        {
            if (!NucleoActivo) return;

            float anchoBarra = 220f;
            float altoBarra = 10f;
            Vector2 posBarra = P(0f, offsetY);
            int bx = (int)(posBarra.X - anchoBarra / 2f);
            int by = (int)posBarra.Y;

            float pct = Math.Clamp((float)VidaNucleo / VidaNucleoMaxima, 0f, 1f);
            Raylib.DrawRectangle(bx - 1, by - 1, (int)anchoBarra + 2, (int)altoBarra + 2, Raylib.Fade(Color.Black, 0.8f));
            Raylib.DrawRectangle(bx, by, (int)anchoBarra, (int)altoBarra, colorFondo);
            Raylib.DrawRectangle(bx, by, (int)(anchoBarra * pct), (int)altoBarra, colorBarra);
            Raylib.DrawRectangleLines(bx - 1, by - 1, (int)anchoBarra + 2, (int)altoBarra + 2, Color.White);
        }
    }
}