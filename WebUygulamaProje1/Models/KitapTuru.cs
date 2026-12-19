using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography.X509Certificates;

namespace WebUygulamaProje1.Models
{
    public class KitapTuru
    {
        [Key] //primary key yapar
        public int Id { get; set; }

        [Required] //not null yapar
        public string Ad { get; set; }
    }  
}
