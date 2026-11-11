/*
 * U3-5. Matavimo prietaisai
Tekstiniame faile surašyta įvairių matavimo prietaisų informacija: pavadinimas, matavimo ribos [nuo,
iki], matavimo vienetai, skalės didžiųjų padalų skaičius, mažųjų padalų skaičius didžiojoje padaloje.
Parašykite programą, kuri spausdintų matavimo prietaisų informaciją lentele, surastų didžiausią
mažiausios padalos vertę turintį prietaisą (absoliutine reikšme, matavimo vienetai nesvarbūs),
suskaičiuotų vienos rūšies prietaisų kiekį (prietaisų rūšį nusako pavadinimas, ją reikia įvesti klaviatūra).
Papildykite programą veiksmais, kurie leistų atrinkti prietaisus, turinčius nurodytą mažiausios padalos
vertę (absoliutine reikšme) ir šį sąrašą surikiuoti pagal matavimo ribas didėjimo tvarka.
*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace U3_5
{
    /// <summary>
    /// Klasė, skirta vieno matavimo prietaiso duomenims ir operacijoms saugoti
    /// </summary>
    class Prietaisas
    {
        private string pav;    // Matavimo prietaiso pavadinimas
        private int aRiba;     // Apatinė matavimo riba
        private int vRiba;     // Viršutinė matavimo riba
        private string matVnt; // Matavimo vienetas
        private int didzPad;   // Didžiųjų padalų skaičius
        private int mazPad;    // Mažųjų padalų skaičius vienoje didžiojoje padaloje

        /// <summary>
        /// Konstruktorius be parametrų
        /// </summary>
        public Prietaisas()
        {
        }

        /// <summary>
        /// Konstruktorius su parametrais
        /// </summary>
        /// <param name="pav">Prietaiso pavadinimas</param>
        /// <param name="aRiba">Apatinė matavimo riba</param>
        /// <param name="vRiba">Viršutinė matavimo riba</param>
        /// <param name="matVnt">Matavimo vienetai</param>
        /// <param name="didzPad">Didžiųjų padalų skaičius</param>
        /// <param name="mazPad">Mažųjų padalų skaičius</param>
        public Prietaisas(string pav, int aRiba, int vRiba, string matVnt, int didzPad, int mazPad)
        {
            this.pav = pav;
            this.aRiba = aRiba;
            this.vRiba = vRiba;
            this.matVnt = matVnt;
            this.didzPad = didzPad;
            this.mazPad = mazPad;
        }

        /// <summary>
        /// Metodas skirtas grąžinti pavadinimui
        /// </summary>
        /// <returns>Prietaiso pavadinimas</returns>
        public string ImtiPav()
        {
            return pav;
        }

        /// <summary>
        /// Metodas skirtas grąžinti apatinei prietaiso ribai
        /// </summary>
        /// <returns>Apatinė matavimo riba</returns>
        public int ImtiRibaA()
        {
            return aRiba;
        }

        /// <summary>
        /// Metodas skirtas grąžinti viršutinei prietaiso ribai
        /// </summary>
        /// <returns>Viršutinė matavimo riba</returns>
        public int ImtiRibaV()
        {
            return vRiba;
        }

        /// <summary>
        /// Metodas skirtas grąžinti prietaiso matavimo vienetams
        /// </summary>
        /// <returns>Matavimo vienetai</returns>
        public string ImtiMatVnt()
        {
            return matVnt;
        }

        /// <summary>
        /// Metodas skirtas grąžinti prietaiso didžiųjų padalų skaičiui
        /// </summary>
        /// <returns>Didžiųjų padalų skaičius</returns>
        public int ImtiDidzPad()
        {
            return didzPad;
        }

        /// <summary>
        /// Metodas skirtas grąžinti prietaiso mažųjų padalų skaičiui vienoje didžiojoje padaloje
        /// </summary>
        /// <returns>Mažųjų padalų skaičius</returns>
        public int ImtiMazPad()
        {
            return mazPad;
        }

        /// <summary>
        /// Apskaičiuoja mažiausios padalos vertę (absoliutine reikšme)
        /// </summary>
        /// <returns>Mažiausios padalos vertė</returns>
        public double MaziausiaPadala()
        {
            return (double)Math.Abs(vRiba - aRiba) / (didzPad * mazPad);
        }

        /// <summary>
        /// Užklotas operatorius <=, palyginantis du prietaisus pagal jų matavimo diapazoną
        /// </summary>
        /// <param name="p1">Pirmasis prietaisas</param>
        /// <param name="p2">Antrasis prietaisas</param>
        /// <returns>True, jei pirmojo prietaiso diapazonas mažesnis arba lygus antrojo</returns>
        public static bool operator <=(Prietaisas p1, Prietaisas p2)
        {
            int r1 = Math.Abs(p1.vRiba - p1.aRiba);
            int r2 = Math.Abs(p2.vRiba - p2.aRiba);
            return r1 <= r2;
        }

        /// <summary>
        /// Užklotas operatorius >=, palyginantis du prietaisus pagal jų matavimo diapazoną
        /// </summary>
        /// <param name="p1">Pirmasis prietaisas</param>
        /// <param name="p2">Antrasis prietaisas</param>
        /// <returns>True, jei pirmojo prietaiso diapazonas didesnis arba lygus antrojo</returns>
        public static bool operator >=(Prietaisas p1, Prietaisas p2)
        {
            int r1 = Math.Abs(p1.vRiba - p1.aRiba);
            int r2 = Math.Abs(p2.vRiba - p2.aRiba);
            return r1 >= r2;
        }

        /// <summary>
        /// Užklotas Equals metodas, tikrinantis ar du prietaisų objektai yra lygūs
        /// </summary>
        /// <param name="obj">Lyginamas objektas</param>
        /// <returns>True, jei visi objekto laukai sutampa</returns>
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

        /// <summary>
        /// Užklotas ToString metodas, suformuojantis prietaiso duomenų eilutę išvedimui
        /// </summary>
        /// <returns>Suformuota duomenų eilutė</returns>
        public override string ToString()
        {
            string eilute;
            eilute = string.Format("{0, -25} | {1, 7} | {2, 9} | {3, -8} | {4, 10} | {5, 8} |",
                                     pav, aRiba, vRiba, matVnt, didzPad, mazPad);

            return eilute;
        }

        /// <summary>
        /// Užklotas GetHashCode metodas, grąžinantis objekto maišos kodą
        /// </summary>
        /// <returns>Objekto maišos kodas</returns>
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

    /// <summary>
    /// Konteinerinė klasė prietaisų rinkiniui saugoti
    /// </summary>
    class Prietaisai
    {
        const int CMax = 50; // Maksimalus prietaisų kiekis rinkinyje
        private Prietaisas[] Pr; // Prietaisų objektų masyvas
        private int kiek; // Esamas prietaisų skaičius

        /// <summary>
        /// Konstruktorius be parametrų, inicijuojantis prietaisų masyvą ir kiekį
        /// </summary>
        public Prietaisai()
        {
            kiek = 0;
            Pr = new Prietaisas[CMax];
        }

        /// <summary>
        /// Metodas, grąžinantis esamą prietaisų kiekį
        /// </summary>
        /// <returns>Prietaisų skaičius</returns>
        public int Imti()
        {
            return kiek;
        }

        /// <summary>
        /// Metodas, grąžinantis prietaisą pagal nurodytą indeksą
        /// </summary>
        /// <param name="i">Prietaiso indeksas masyve</param>
        /// <returns>Prietaisas nurodytu indeksu</returns>
        public Prietaisas Imti(int i)
        {
            return Pr[i];
        }

        /// <summary>
        /// Metodas, įtraukiantis naują prietaisą į rinkinį
        /// </summary>
        /// <param name="ob">Pridedamas prietaisas</param>
        public void Deti(Prietaisas ob)
        {
            Pr[kiek++] = ob;
        }

        /// <summary>
        /// Suranda didžiausią mažiausios padalos vertę turintį prietaisą
        /// </summary>
        /// <returns>Prietaisas su didžiausia mažiausios padalos verte</returns>
        public Prietaisas DidziausiaMaziausiaPadala()
        {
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

        /// <summary>
        /// Suskaičiuoja vienos rūšies (pavadinimo) prietaisų kiekį
        /// </summary>
        /// <param name="pavadinimas">Ieškomos rūšies pavadinimas</param>
        /// <returns>Rastų prietaisų skaičius</returns>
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

        /// <summary>
        /// Atrenka prietaisus, turinčius nurodytą mažiausios padalos vertę
        /// </summary>
        /// <param name="verte">Nurodyta mažiausios padalos vertė</param>
        /// <param name="atranka">Konteineris, į kurį įrašomi atrinkti prietaisai</param>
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

        /// <summary>
        /// Surikiuoja prietaisus didėjimo tvarka pagal jų matavimo ribas (naudojant išrinkimo algoritmą)
        /// </summary>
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
        const string CFd = "Duom.txt"; // Duomenų failo pavadinimas
        const string CFr = "Rez.txt";  // Rezultatų failo pavadinimas
        static void Main(string[] args)
        {
            Prietaisai prietaisai = new Prietaisai();
            if (File.Exists(CFr))
                File.Delete(CFr);

            Skaityti(ref prietaisai, CFd);

            // Spausdiname pradinius duomenis lentele
            Spausdinti(prietaisai, CFr, "Visi esantys prietaisai:");

            // Surandame didžiausią mažiausios padalos vertę turintį prietaisą
            Prietaisas maxPr = prietaisai.DidziausiaMaziausiaPadala();

            using (StreamWriter fr = File.AppendText(CFr))
            {
                fr.WriteLine("\nDidžiausią mažiausios padalos vertę turintis prietaisas:");
                fr.WriteLine("Pavadinimas: {0}, Vertė: {1:F4}", maxPr.ImtiPav(), maxPr.MaziausiaPadala());
            }

            // Įvedame prietaisų rūšį iš klaviatūros ir suskaičiuojame kiekį
            Console.Write("Įveskite prietaiso rūšį (pavadinimą): ");
            string rusis = Console.ReadLine();
            int kiekis = prietaisai.KiekPagalPavadinima(rusis);

            using (StreamWriter fr = File.AppendText(CFr))
            {
                fr.WriteLine("\nPrietaisų rūšies \"{0}\" kiekis: {1}", rusis, kiekis);
            }

            // Įvedame nurodytą mažiausios padalos vertę atrankai iš klaviatūros
            Console.Write("Įveskite nurodytą mažiausios padalos vertę atrankai: ");
            double verte = double.Parse(Console.ReadLine());

            //Konteinerio objektas skirtas saugoti atrinktiems įrankiams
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

        /// <summary>
        /// Nuskaito prietaisų duomenis iš tekstinio failo
        /// </summary>
        /// <param name="prs">Nuoroda į prietaisų konteinerį</param>
        /// <param name="fv">Duomenų failo pavadinimas</param>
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

        /// <summary>
        /// Išveda prietaisų sąrašą lentele į rezultatų failą
        /// </summary>
        /// <param name="prs">Prietaisų konteineris</param>
        /// <param name="fv">Rezultatų failo pavadinimas</param>
        /// <param name="antraste">Lentelės antraštė</param>
        static void Spausdinti(Prietaisai prs, string fv, string antraste)
        {
            using (StreamWriter fr = File.AppendText(fv))
            {
                fr.WriteLine(antraste);
                fr.WriteLine(new string('-', 84));
                fr.WriteLine("        Pavadinimas         | Apatinė | Viršutinė | Matavimo | Didžiosios | Mažosios |\n" +
                             "                            |  riba   |    riba   | vienetai |  padalos   |  padalos |");
                fr.WriteLine(new string('-', 84));

                for (int i = 0; i < prs.Imti(); i++)
                {
                    fr.WriteLine("{0}", prs.Imti(i).ToString());
                }
                fr.WriteLine(new string('-', 84));
            }
        }
    }
}