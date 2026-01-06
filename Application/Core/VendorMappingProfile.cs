using AutoMapper;
using Domain;
using Domain.Dtos;

namespace Application.Core
{
    public class VendorMappingProfile : Profile
    {
        public VendorMappingProfile()
        {
            CreateMap<VendorMasterDto, VendorMaster>();
            CreateMap<VendorMaster, VendorMasterDto>();
        }
    }
}
