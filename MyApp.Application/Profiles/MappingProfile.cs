using AutoMapper;
using Hotel.Application.DTOs.UsersDtos;
using Hotel.Domen.Entitys;

namespace Architecture.Application.Profiles
{
    public class MappingProfile: Profile
    {
        public MappingProfile()
        {
            CreateMap<Users, UsersDto>().ReverseMap();
          
        }
    }
}
