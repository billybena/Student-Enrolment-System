using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    class Student : Person
    {
        public const string DEF_STUDENT_ID = "No ID provided";
        public const string DEF_STUDENT_PROGRAM = "No Program provided";
        public const string DEF_DATE_REG = "No registration date provided";

        // Student inherits Person
        

        // Property Assessor Method for student id
        public string StudentId { get; set; } 
        
        // Property Assessor Method for student program
        public string StudentProgram { get; set; }

        // Property Assessor Method for student date of registration
        public string StudentDate { get; set; }

        // No-arg constructor
        public Student() : this(DEF_STUDENT_ID, DEF_STUDENT_PROGRAM, DEF_DATE_REG, DEF_NAME, DEF_EMAIL, DEF_PHONE_NUMBER)
        {

        }

        // all-arg constructor
        public Student(string id, string program, string date, string PersonName, string PersonEmail, string PhoneNumber) 
            : base(PersonName, PersonEmail, PhoneNumber)
        {
            StudentId = id; 
            StudentProgram = program;
            StudentDate = date;
        }

        // Constructor for student id only
        public Student(string id)
        {
            this.StudentId = id;
        }

        // ToString method 
        public override string ToString()
        {
            return base.ToString() + "\nID: " + StudentId + "\n" + "Program: " + StudentProgram + "\n" + "Date: " + StudentDate;
        }

        // override equals method
        public override bool Equals(object obj)
        {
            if (obj == null)//check null object to avoid NullReferenceException
                return false;
            if (ReferenceEquals(obj, this))//check reference equality
                return true;
            if (obj.GetType() != this.GetType())//check different object types
                return false;
            Student s1 = (Student)obj;
            return s1.StudentId == this.StudentId;
        }

       //overloading == and !=
        public static bool operator ==(Student student1, Student student2)
        {
            return object.Equals(student1, student2);
        }
        public static bool operator !=(Student student1, Student student2)
        {
            return !object.Equals(student1, student2);
        }


        public override int GetHashCode()
        {
            return this.StudentId.GetHashCode();
        }
    }
}
