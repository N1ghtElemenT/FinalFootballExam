using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballShared
{
    [Serializable]
    public class FootballTeam
    {
        public string Name { get; set; }       // Назва команди
        public string Country { get; set; }    // Країна
        public byte[] Logo { get; set; }       // Логотип у вигляді масиву байтів
        public string[] Players { get; set; }  // Перелік гравців
    }
}
