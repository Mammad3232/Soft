using System.ComponentModel.DataAnnotations;

namespace Bilet17.Areas.AdminPanel.ViewModel
{
    public class UpdateVM
    {

        public int ID { get; set; } 
        [Required]
        public string ImageURL { get; set; }
        [Required]
        [MaxLength(30)]
        public string Name { get; set; }
        [Required]
        [MaxLength(30)]
        public string Title { get; set; }
        [Required]
        [MaxLength(30)]
        public string Description { get; set; }
    
}
}
