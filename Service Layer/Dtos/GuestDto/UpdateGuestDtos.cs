using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Application.DTOs.GuestDto
{
    public class UpdateGuestDtos
    {
      public string Name { get; set; } = string.Empty;
      public string Email { get; set; } = string.Empty;
      public string PhoneNumber { get; set; } = string.Empty;
      public string Address { get; set; } = string.Empty;
      public bool Gendar {  get; set; }=true;
      public int CountPersons {  get; set; }

      public int IdentificationNumber { get; set; }

      public string IDType {  get; set; } =string.Empty;

      public Guid UserId { get; set; } = Guid.Empty;

    }
}
