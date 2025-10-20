namespace Matrice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ManipolaArray matrice = new ManipolaArray();
            matrice.CaricaArray();
            matrice.StampaArray();
            matrice.ContaPari();
        }
    }
}