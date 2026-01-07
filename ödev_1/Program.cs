namespace MetotluDiziodevi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int alt, ust;

            while (true)
            {
                Console.Write("Alt sınırı giriniz: ");
                if (int.TryParse(Console.ReadLine(), out alt))
                    break;
                Console.WriteLine("Hatalı giriş! Lütfen sayısal değer giriniz.");
            }

            while (true)
            {
                Console.Write("Üst sınırı giriniz: ");
                if (int.TryParse(Console.ReadLine(), out ust) && ust > alt)
                    break;
                Console.WriteLine("Hatalı giriş! Üst sınır alt sınırdan büyük olmalıdır.");
            }

            int[] dizi = SayiUret(alt, ust);

            Console.WriteLine("\n Dizi Elemanları ");
            DiziYazdir(dizi);

            int enBuyuk = EnBuyukDeger(dizi);
            int enKucuk = EnKucukDeger(dizi);

            Console.WriteLine("\nEn Büyük Değer : " + enBuyuk);
            Console.WriteLine("En Küçük Değer : " + enKucuk);

            Console.ReadLine();
        }

        static int[] SayiUret(int alt, int ust)
        {
            int[] dizi = new int[10];
            Random rnd = new Random();

            for (int i = 0; i < dizi.Length; i++)
            {
                dizi[i] = rnd.Next(alt, ust + 1);
            }

            return dizi;
        }

        static void DiziYazdir(int[] dizi)
        {
            foreach (int sayi in dizi)
            {
                Console.Write(sayi + " ");
            }
            Console.WriteLine();
        }

        static int EnBuyukDeger(int[] dizi)
        {
            int max = dizi[0];

            for (int i = 1; i < dizi.Length; i++)
            {
                if (dizi[i] > max)
                    max = dizi[i];
            }

            return max;
        }

        static int EnKucukDeger(int[] dizi)
        {
            int min = dizi[0];

            for (int i = 1; i < dizi.Length; i++)
            {
                if (dizi[i] < min)
                    min = dizi[i];
            }

            return min;
        }
    }
}
