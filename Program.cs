using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace ConsoleSkorOyunu
{
    class Program
    {
        // Oyun Ayarları
        static int genislik = 40;
        static int yukseklik = 20;
        static int oyuncuX = 20;
        static int skor = 0;
        static bool oyunDevamEdiyor = true;
        static List<int[]> objeler = new List<int[]>();
        static string logDosyasi = "game_log.txt";

        static void Main(string[] args)
        {
            Console.CursorVisible = false;
            File.WriteAllText(logDosyasi, "--- OYUN BASLADI ---\n");

            while (oyunDevamEdiyor)
            {
                if (Console.KeyAvailable)
                {
                    var tus = Console.ReadKey(true).Key;
                    GirdiIsle(tus);
                }

                Guncelle();
                Ciz();

                if (skor >= 10) // Örnek bitiş koşulu
                {
                    LogYaz("FINISH", $"score={skor} status=Victory");
                    oyunDevamEdiyor = false;
                }

                Thread.Sleep(100); // Oyun hızı
            }

            Console.Clear();
            Console.WriteLine($"Oyun Bitti! Toplam Skor: {skor}");
            Console.WriteLine("Loglar game_log.txt dosyasına kaydedildi.");
            System.Diagnostics.Process.Start("notepad.exe", logDosyasi);
        }

        static void GirdiIsle(ConsoleKey tus)
        {
            int eskiX = oyuncuX;
            if (tus == ConsoleKey.LeftArrow && oyuncuX > 0) oyuncuX--;
            if (tus == ConsoleKey.RightArrow && oyuncuX < genislik - 1) oyuncuX++;

            LogYaz("INPUT", $"key={tus} playerX={oyuncuX} playerY={yukseklik - 1}");
            if (eskiX != oyuncuX)
                LogYaz("UPDATE", $"playerPositionChanged x={oyuncuX}");
        }

        static void Guncelle()
        {
            Random rnd = new Random();
            // Yeni obje oluştur (%10 ihtimal)
            if (rnd.Next(0, 100) < 10)
            {
                int x = rnd.Next(0, genislik);
                objeler.Add(new int[] { x, 0 });
                LogYaz("UPDATE", $"itemSpawned x={x} y=0");
            }

            // Objeleri hareket ettir
            for (int i = 0; i < objeler.Count; i++)
            {
                objeler[i][1]++; // Y koordinatını artır (aşağı düşür)
                LogYaz("UPDATE", $"objectMove x={objeler[i][0]} y={objeler[i][1]}");

                // Çarpışma Kontrolü
                if (objeler[i][1] == yukseklik - 1 && objeler[i][0] == oyuncuX)
                {
                    skor++;
                    LogYaz("COLLISION", $"score={skor}");
                    objeler.RemoveAt(i);
                    i--;
                }
                // Ekrandan çıkanları sil
                else if (objeler[i][1] >= yukseklik)
                {
                    objeler.RemoveAt(i);
                    i--;
                }
            }
        }

        static void Ciz()
        {
            Console.SetCursorPosition(0, 0);
            for (int y = 0; y < yukseklik; y++)
            {
                for (int x = 0; x < genislik; x++)
                {
                    if (y == yukseklik - 1 && x == oyuncuX) Console.Write("@");
                    else
                    {
                        bool objeVar = false;
                        foreach (var obj in objeler)
                        {
                            if (obj[0] == x && obj[1] == y)
                            {
                                Console.Write("*");
                                objeVar = true;
                                break;
                            }
                        }
                        if (!objeVar) Console.Write(" ");
                    }
                }
                Console.WriteLine();
            }
            Console.WriteLine($"Skor: {skor} / 10 Hedefine Ulaş!");
        }

        static void LogYaz(string islem, string detaylar)
        {
            string logSatiri = $"{islem} → {detaylar}";
            File.AppendAllText(logDosyasi, logSatiri + Environment.NewLine);
        }
    }
}
