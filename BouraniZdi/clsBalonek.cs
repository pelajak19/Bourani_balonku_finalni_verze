using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BouraniZdi
{

    internal class clsBalonek
    {
        //grafika pro kreslení
        Graphics mobjGrafika;

        // proměnné pro balonky
        int mintSouradniceX, mintSouradniceY;
        const int cnVelikost = 50;
        bool mblJsemVidet;


        //------------------------------------------
        // konstruktor
        //------------------------------------------
        public clsBalonek(Graphics objGrafika, int intX, int intY)
        {
            //init balonku
            mobjGrafika = objGrafika;
            mintSouradniceX = intX;
            mintSouradniceY = intY;
            mblJsemVidet = true;
        }

        //------------------------------------------
        // vykreslení balonku
        //------------------------------------------
        public void VykresliSe()
        {
            if (mblJsemVidet == true)
                mobjGrafika.DrawEllipse(Pens.Green, mintSouradniceX, mintSouradniceY, cnVelikost, cnVelikost);
            else
                mobjGrafika.DrawEllipse(Pens.White, mintSouradniceX, mintSouradniceY, cnVelikost, cnVelikost);
        }

        //------------------------------------------
        // kolize s kuličkou
        //------------------------------------------
        public void KolizeKulicka(int intXKulicky, int intYKulicky, int intVelikost)
        {
            // proměnné pro výpočet kolize
            int lintStredKulickyX, litnStredKulickyY;
            int lintStredBalonkuX, litnStredBalonkuY;
            double ldblVzdalenost, ldblSoucetPolomeru;
            ldblSoucetPolomeru = intVelikost / 2 + cnVelikost / 2;

            // stred kulicky
            lintStredKulickyX = intXKulicky + intVelikost / 2;
            litnStredKulickyY = intYKulicky + intVelikost / 2;

            // střed balonku
            lintStredBalonkuX = mintSouradniceX + cnVelikost / 2;
            litnStredBalonkuY = mintSouradniceY + cnVelikost / 2;

            // vzdálenost středů
            ldblVzdalenost = Math.Sqrt
                (Math.Pow(lintStredBalonkuX - lintStredKulickyX, 2) + Math.Pow(litnStredBalonkuY - litnStredKulickyY, 2));

            // test kolize
            if (ldblSoucetPolomeru > ldblVzdalenost) mblJsemVidet = false;




        }
    }
}
