using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace U3_5
{
    class Prietaisas
    {
        private string pav;    // Matavimo prietaiso pavadinimas
        private int aRiba;     // Apatinė matavimo riba
        private int vRiba;     // Viršutinė matavimo riba
        private string matVnt; // Matavimo vienetas
        private int didzPad;   // Didžiųjų padalų skaičius
        private int mazPad;    // Mažųjų padalų skaičius vienoje didžiojoje padaloje


        public Prietaisas()
        {
        }

        public Prietaisas(string pav, int aRiba, int vRiba, string matVnt, int didzPad, int mazPad)
        {
            this.pav = pav;
            this.aRiba = aRiba;
            this.vRiba = vRiba;
            this.matVnt = matVnt;
            this.didzPad = didzPad;
            this.mazPad = mazPad;
        }

        public string ImtiPav()
        {
            return pav;
        }

        public int ImtiRibaA()
        {
            return aRiba;
        }

        public int ImtiRibaV()
        {
            return vRiba;
        }

        public string ImtiMatVnt()
        {
            return matVnt;
        }

        public int ImtiDidzPad()
        {
            return didzPad;
        }

        public int ImtiMazPad()
        {
            return mazPad;
        }

        // Apskaičiuoja mažiausios padalos vertę (absoliutine reikšme)
        public double MaziausiaPadala()
        {
            return (double)Math.Abs(vRiba - aRiba) / (didzPad * mazPad);
        }


        public static bool operator <=(Prietaisas p1, Prietaisas p2)
        {
            int r1 = Math.Abs(p1.vRiba - p1.aRiba);
            int r2 = Math.Abs(p2.vRiba - p2.aRiba);
            return r1 <= r2;
        }

        public static bool operator >=(Prietaisas p1, Prietaisas p2)
        {
            int r1 = Math.Abs(p1.vRiba - p1.aRiba);
            int r2 = Math.Abs(p2.vRiba - p2.aRiba);
            return r1 >= r2;
        }


        public override bool Equals(object obj)
        {
            if (obj is Prietaisas pr)
            {
                return this.pav == pr.pav &&
                       this.aRiba == pr.aRiba &&
                       this.vRiba == pr.vRiba &&
                       this.matVnt == pr.matVnt &&
                       this.didzPad == pr.didzPad &&
                       this.mazPad == pr.mazPad;
            }
            return false;
        }




        public override string ToString()
        {
            string eilute;
            eilute = string.Format("{0, -22} | {1, 12} | {2, 14} | {3, -17} | {4, 18} | {5, 16} |",
                                     pav, aRiba, vRiba, matVnt, didzPad, mazPad);

            return eilute;
        }

        public override int GetHashCode()
        {
            int hashCode = 921908737;
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(pav);
            hashCode = hashCode * -1521134295 + aRiba.GetHashCode();
            hashCode = hashCode * -1521134295 + vRiba.GetHashCode();
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(matVnt);
            hashCode = hashCode * -1521134295 + didzPad.GetHashCode();
            hashCode = hashCode * -1521134295 + mazPad.GetHashCode();
            return hashCode;
        }
    }

    class Prietaisai
    {
        const int CMax = 50;
        private Prietaisas[] Pr;
        private int kiek;

        public Prietaisai()
        {
            kiek = 0;
            Pr = new Prietaisas[CMax];
        }

        public int Imti()
        {
            return kiek;
        }

        public Prietaisas Imti(int i)
        {
            return Pr[i];
        }

        public void Deti(Prietaisas ob)
        {
            Pr[kiek++] = ob;
        }

        // Suranda didžiausią mažiausios padalos vertę turintį prietaisą
        public Prietaisas DidziausiaMaziausiaPadala()
        {
            if (kiek == 0)
            {
                return null;
            }

            Prietaisas maxPr = Pr[0];
            for (int i = 1; i < kiek; i++)
            {
                if (Pr[i].MaziausiaPadala() > maxPr.MaziausiaPadala())
                {
                    maxPr = Pr[i];
                }
            }
            return maxPr;
        }

        // Suskaičiuoja vienos rūšies (pavadinimo) prietaisų kiekį
        public int KiekPagalPavadinima(string pavadinimas)
        {
            int sk = 0;
            for (int i = 0; i < kiek; i++)
            {
                if (Pr[i].ImtiPav().Equals(pavadinimas))
                {
                    sk++;
                }
            }
            return sk;
        }

        // Atrenka prietaisus, turinčius nurodytą mažiausios padalos vertę
        public void Atrinkti(double verte, Prietaisai atranka)
        {
            for (int i = 0; i < kiek; i++)
            {
                if (Math.Abs(Pr[i].MaziausiaPadala() - verte) < 0.0001)
                {
                    atranka.Deti(Pr[i]);
                }
            }
        }

        // Surikiuoja prietaisus naudodamas užklotą <= operatorių
        public void Rikiuoti()
        {
            for (int i = 0; i < kiek - 1; i++)
            {
                int min = i;
                for (int j = i + 1; j < kiek; j++)
                {
                    if (Pr[j] <= Pr[min])
                    {
                        min = j;
                    }
                }
                Prietaisas temp = Pr[i];
                Pr[i] = Pr[min];
                Pr[min] = temp;
            }
        }
    }

    internal class Program
    {
        const string CFd = "Duom.txt";
        const string CFr = "Rez.txt";

        static void Main(string[] args)
        {
            Prietaisai prietaisai = new Prietaisai();
            if (File.Exists(CFr))
                File.Delete(CFr);

            Skaityti(ref prietaisai, CFd);

            // 1. Spausdiname pradinius duomenis lentele
            Spausdinti(prietaisai, CFr, "Pradiniai duomenys:");

            // 2. Surandame didžiausią mažiausios padalos vertę turintį prietaisą
            Prietaisas maxPr = prietaisai.DidziausiaMaziausiaPadala();


            using (StreamWriter fr = File.AppendText(CFr))
            {
                fr.WriteLine("\nDidžiausią mažiausios padalos vertę turintis prietaisas:");
                fr.WriteLine("Pavadinimas: {0}, Vertė: {1:F4}", maxPr.ImtiPav(), maxPr.MaziausiaPadala());
            }


            // 3. Įvedame prietaisų rūšį iš klaviatūros ir suskaičiuojame kiekį
            Console.Write("Įveskite prietaiso rūšį (pavadinimą): ");
            string rusis = Console.ReadLine();
            int kiekis = prietaisai.KiekPagalPavadinima(rusis);

            using (StreamWriter fr = File.AppendText(CFr))
            {
                fr.WriteLine("\nPrietaisų rūšies \"{0}\" kiekis: {1}", rusis, kiekis);
            }

            // 4. Įvedame nurodytą mažiausios padalos vertę atrankai iš klaviatūros
            Console.Write("Įveskite nurodytą mažiausios padalos vertę atrankai: ");

            double verte = double.Parse(Console.ReadLine());


            Prietaisai atrinkti = new Prietaisai();
            prietaisai.Atrinkti(verte, atrinkti);

            // Atrinktų prietaisų rikiavimas pagal matavimo ribas didėjimo tvarka
            atrinkti.Rikiuoti();

            if (atrinkti.Imti() > 0)
            {
                Spausdinti(atrinkti, CFr, "\nAtrinkti ir surikiuoti prietaisai:");
            }
            else
            {
                using (StreamWriter fr = File.AppendText(CFr))
                {
                    fr.WriteLine("\nPrietaisų su nurodyta ({0}) mažiausios padalos verte nerasta.", verte);
                }
            }

        }

        static void Skaityti(ref Prietaisai prs, string fv)
        {
            string pav,
                matVnt;

            int aRiba,
                vRiba,
                didzPad,
                mazPad;

            string[] lines = File.ReadAllLines(fv);
            foreach (string line in lines)
            {
                string[] parts = line.Split(';');
                pav = parts[0].Trim();
                aRiba = int.Parse(parts[1].Trim());
                vRiba = int.Parse(parts[2].Trim());
                matVnt = parts[3].Trim();
                didzPad = int.Parse(parts[4].Trim());
                mazPad = int.Parse(parts[5].Trim());

                Prietaisas Pr = new Prietaisas(pav, aRiba, vRiba, matVnt, didzPad, mazPad);
                prs.Deti(Pr);
            }

        }

        static void Spausdinti(Prietaisai prs, string fv, string antraste)
        {

            using (StreamWriter fr = File.AppendText(fv))
            {
                fr.WriteLine(antraste);
                fr.WriteLine(new string('-', 116));
                fr.WriteLine("{0, -22} | {1, 9} | {2, 9} | {3, -9} | {4, 9} | {5, 9} |",
                "Pavadinimas", "Apatinė riba", "Viršutinė riba", "Matavimo vienetai", "Didžiosios padalos", "Mažosios padalos");
                fr.WriteLine(new string('-', 116));

                for (int i = 0; i < prs.Imti(); i++)
                {
                    fr.WriteLine("{0}", prs.Imti(i).ToString());
                }
                fr.WriteLine(new string('-', 116));
            }
        }


    }
}