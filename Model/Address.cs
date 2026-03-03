using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    class Address
    {
        // constant defaults
       public const string DEF_STREET_NUM = "No street number provided";
       public const string DEF_STREET_NAME = "No street name provided";
       public const string DEF_SUBURB = "No suburd provided";
       public const string DEF_POST_CODE = "No post code provided";

        // property assessor method for street number
        public string AdressStreetNum {  get; set; }
       
        // property assessor method for street name
        public string AddressStreetName { get; set; }

        // property assessor method for suburb
        public string AddressSuburb { get; set; }

        // property assessor method for post code
        public string AddressPostCode { get; set; }

        // Non-arg constructor
        public Address() : this(DEF_STREET_NUM, DEF_STREET_NAME, DEF_SUBURB, DEF_POST_CODE)
        {

        }

        // All-arg constructor
        public Address(string streetNum, string streetName, string suburb, string postCode)
        {
            AdressStreetNum = streetNum;
            AddressStreetName = streetName;
            AddressSuburb = suburb;
            AddressPostCode = postCode;
        }

        // ToString method
        public override string ToString()
        {
            return "Street Number: " + AdressStreetNum + "\n" + "Street Name: " + AddressStreetName + "\n" + "Suburb: "
                + AddressSuburb + "\n" + "Post Code: " + AddressPostCode;
        }
    }
}
