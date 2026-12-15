namespace first_project_g
{
    public partial class Form1_Intro : Form
    {
        public Form1_Intro()
        {
            InitializeComponent();
        }


        private void Form1_Intro_Load(object sender, EventArgs e)
        {

            string videoPath = Path.Combine(Application.StartupPath, "Images", "lost intro.mp4");

            if (File.Exists(videoPath))
            {
          
                axWindowsMediaPlayer1.uiMode = "none";
                axWindowsMediaPlayer1.stretchToFit = true;
                axWindowsMediaPlayer1.settings.autoStart = true;

                axWindowsMediaPlayer1.settings.setMode("loop", true);

         
                axWindowsMediaPlayer1.URL = videoPath;
            }
            
        }

        private void btnEnter_Click(object sender, EventArgs e)
        {
         
            axWindowsMediaPlayer1.Ctlcontrols.stop();

           
            Form_MainShop mainShop = new Form_MainShop();
            mainShop.Show();

            this.Hide();
        }
    }
}

