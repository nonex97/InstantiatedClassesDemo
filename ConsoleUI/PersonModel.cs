using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleUI
{
    // Since it's not a static class, it is a Blueprint (you can't use it unless instantiated
    public class PersonModel
    {
        // This can work but it is not supposed to be used like this
        //public string firstName;
        //public string lastName;
        //public string emailAddress;

        // Autoproperties
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string EmailAddress { get; set; }
        public bool HasBeenGreeted { get; set; }

    }
}
