namespace DecorVista.Models
{
   
        public class RegisterViewModel
        {
            // Basic user info
            public string Username { get; set; }
            public string Email { get; set; }
            public string Password { get; set; }
            public string ConfirmPassword { get; set; }

            // Role selection
            public string Role { get; set; }  // "Homeowner", "Designer"

            // Personal details
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string Phone { get; set; }
            public string? Address { get; set; }

            // Designer-specific
            public int? Experience { get; set; }
            public string? Specialization { get; set; }
            public string? Portfolio { get; set; }
        }
        public class LoginViewModel
        {
            public string Email { get; set; }
            public string Password { get; set; }
        }
    public class UserViewModel
    {
        public int UserId { get; set; }

        // UserDetails
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string ContactNumber { get; set; }
        public string? Address { get; set; }

        // Users
        public string Username { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public bool IsActive { get; set; }

        // Passwords
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
    }

}

