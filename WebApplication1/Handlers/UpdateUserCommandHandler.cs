using MediatR;
using WebApplication1.Commands;
using WebApplication1.Interfaces;
using WebApplication1.Models;

namespace WebApplication1.Handlers
{
    public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, User>
    {
        private readonly IUser _userRepository;

        public UpdateUserCommandHandler(IUser userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<User> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetUserByIdAsync(request.Id);
            if (user == null) return null;

            user.Name = request.Name;
            user.Email = request.Email;

            await _userRepository.UpdateUserAsync(user);

            return user;
        }
    }
}
