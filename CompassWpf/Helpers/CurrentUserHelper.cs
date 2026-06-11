using System;
using System.DirectoryServices.AccountManagement;

namespace CompassWpf.Helpers
{
    public static class CurrentUserHelper
    {
        /// <summary>
        /// Gets the current Windows user's email address
        /// </summary>
        /// <returns>Email address of the current user, or username@domain if email is not available</returns>
        public static string GetCurrentUserEmail()
        {
            try
            {
                // Try to get email from Active Directory
                using (var context = new PrincipalContext(ContextType.Domain))
                {
                    using (var user = UserPrincipal.FindByIdentity(context, Environment.UserName))
                    {
                        if (user != null && !string.IsNullOrEmpty(user.EmailAddress))
                        {
                            return user.EmailAddress;
                        }
                    }
                }
            }
            catch
            {
                // If AD lookup fails, try to construct email from username
            }

            // Fallback: Use Windows username and domain
            try
            {
                var username = Environment.UserName;
                var domain = Environment.UserDomainName;
                
                // Try to construct a reasonable email address
                // You may need to adjust this based on your organization's email format
                return $"{username}@{domain}.com".ToLower();
            }
            catch
            {
                // Last resort fallback
                return "unknown@company.com";
            }
        }

        /// <summary>
        /// Gets the current Windows user's display name
        /// </summary>
        /// <returns>Display name of the current user</returns>
        public static string GetCurrentUserDisplayName()
        {
            try
            {
                using (var context = new PrincipalContext(ContextType.Domain))
                {
                    using (var user = UserPrincipal.FindByIdentity(context, Environment.UserName))
                    {
                        if (user != null && !string.IsNullOrEmpty(user.DisplayName))
                        {
                            return user.DisplayName;
                        }
                    }
                }
            }
            catch
            {
                // Ignore errors
            }

            return Environment.UserName;
        }

        /// <summary>
        /// Gets the current Windows username (without domain)
        /// </summary>
        /// <returns>Username of the current user</returns>
        public static string GetCurrentUsername()
        {
            return Environment.UserName;
        }
    }
}
