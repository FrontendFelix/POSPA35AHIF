using System.ComponentModel.DataAnnotations;

namespace PA3N_Client.Data
{
    public class SavedGame
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public int GameNumber { get; set; }

        public int Size { get; set; }

        public int Mines { get; set; }

        /// <summary>
        /// Spielfeld als kommaseparierter String gespeichert (z.B. "-1,0,3,-1,2,...")
        /// </summary>
        public string FieldData { get; set; } = string.Empty;
    }
}
