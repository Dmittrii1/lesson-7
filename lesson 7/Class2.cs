using System;
using System.Collections.Generic;
using System.Text;

namespace lesson_7
{

    public interface IValidator
    {
        bool Validate();
    }
    public class PasswordValidator : IValidator
    {
        private string password;

        public PasswordValidator(string password)
        {
            this.password = password;
        }

        public bool Validate()
        {
            if (password.Length < 8)
                return false;

            bool hasDigit = false;

            foreach (char c in password)
            {
                if (char.IsDigit(c))
                    hasDigit = true;
            }

            return hasDigit;
        }
    }
}