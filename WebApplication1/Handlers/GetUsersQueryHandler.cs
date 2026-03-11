using MediatR;
using WebApplication1.Commands;
using WebApplication1.Interfaces;
using WebApplication1.Models;

namespace WebApplication1.Handlers
{
    public class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, List<User>>
    {
        private readonly IUser _users;

        public GetUsersQueryHandler(IUser users)
        {
            _users = users;
        }

        public async Task<List<User>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
        {
            return await _users.GetAllUsersAsync();
        }
    }



}
