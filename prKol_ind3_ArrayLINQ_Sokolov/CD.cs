using System.Collections;

namespace prKol_ind3_ArrayLINQ_Sokolov
{
    internal class CD
    {
        public string Name { get; set; }
        public ArrayList Tracks { get; set; }  // ArrayList для треков

        public CD(string name)
        {
            Name = name;
            Tracks = new ArrayList();
        }
    }
}