using AutoMapper;
using NationalPark1.Models;
using NationalPark1.Models.DTOs;

namespace NationalPark1.DTOMapping
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<NationalParkDto,NationalPark>().ReverseMap();
            CreateMap<TrailDto,Trail>().ReverseMap();
        }
    }
}
