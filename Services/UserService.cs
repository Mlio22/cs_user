using DTOs;
using Models;
using Utils;

namespace Services
{
    public interface IUserService
    {
        IEnumerable<User> GetUsers();
        User GetUserById(int id);
        void Insert(UserDTO user);
        void UpdateUser(int id, UserDTO user);
        void DeleteUser(int id);
    }

    public class UserService : IUserService
    {
        // todo: add user data source, for now use in-memory list
        private readonly List<User> _users = new List<User>();
        private int _nextUserId = 1;

        // return all users in the data source
        public IEnumerable<User> GetUsers()
        {
            return _users;
        }

        // return a user by id from the data source
        // if the user isn;t found, return error.
        public User GetUserById(int id)
        {
            var result = _users.FirstOrDefault(u => u.UserId == id);
            if (result == null)
            {
                throw new NotFoundException($"User with id {id} is not found.");
            }

            return result;
        }

        public void Insert(UserDTO user)
        {
            if (user == null)
            {
                throw new BadRequestException("User payload is required.");
            }

            // todo: check if email is already used by another user,
            // if yes, return error.
            if (_users.Any(u => u.Email == user.Email))
            {
                throw new ConflictException($"Email {user.Email} is already in use.");
            }

            // get new userId from _nextUserId and increment it for the next user
            var newUser = new User
            {
                UserId = _nextUserId++,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
            };
            _users.Add(newUser);
        }

        public void UpdateUser(int id, UserDTO user)
        {
            if (user == null)
            {
                throw new BadRequestException("User payload is required.");
            }

            // update user by id.
            // if the is not found, return error.
            var currentUser = _users.FirstOrDefault(u => u.UserId == id);
            if (currentUser == null)
            {
                throw new NotFoundException($"User with id {id} is not found.");
            }

            // todo: check if email is already used by another user,
            // if yes, return error.
            if (_users.Any(u => u.Email == user.Email && u.UserId != id))
            {
                throw new ConflictException($"Email {user.Email} is already used");
            }

            currentUser.FirstName = user.FirstName;
            currentUser.LastName = user.LastName;
            currentUser.Email = user.Email;
        }

        public void DeleteUser(int id)
        {
            var user = _users.FirstOrDefault(u => u.UserId == id);
            if (user == null)
            {
                throw new NotFoundException($"User with id {id} is not found.");
            }

            _users.Remove(user);
        }
    }
}
