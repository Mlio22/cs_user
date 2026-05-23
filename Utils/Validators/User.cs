using System.Net.Mail;
using DTOs;

namespace Utils.Validators
{
    public static class UserValidator
    {
        // validate required data fields and checks like email format
        public static Dictionary<string, string[]> Validate(UserDTO user)
        {
            var errors = new Dictionary<string, string[]>();

            if (string.IsNullOrWhiteSpace(user.FirstName))
            {
                errors["firstName"] = new[] { "First name is required." };
            }

            if (string.IsNullOrWhiteSpace(user.LastName))
            {
                errors["lastName"] = new[] { "Last name is required." };
            }

            if (string.IsNullOrWhiteSpace(user.Email))
            {
                errors["email"] = new[] { "Email is required." };
            }
            else if (!IsValidEmail(user.Email))
            {
                errors["email"] = new[] { "Email format is invalid." };
            }

            return errors;
        }

        // validate email format using System.Net.Mail.MailAddress
        private static bool IsValidEmail(string email)
        {
            try
            {
                var addr = new MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}
