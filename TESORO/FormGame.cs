using NAudio.Wave;
using System.Media;


namespace TESORO
{
    public partial class FormGame : Form
    {
        
        //crear array
        private Cell[] cells = new Cell[36];

        //genero nro nrando para el tesoro y la bomba 
        private Random rnd = new Random();
        public FormGame()
        {
            //Llamada de funciones
            InitializeComponent();
            this.Load += (s, e) => { 
                var player = new WaveOutEvent();
                var audio = new AudioFileReader("Resources/intro.mp3");
                player.Init(audio); 
                player.Play(); 
            };

            BombToArray();
            TreasureToArray();
            EmptyToArray();



        }

        private void TreasureToArray()
        {
            bool exit = true; //salida del bucle

            do
            {
                int treasureindex = rnd.Next(0, 36); //variable para guardar los 36 numeros random
                if (cells[treasureindex] == null)//
                {
                    cells[treasureindex] = new Cell(CellType.Treasure);


                }
                else //si no ha metido el tesoro q haga
                {
                    exit = false;
                }
            } while (!exit);



        } //TreasureToArray
        private void BombToArray()
        {

            for (int i = 0; i < 3; i++)
            {
                bool exit = true;

                do
                {
                    int bombindex = rnd.Next(0, 36); //36 numeros 
                    if (cells[bombindex] == null)//
                    {
                        cells[bombindex] = new Cell(CellType.Bomb);
                    }
                    else //si no ha metido el tesoro q haga
                    {
                        exit = false;
                    }
                } while (!exit);


            }
        }

        private void EmptyToArray()
        {

            for (int i = 0; i < 36; i++)
            {
                if (cells[i] == null)
                {
                    
                    cells[i] = new Cell(CellType.Empty);
                }

            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Button button = ((Button)sender);
            int buttonNumber = int.Parse(button.Name.Replace("button", ""));

            if (cells[buttonNumber].Type == CellType.Bomb)
            {

                SoundPlayer loseSound = new SoundPlayer(@"C:\Windows\Media\Windows Error.wav");
                loseSound.Play();
                MessageBox.Show("BOMBA!!!!");

            }
            else if (cells[buttonNumber].Type == CellType.Treasure)
            {
                SoundPlayer simpleSound = new SoundPlayer(@"C:\Windows\Media\tada.wav");
                simpleSound.Play();
                MessageBox.Show("Lo lograste!!");
            }
            button.Text = "";

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
    