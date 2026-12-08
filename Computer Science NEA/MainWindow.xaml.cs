using NAudio.Wave;
using NAudio.Wave.SampleProviders;
using System.IO;
using System.Net.Security;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Computer_Science_NEA
{
    
    public partial class MainWindow : Window
    {
        //initialise variables and create instances of classes
        
        DatabaseManager DB = new DatabaseManager();
        Playback Main_Playback = new Playback();
        List<Song> Song_List = new List<Song>();
        Song Selected_Song = new Song();
        
        public MainWindow()
        {
            InitializeComponent();
            Song_List = DB.LoadSongs(); //load songs from database
            Song_Combo_Box.ItemsSource = Song_List; //add songs into combobox
        }

        private void Pause_Button_Click(object sender, RoutedEventArgs e)//Pauses a potential Output_Device
        {
            Main_Playback.Pause_Playback();
        }

       

        

        private async void Play_Button_Click(object sender, RoutedEventArgs e)//Manages playback within the program async to prevent freezing the rest of the application
        {
            List<string> DetailList = Main_Playback.Get_Playback_Details(Selected_Song);//gets details of selected song
            Main_Playback.Play_Song(Selected_Song); //plays song
            Name_Box.Text = DetailList[0]; //asigns details to the info boxes.
            Artist_Box.Text = DetailList[1];
            
            
        }



        

        private void Stop_Button_Click(object sender, RoutedEventArgs e)//Calls Stop_Playback
        {
            Main_Playback.Stop_Playback();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e) //prevents closing while audio is playing thus preventing audio being held in the buffer incorrectly
        {
            if (Main_Playback.Output_Device != null)
            {
                Main_Playback.Stop_Playback();
            }
        }

        private void Add_Song_Button_Click(object sender, RoutedEventArgs e)//opens the dialog to create new songs
        {
            Add_Song New_Song_Window = new Add_Song();
            New_Song_Window.Owner = this;//ensures you cannot interact with the main window while adding songs
            
            New_Song_Window.ShowDialog();
            Song_List = DB.LoadSongs();//reloads songs after potentially adding a new one
            Song_Combo_Box.ItemsSource = Song_List;
        }

        private void Song_Combo_Box_SelectionChanged(object sender, SelectionChangedEventArgs e)//manages logic for combo box
        {
            if (Song_Combo_Box.SelectedItem is Song song)//enables the player buttons when a song is selected in a combo box 
            {
                Selected_Song = song;//asigns the selected song as Selected_Song
                Play_Button.IsEnabled = true;
                Pause_Button.IsEnabled = true;
                Stop_Button.IsEnabled = true;
                
            }
            else//disables buttons if combo box selects invalid data
            {
                Play_Button.IsEnabled = false;
                Pause_Button.IsEnabled = false;
                Stop_Button.IsEnabled = false;
            }


        }

        
    }
}