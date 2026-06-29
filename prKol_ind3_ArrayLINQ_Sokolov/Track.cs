using System.Collections;

namespace prKol_ind3_ArrayLINQ_Sokolov
{
    internal class Track
    {
        public string Title { get; set; }
        public string Artist { get; set; }

        public Track(string title, string artist)
        {
            Title = title;
            Artist = artist;
        }
    }
}
