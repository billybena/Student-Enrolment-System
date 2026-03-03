using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    class Enrollment
    {
        // constant default
        const string DEF_DATE_ENROL = "No enrollment provided";
        const string DEF_GRADE = "No grade provided";
        const string DEF_SEMESTER = "No semester provided";

        

        // property assessor for date
        public string EnrollmentDate {  get; set; }
        
        // property assessor for grade
        public string EnrollmentGrade { get; set; }

        // property assessor for semester
        public string EnrollmentSemester { get; set; }

        // Non-arg constructor
        public Enrollment() : this(DEF_DATE_ENROL, DEF_GRADE, DEF_SEMESTER)
        {

        }

        // All-arg constructor
        public Enrollment(string dateEnrol, string grade, string semester)
        {
            EnrollmentDate = dateEnrol;
            EnrollmentGrade = grade;
            EnrollmentSemester = semester;
        }

        // ToString method
        public override string ToString()
        {
            return "Date of enrollment: " + EnrollmentDate + "\n" + "Grade: " + EnrollmentGrade + "\n" + "Semester: " + EnrollmentSemester;
        }
    }
}
