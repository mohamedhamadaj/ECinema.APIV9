using System.ComponentModel.DataAnnotations;

namespace ECinema.APIV9.DTOs.Request
{
    public class ForgetPasswordRequest
    {
       
        [Required]
        public string UserNameOREmail { get; set; } = string.Empty;
    }
}
