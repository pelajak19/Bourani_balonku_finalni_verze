using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BouraniZdi
{
    public partial class formHlavni : Form
    {
        //grafika pro kreslení
        Graphics mobjGrafika;

        //kulicka
        clsKulicka mobjKulicka;
        const int cnVelikostKulicky = 20;
        const int cnStartKulickaX = 100;
        const int cnStartKulickaY = 100;

        //plosina
        clsPlosina mobjPlosina;
        const int cnPosunPlosiny = 20;
        const int cnStartPlosinaX = 150;
        const int cnStartPlosinaY = 300;

        //balonky
        clsBalonek[] mobjBalonek;
        const int cnPocetBalonku = 12;
        const int cnDalsiBalonek = 60;
        



        //------------------------------------------
        // konstruktor
        //------------------------------------------
        public formHlavni()
        {
            InitializeComponent();
        }

        //------------------------------------------
        // nahrání formu do paměti
        //------------------------------------------
        private void formHlavni_Load(object sender, EventArgs e)
        {
            int lintX, lintY;

            //připojení objektu grafiky na picturebox
            mobjGrafika = pbPlatno.CreateGraphics();

            //vytvořit kuličku
            mobjKulicka = new clsKulicka(mobjGrafika, cnStartKulickaX, cnStartKulickaY);

            //vytvořit plošinu
            mobjPlosina = new clsPlosina(mobjGrafika, cnStartPlosinaX, cnStartPlosinaY);

            //vytvořit pole
            mobjBalonek = new clsBalonek[cnPocetBalonku];

            //vytvořit balonky
            lintX = lintY = 10;
            for (int i = 0; i < cnPocetBalonku; i++)
            {
                //vytvoření balonku
                mobjBalonek[i] = new clsBalonek(mobjGrafika, lintX, lintY);

                //posun X
                lintX = lintX + cnDalsiBalonek;
            }

            //nastavení timeru
            tmrVykresli.Interval = 10;
            tmrVykresli.Start();
        }
        //------------------------------------------
        // elapsed timer
        //------------------------------------------
        private void tmrVykresli_Tick(object sender, EventArgs e)
        {
            //vykreselní kuličky
            mobjKulicka.PosunAVykresli();

            // kolize s plošinou

            // výpočet kolize kuličky s plošinou
            int lintStredKulickyX = mobjKulicka.intX + cnVelikostKulicky / 2;
            int lintStredKulickyY = mobjKulicka.intY + cnVelikostKulicky / 2;

            // získání parametrů plošiny pro kolizi
            int lintPlosinaX = mobjPlosina.intX;
            int lintPlosinaY = mobjPlosina.intY;
            int lintPlosinaSirka = mobjPlosina.intSirka;

            // výpočet kolize kuličky s plošinou
            if (lintStredKulickyX >= lintPlosinaX &&
                lintStredKulickyX <= lintPlosinaX + lintPlosinaSirka &&
                lintStredKulickyY >= lintPlosinaY &&
                lintStredKulickyY <= lintPlosinaY + cnVelikostKulicky/2)
            {
                // změna směru pohybu kuličky po nárazu
                mobjKulicka.OdrazOdPlosiny();                
            }
        
            //vykreslení plosiny
            mobjPlosina.VykresliSe();

            //vykreslení balonků         
            foreach (clsBalonek objBalonek in mobjBalonek)
            {
                //vykresli balonek
                objBalonek.VykresliSe();

                //testuj kolizi
                objBalonek.KolizeKulicka(mobjKulicka.intX, mobjKulicka.intY, cnVelikostKulicky);

            }
        }

        //------------------------------------------
        // ovládání plošiny klávesami A a D
        //------------------------------------------
        private void formHlavni_KeyPress(object sender, KeyPressEventArgs e)
        {
            //pohyb doleva písmenem A
            if (e.KeyChar == 'a')
            {
                mobjPlosina.Pohyb(-cnPosunPlosiny);
            }

            //pohyb doprava písmenem D
            if (e.KeyChar == 'd')
            {
                mobjPlosina.Pohyb(cnPosunPlosiny);
            }
        }
    }
}

