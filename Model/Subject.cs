using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    class Subject
    {
        // constant defaults
       public const string DEF_SUBJECT_CODE = "No code provided";
       public const string DEF_SUBJECT_NAME = "No subject name provided";
       public const string DEF_COST = "No cost provided";

       

        // property assessor for subject code
        public string SubjectCode {  get; set; }
        
        // property assessor for subject name
        public string SubjectName { get; set; }

        // property assessor for subject cost
        public string SubjectCost { get; set; }

        // Non-arg constructor
        public Subject() : this(DEF_SUBJECT_CODE, DEF_SUBJECT_NAME, DEF_COST)
            {

            }

        // All-arg constructor
        public Subject(string subjectCode,  string subjectName, string cost)
        {
            SubjectCode = subjectCode;
            SubjectName = subjectName;
            SubjectCost = cost;
        }
        
        // ToString method
        public override string ToString()
        {
            return "subjec code: " + SubjectCode + "\n" + "subject name: " + SubjectName + "\n" + "subject cost: " + SubjectCost;
        }
    }
}
