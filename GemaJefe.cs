using System.Numerics;

namespace Uchuujin
{
    class GemaJefe
    {
        public Vector2 OffsetLocal;
        public int Vida;
        public int VidaMaxima;
        public float TamanioSprite;
        public float RadioHitbox;
        public float RotacionGrados;
        public bool Destruido => Vida <= 0;
        public bool FueImpactado => Vida < VidaMaxima && Vida > 0;

        public GemaJefe(Vector2 offsetLocal, int vidaMaxima, float tamanioSprite, float rotacionGrados = 0f)
        {
            OffsetLocal = offsetLocal;
            Vida = vidaMaxima;
            VidaMaxima = vidaMaxima;
            TamanioSprite = tamanioSprite;
            RadioHitbox = tamanioSprite * 0.44f;
            RotacionGrados = rotacionGrados;
        }
    }
}