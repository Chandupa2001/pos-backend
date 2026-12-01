using JustPOS.Application.Common;

namespace JustPOS.Application.Constants
{
    // Every error the API can return, in one place
    public static class ErrorConstants
    {
        public static class Auth
        {
            public static Error InvalidInput(string message) =>
                Error.Validation("Auth.InvalidInput", message);

            public static readonly Error InvalidCredentials =
                Error.Unauthorized("Auth.InvalidCredentials", "Invalid username or password");

            public static readonly Error Deactivated =
                Error.Unauthorized("Auth.Deactivated", "User is deactivated");
        }

        public static class Users
        {
            public static Error InvalidInput(string message) =>
                Error.Validation("User.InvalidInput", message);

            public static readonly Error EmailExists =
                Error.Conflict("User.EmailExists", "User already exists");

            public static readonly Error UsernameExists =
                Error.Conflict("User.UsernameExists", "Username already exists");

            public static readonly Error Duplicate =
                Error.Conflict("User.Duplicate", "User already exists");

            public static readonly Error SelfDeactivation =
                Error.Validation("User.SelfDeactivation", "You cannot deactivate your own account");

            public static readonly Error NotFound =
                Error.NotFound("User.NotFound", "User not found");

            public static readonly Error NotProfileOwner =
                Error.Forbidden("User.NotProfileOwner", "You can only edit your own profile");

            public static readonly Error RoleChangeNotAllowed =
                Error.Forbidden("User.RoleChangeNotAllowed", "Only an admin can change roles");

            public static readonly Error SelfRoleChange =
                Error.Validation("User.SelfRoleChange", "You cannot change your own role");

            public static readonly Error SelfDeletion =
                Error.Validation("User.SelfDeletion", "You cannot delete your own account");

            public static readonly Error WrongOldPassword =
                Error.Validation("User.WrongOldPassword", "Old password is incorrect");

            public static readonly Error SelfPasswordReset =
                Error.Validation("User.SelfPasswordReset", "Use change password for your own account");
        }

        public static class Setup
        {
            public static Error InvalidInput(string message) =>
                Error.Validation("Setup.InvalidInput", message);

            public static readonly Error InvalidKey =
                Error.Unauthorized("Setup.InvalidKey", "Invalid setup key");

            public static readonly Error AlreadyCompleted =
                Error.Conflict("Setup.AlreadyCompleted", "Setup has already been completed");
        }
    }
}