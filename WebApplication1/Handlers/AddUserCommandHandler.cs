using MediatR;
using WebApplication1.Commands;
using WebApplication1.Interfaces;
using WebApplication1.Models;

namespace WebApplication1.Handlers
{
    public class AddUserCommandHandler : IRequestHandler<AddUserCommand, User>
    {
        private readonly IUser _userRepository;

        public AddUserCommandHandler(IUser userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<User> Handle(AddUserCommand request, CancellationToken cancellationToken)
        {
            var user = new User
            {
                Name = request.Name,
                Email = request.Email
            };

            await _userRepository.CreateUserAsync(user);
            return user;
        }
    }
}
