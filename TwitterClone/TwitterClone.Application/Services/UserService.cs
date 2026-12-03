using TwitterClone.Application.DTOs;
using TwitterClone.Application.Interfaces;
using TwitterClone.Application.Mappings;


namespace TwitterClone.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;


        public UserService(IUserRepository userRepository, IPasswordHasher passwordHasher)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
        }

        public ResponseUserDto? CreateUser(CreateUserDto createUserDto)
        {
            if (createUserDto == null
               || string.IsNullOrEmpty(createUserDto.FirstName)
               || string.IsNullOrEmpty(createUserDto.LastName)
               || string.IsNullOrEmpty(createUserDto.Email)
               || string.IsNullOrEmpty(createUserDto.Password))
            {
                return null;
            }

            bool existingEmail = _userRepository.IsEmailExists(createUserDto.Email);

            if (existingEmail)
            {
                return null;
            }

            var newUser = new CreateUserDto
            {
                FirstName = createUserDto.FirstName.Trim(),
                LastName = createUserDto.LastName.Trim(),
                Email = createUserDto.Email.Trim(),
                UserName = createUserDto.UserName.Trim(),

                Password = _passwordHasher.Hash(createUserDto.ToDto(), createUserDto.Password).Trim()
            };

            var userCreated = _userRepository.CreateUser(newUser);
            if (userCreated == null)
            {
                return null;
            }

            return new ResponseUserDto
            {
                Id = userCreated.Id,
                Email = userCreated.Email,
                UserName = userCreated.UserName,
                Gender = userCreated.Gender,
                Phone = userCreated.Phone
            };



        }

        public bool DeleteUser(Guid userId)
        {
            var deletedUser = _userRepository.DeleteById(userId);
            if (!deletedUser)
            {
                return false;
            }
            return true;
        }

        public ResponseUserDto? GetUserById(Guid userId)
        {
            var userFound = _userRepository.FetchUserById(userId);
            if (userFound == null)
            {
                return null;
            }

            return new ResponseUserDto
            {
                Id = userFound.Id,
                UserName = userFound.UserName,
                Email = userFound.Email,
                Gender = userFound.Gender,
                Phone = userFound.Phone
            };


        }

        public List<ResponseUserDto> GetUsers()
        {
            var users = _userRepository.FetchAllUsers();
            if (users == null || users.Count == 0)
            {
                return [];
            }
            return [.. users.Select(u => new ResponseUserDto
            {
                Id = u.Id,
                UserName = u.UserName,
                Email = u.Email,
                Gender = u.Gender,
                Phone = u.Phone
            })];
        }

        //public ResponseUserDto? PatchUser(Guid userId, PatchUpdateUserDto patchUpdateUserDto)
        //{
        //    if (patchUpdateUserDto == null)
        //    {
        //        return null;
        //    }

        //    if (string.IsNullOrEmpty(patchUpdateUserDto.FirstName)
        //        && string.IsNullOrEmpty(patchUpdateUserDto.LastName)
        //        && string.IsNullOrEmpty(patchUpdateUserDto.Password)
        //        && string.IsNullOrEmpty(patchUpdateUserDto.Gender)
        //        && string.IsNullOrEmpty(patchUpdateUserDto.Phone))
        //    {
        //        return null;
        //    }

        //    var patchedUser = _userRepository.PatchUser(userId, patchUpdateUserDto);

        //    return new ResponseUserDto
        //    {
        //        Id = patchedUser?.Id,
        //        UserName = patchedUser.UserName,
        //        Email = patchedUser?.Email,
        //        Gender = patchedUser?.Gender,
        //        Phone = patchedUser?.Phone
        //    };
        //}

        public ResponseUserDto? UpdateUser(Guid userId, UpdateUserDto updateUserDto)
        {
            if (updateUserDto == null
               || string.IsNullOrEmpty(updateUserDto.FirstName)
               || string.IsNullOrEmpty(updateUserDto.LastName)
               || string.IsNullOrEmpty(updateUserDto.UserName)
               || string.IsNullOrEmpty(updateUserDto.Bio)
               || string.IsNullOrEmpty(updateUserDto.AvatarUrl)
               || string.IsNullOrEmpty(updateUserDto.Password)
               || string.IsNullOrEmpty(updateUserDto.Gender)
               || string.IsNullOrEmpty(updateUserDto.Phone)
               || _userRepository.ModifyUser(userId, updateUserDto) == null)
            {
                return null;
            }

            var updatedUser = _userRepository.ModifyUser(userId, updateUserDto);
            if (updatedUser is null)
            {
                return null;
            }



            return new ResponseUserDto
            {
                Id = updatedUser?.Id,
                FirstName = updatedUser?.FirstName,
                LastName = updatedUser?.LastName,
                UserName = updatedUser?.UserName,
                Email = updatedUser?.Email,
                Bio = updatedUser?.Bio,
                AvatarUrl = updatedUser?.AvatarUrl,
                Gender = updatedUser?.Gender,
                Phone = updatedUser?.Phone
            };
        }
    }
}
