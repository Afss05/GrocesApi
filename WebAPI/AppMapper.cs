using AutoMapper;
using Domain;
using Domain.Dtos;

namespace WebAPI
{
    public class AppMapper : Profile
    {
        public AppMapper()
        {
            CreateMap<VendorMaster, VendorMasterDto>();
        }
    }
}