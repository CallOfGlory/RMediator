using MediatR;
using WebApplication1.Commands;
using WebApplication1.Interfaces;
using WebApplication1.Models;

namespace WebApplication1.Handlers
{
    public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, User>
    {
        private readonly IUser _userRepository;

        public GetUserByIdQueryHandler(IUser userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<User> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            return await _userRepository.GetUserByIdAsync(request.Id);
        }
    }
}
