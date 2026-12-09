namespace TwitterClone.Application.DTOs
{
    public enum SetRolesStatus { Ok, NotFound, InvalidRole, NotAllowed }
    public class SetRolesResult
    {

        public SetRolesStatus Status { get; init; }
        public ResponseUserDto? User { get; init; }
        public string? Error { get; init; }

        public static SetRolesResult Ok(ResponseUserDto user) => new() { Status = SetRolesStatus.Ok, User = user };
        public static SetRolesResult NotFound() => new() { Status = SetRolesStatus.NotFound };
        public static SetRolesResult Invalid(string error) => new() { Status = SetRolesStatus.InvalidRole, Error = error };
        public static SetRolesResult NotAllowed(string error) => new() { Status = SetRolesStatus.NotAllowed, Error = error };
    }
}
