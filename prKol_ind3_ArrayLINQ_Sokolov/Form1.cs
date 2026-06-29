using System;
using System.Collections;
using System.Linq;
using System.Windows.Forms;

namespace prKol_ind3_ArrayLINQ_Sokolov
{
    public partial class Form1 : Form
    {
        private ArrayList catalog = new ArrayList();

        public Form1()
        {
            InitializeComponent();
            UpdateCDList();
        }

        private void UpdateCDList()
        {
            listBox_CD.Items.Clear();
            foreach (CD cd in catalog)
            {
                listBox_CD.Items.Add(cd);
            }
        }

        private void UpdateTracksList()
        {
            listBox_Track.Items.Clear();
            if (listBox_CD.SelectedItem != null)
            {
                CD selectedCD = (CD)listBox_CD.SelectedItem;
                foreach (Track track in selectedCD.Tracks)
                {
                    listBox_Track.Items.Add(track);
                }
            }
        }

        private void listBox_CD_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateTracksList();
        }

        private void button_AddCD_Click(object sender, EventArgs e)
        {
            string cdName = textBox_CDname.Text.Trim();

            if (string.IsNullOrEmpty(cdName))
            {
                MessageBox.Show("Введите название диска!", "Ошибка",
                    MessageBoxButtons.OK);
                return;
            }

            bool exists = catalog.Cast<CD>().Any(cd => cd.Name == cdName);

            if (exists)
            {
                MessageBox.Show("Диск с таким названием уже существует!", "Ошибка",
                    MessageBoxButtons.OK);
                return;
            }

            catalog.Add(new CD(cdName));
            UpdateCDList();
            textBox_CDname.Clear();
        }

        private void button_DelCD_Click(object sender, EventArgs e)
        {
            if (listBox_CD.SelectedItem == null)
            {
                MessageBox.Show("Выберите диск для удаления!", "Ошибка",
                    MessageBoxButtons.OK);
                return;
            }

            catalog.Remove(listBox_CD.SelectedItem);
            UpdateCDList();
            listBox_Track.Items.Clear();
        }

        private void button_AddTrack_Click(object sender, EventArgs e)
        {
            if (listBox_CD.SelectedItem == null)
            {
                MessageBox.Show("Сначала выберите диск!", "Ошибка",
                    MessageBoxButtons.OK);
                return;
            }

            string trackName = textBox_NameTrack.Text.Trim();
            string artist = textBox_Artist.Text.Trim();

            if (string.IsNullOrEmpty(trackName) || string.IsNullOrEmpty(artist))
            {
                MessageBox.Show("Введите название песни и исполнителя!", "Ошибка",
                    MessageBoxButtons.OK);
                return;
            }

            CD selectedCD = (CD)listBox_CD.SelectedItem;
            selectedCD.Tracks.Add(new Track(trackName, artist));

            UpdateTracksList();
            textBox_NameTrack.Clear();
            textBox_Artist.Clear();
        }

        private void button_DelTrack_Click(object sender, EventArgs e)
        {
            if (listBox_CD.SelectedItem == null)
            {
                MessageBox.Show("Сначала выберите диск!", "Ошибка",
                    MessageBoxButtons.OK);
                return;
            }

            if (listBox_Track.SelectedItem == null)
            {
                MessageBox.Show("Выберите песню для удаления!", "Ошибка",
                    MessageBoxButtons.OK);
                return;
            }

            CD selectedCD = (CD)listBox_CD.SelectedItem;
            Track selectedTrack = (Track)listBox_Track.SelectedItem;
            selectedCD.Tracks.Remove(selectedTrack);
            UpdateTracksList();
        }

        private void button_Search_Click(object sender, EventArgs e)
        {
            string artist = textBox_SearchArtist.Text.Trim();

            if (string.IsNullOrEmpty(artist))
            {
                MessageBox.Show("Введите исполнителя для поиска!", "Ошибка",
                    MessageBoxButtons.OK);
                return;
            }

            listBox_SearchResult.Items.Clear();

            var results = catalog.Cast<CD>()
                .SelectMany(cd => cd.Tracks.Cast<Track>(), (cd, track) => new { cd, track })
                .Where(x => x.track.Artist.Equals(artist, StringComparison.OrdinalIgnoreCase))
                .Select(x => $"[{x.cd.Name}] {x.track.Title} - {x.track.Artist}")
                .ToList();

            if (results.Count == 0)
            {
                listBox_SearchResult.Items.Add($"Ничего не найдено для \"{artist}\"");
            }
            else
            {
                listBox_SearchResult.Items.Add($"Найдено {results.Count} записей:");
                listBox_SearchResult.Items.Add("");
                foreach (var result in results)
                {
                    listBox_SearchResult.Items.Add(result);
                }
            }
        }

        private void button_ViewAll_Click(object sender, EventArgs e)
        {
            listBox_SearchResult.Items.Clear();

            if (catalog.Count == 0)
            {
                listBox_SearchResult.Items.Add("Каталог пуст");
                return;
            }

            foreach (CD cd in catalog)
            {
                listBox_SearchResult.Items.Add($"{cd.Name}");

                if (cd.Tracks.Count == 0)
                {
                    listBox_SearchResult.Items.Add("  (нет песен)");
                }
                else
                {
                    foreach (Track track in cd.Tracks)
                    {
                        listBox_SearchResult.Items.Add($"  {track}");
                    }
                }
                listBox_SearchResult.Items.Add("");
            }
        }
    }
}