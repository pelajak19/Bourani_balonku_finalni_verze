using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BouraniZdi
{
    internal class clsPlosina
    {
        //grafika pro kreslení
        Graphics mobjGrafika;

        // proměnné pro plošinu
        int mintSouradniceX, mintSouradniceY;
        const int cnSirka = 100;
        const int cnVyska = 5;

        //------------------------------------------
        // načtení souřadnice X plošiny
        //------------------------------------------
        public int intX
        {
            get { return mintSouradniceX; }
        }

        //------------------------------------------
        // načtení souřadnice Y plošiny
        //------------------------------------------
        public int intY
        {
            get { return mintSouradniceY; }
        }

        //------------------------------------------
        // načtení šířky plošiny
        //------------------------------------------
        public int intSirka
        {
            get { return cnSirka; }
        }

        //------------------------------------------
        // konstruktor
        //------------------------------------------
        public clsPlosina(Graphics objGrafika, int intX, int intY)
        {
            //ini¨cializace Plosiny
            mobjGrafika = objGrafika;
            mintSouradniceX = intX;
            mintSouradniceY = intY;
        }

        //------------------------------------------
        // vykreslit plošinu
        //------------------------------------------
        public void VykresliSe()
        {
            mobjGrafika.FillRectangle(Brushes.Red, mintSouradniceX, mintSouradniceY, cnSirka, cnVyska);
        }

        //------------------------------------------
        // posunutí plošiny
        //------------------------------------------
        public void Pohyb(int intKolik)
        {
            // smazání staré plošiny
            mobjGrafika.FillRectangle(Brushes.White,mintSouradniceX,mintSouradniceY, cnSirka, cnVyska);

            // posun plošiny
            mintSouradniceX = mintSouradniceX + intKolik;

            // levý okraj
            if (mintSouradniceX < 0)
            {
                mintSouradniceX = 0;
            }

            // pravý okraj
            if (mintSouradniceX + cnSirka >
                mobjGrafika.VisibleClipBounds.Width)
            {
                mintSouradniceX =
                    (int)mobjGrafika.VisibleClipBounds.Width - cnSirka;
            }

            // vykreslení na nové pozici
            VykresliSe();
        }
    }
}

