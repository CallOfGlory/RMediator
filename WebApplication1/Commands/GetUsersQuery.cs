using MediatR;
using WebApplication1.Models;

namespace WebApplication1.Commands
{
    public class GetUsersQuery : IRequest<List<User>>
    {
    }
}
