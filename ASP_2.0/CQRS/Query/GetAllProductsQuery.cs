using MediatR;
using ASP_2._0.Profiles;
using ASP_2._0.Models;

namespace ASP_2._0.CQRS.Query
{
    public class GetAllProductsQueryRequest() : IRequest<Result<List<ProductViewProfile>>>
    {

    }

}