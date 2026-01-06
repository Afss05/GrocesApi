using Domain;
using MediatR;
using Persistence;
using Microsoft.EntityFrameworkCore;

namespace Application.vendor
{
    public class VendorMasterList
    {
        public class Query : IRequest<List<VendorMaster>> { }

        public class Handler : IRequestHandler<Query, List<VendorMaster>>
        {
            private readonly DataContext _context;

            public Handler(DataContext context)
            {
                _context = context;
            }

            public async Task<List<VendorMaster>> Handle(
                Query request,
                CancellationToken cancellationToken)
            {
                return await _context.VendorMaster
                    .AsNoTracking()
                    .OrderByDescending(x => x.CreatedDate)
                    .ToListAsync(cancellationToken);
            }
        }
    }
}
