using Domain;
using MediatR;
using Persistence;
using Microsoft.EntityFrameworkCore;
using Application.Core;

namespace Application.vendor
{
    public class VendorMasterPaginationAndSearch
    {
        public class Query : IRequest<PagedList<VendorMaster>>
        {
            public PagingParams Params { get; set; } = new PagingParams();
        }

        public class Handler : IRequestHandler<Query, PagedList<VendorMaster>>
        {
            private readonly DataContext _context;

            public Handler(DataContext context)
            {
                _context = context;
            }

            public async Task<PagedList<VendorMaster>> Handle(
                Query request,
                CancellationToken cancellationToken)
            {
                var query = _context.VendorMaster
                    .Where(x => x.IsActive)
                    .AsQueryable();

                

                query = query.OrderByDescending(x => x.CreatedDate);

                return await PagedList<VendorMaster>.CreateAsync(
                    query,
                    request.Params.PageNumber,
                    request.Params.PageSize);
            }
        }
    }
}
