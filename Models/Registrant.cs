using System.ComponentModel.DataAnnotations;

namespace Competition.Models
{
    public class Registrant
    {
        public int Id { get; set; }


        [Required]
        [Display(Name = "نام")]
        public string FirstName { get; set; }


        [Required]
        [Display(Name = "نام خانوادگی")]
        public string LastName { get; set; }


        [Required]
        [Display(Name = "کد ملی")]
        public string NationalCode { get; set; }


        [Required]
        [Display(Name = "شماره موبایل")]
        public string Phone { get; set; }
    }
}
