using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    class Person
    {
        // constant defaults 
        public const string DEF_NAME = "No name provided";
        public const string DEF_EMAIL = "No email provided";
        public const string DEF_PHONE_NUMBER = "No phone number provided";
        
        // Property Assessor Method for Person name
        public string PersonName { get; set; }

        // Property Assessor Method for Person email
        public string PersonEmail { get; set; }

        // Property Assessor Method for Person number
        public string PhoneNumber { get; set; }

        // No-arg constructor
        public Person() : this(DEF_NAME, DEF_EMAIL, DEF_PHONE_NUMBER)
            {

            }

        // all-arg constructor
        public Person(string name, string email, string number)
        {
            PersonName = name;
            PersonEmail = email;
            PhoneNumber = number;
        }

        // ToString method 
        public override string ToString()
        {
            return "name: " + PersonName + "\n" + "email: " + PersonEmail + "\n" + "phone number: " + PhoneNumber;
        }
    }
}
