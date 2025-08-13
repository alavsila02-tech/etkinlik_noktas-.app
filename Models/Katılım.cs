using etkinlikuygulaması.Models;
using System.ComponentModel.DataAnnotations;



public class Katılım
{
    
        public int Id { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
           // Eksik alan
        public string TC { get; set; }
        public string EPosta { get; set; }    // Email yerine EPosta
        public int EtkinlikId { get; set; }
        public Etkinlik Etkinlik { get; set; }
}
