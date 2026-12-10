using TwitterClone.Application.DTOs;
using TwitterClone.Application.Interfaces;
using TwitterClone.Application.Mappings;
using TwitterClone.Domain.Constants;
using TwitterClone.Domain.Entities;


namespace TwitterClone.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly IPasswordHasher _passwordHasher;


        public UserService(IUserRepository userRepository, IRoleRepository roleRepository, IPasswordHasher passwordHasher)
        {
            _userRepository = userRepository;
            _roleRepository = roleRepository;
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
            var userRole = _roleRepository.GetRoleByRoleName(RoleNames.User)
                    ?? throw new InvalidOperationException($"The '{RoleNames.User}' role is missing. Did you run the migration?");

            newUser.UserRoles.Add(new UserRole(Guid.NewGuid()) { Role = userRole });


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

        public SetRolesResult SetRoles(Guid actorId, bool actorIsSuperAdmin, Guid userId, List<string> roleNames)
        {
            // Rule 1
            if (actorId == userId)
            {
                return SetRolesResult.NotAllowed("You can't change your own roles.");
            }

            var user = _userRepository.FetchUserById(userId);
            if (user is null)
            {
                return SetRolesResult.NotFound();
            }

            var current = user.UserRoles.Select(ur => ur.Role.RoleNames).ToHashSet();

            // Rule 2
            if (current.Contains(RoleNames.SuperAdmin))
            {
                return SetRolesResult.NotAllowed("The super admin's roles are set in configuration.");
            }

            // Rule 4: editing an admin
            if (current.Contains(RoleNames.Admin) && !actorIsSuperAdmin)
            {
                return SetRolesResult.NotAllowed("Only the super admin can change an admin's roles.");
            }

            // Match names case-insensitively, then use the stored spelling.
            var rolesByName = _roleRepository.GetAllRoles().ToDictionary(r => r.RoleNames, StringComparer.OrdinalIgnoreCase);

            var requested = roleNames
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Select(name => name.Trim())
                .Append(RoleNames.User) // Rule 5
                .ToList();

            var unknown = requested.FirstOrDefault(name => !rolesByName.ContainsKey(name));
            if (unknown is not null)
            {
                return SetRolesResult.Invalid($"Unknown role '{unknown}'.");
            }

            var wanted = requested.Select(name => rolesByName[name].RoleNames).ToHashSet();

            // Rule 3
            if (wanted.Contains(RoleNames.SuperAdmin))
            {
                return SetRolesResult.NotAllowed("The SuperAdmin role is set in configuration only.");
            }

            // Rule 4: granting Admin
            if (wanted.Contains(RoleNames.Admin) && !actorIsSuperAdmin)
            {
                return SetRolesResult.NotAllowed("Only the super admin can grant the Admin role.");
            }

            foreach (var userRole in user.UserRoles.Where(ur => !wanted.Contains(ur.Role.RoleNames)).ToList())
            {
                _userRepository.RemoveUserRole(userRole);
            }

            foreach (var name in wanted.Where(name => !current.Contains(name)))
            {
                _userRepository.AddUserRole(new UserRole(Guid.NewGuid()) { UserId = user.Id, RoleId = rolesByName[name].Id });
            }

            // Reload, so the DTO has every role and permission name.
            var updatedUser = _userRepository.FetchUserById(userId);
            if (updatedUser is null)
            {
                return SetRolesResult.NotFound();
            }

            return SetRolesResult.Ok(updatedUser.ToDto());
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
