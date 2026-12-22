using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography.X509Certificates;

namespace WebUygulamaProje1.Models
{
    public class KitapTuru
    {
        [Key] //primary key yapar
        public int Id { get; set; }

        [Required(ErrorMessage ="Kitap Tür Adı boş bırakılamaz!")] //not null yapar
        [MaxLength(25)]
        [DisplayName("Kitap Türü Adı")]
        public string Ad { get; set; }
    }  
}
