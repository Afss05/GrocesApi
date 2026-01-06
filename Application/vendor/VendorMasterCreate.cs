using Domain;
using Domain.Dtos;
using MediatR;
using Persistence;
using AutoMapper;

namespace Application.vendor
{
    public class VendorMasterCreate
    {
        public class Command : IRequest<VendorMaster>
        {
            public VendorMasterDto VendorMasterDto { get; set; }
        }

        public class Handler : IRequestHandler<Command, VendorMaster>
        {
            private readonly DataContext _context;
            private readonly IMapper _mapper;

            public Handler(DataContext context, IMapper mapper)
            {
                _context = context;
                _mapper = mapper;
            }

            public async Task<VendorMaster> Handle(
                Command request,
                CancellationToken cancellationToken)
            {
                var vendor = _mapper.Map<VendorMaster>(request.VendorMasterDto);
                vendor.CreatedDate = DateTime.UtcNow;
                vendor.IsActive = true;

                _context.VendorMaster.Add(vendor);
                await _context.SaveChangesAsync(cancellationToken);

                return vendor;
            }
        }
    }
}
