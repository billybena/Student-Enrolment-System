using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Test for Student
            Student student = new Student();
            Console.WriteLine(student);
            student.StudentId = "1100";
            student.StudentProgram = "Math A";
            student.StudentDate = "01/03/26";
            Console.WriteLine("student id: " + student.StudentId);
            Console.WriteLine("student program: " + student.StudentProgram);
            Console.WriteLine("student date: " + student.StudentDate);
            Student detailsStudent = new Student("1200", "Physics", "03/03/26", "Robby", "robby@gmail.com", "0445536");
            Console.WriteLine(detailsStudent);
            Student student1 = new Student("1100");
            Student student2 = new Student("1100");
            Console.WriteLine("student1 == student2 " + (student1 == student2));
            Console.WriteLine("student1.Equals(student2) " + student1.Equals(student2));
            Console.WriteLine("student1 != student2 " + (student1 != student2));
            Console.WriteLine("studnet1 hash code: " + student1.GetHashCode());
            Console.WriteLine("studnet2 hash code: " + student2.GetHashCode());
            Student student3 = new Student("1120");
            Console.WriteLine("Student3 hash code: " + student3.GetHashCode());
            Console.WriteLine("student1 == student3 " + (student1 == student3));
            Console.WriteLine("student1.Equals(student3) " + student1.Equals(student3));
            Console.WriteLine("\n");

            ////Test for Person
            Person person = new Person();
            Console.WriteLine(person);
            person.PersonName = "Bob";
            person.PersonEmail = "bob26@gmail.com";
            person.PhoneNumber = "234543";
            Console.WriteLine("person's name: " + person.PersonName);
            Console.WriteLine("person's email: " + person.PersonEmail);
            Console.WriteLine("person's number: " + person.PhoneNumber);
            Person detailsPerson = new Person("Tim", "tim@gmail.com", "04453890");
            Console.WriteLine(detailsPerson);
            Console.WriteLine("\n");



            ////Test for Subject
            Subject subject = new Subject();
            Console.WriteLine(subject);
            subject.SubjectCode = "SC100";
            subject.SubjectName = "Science";
            subject.SubjectCost = "$100";
            Console.WriteLine("Subject code: " + subject.SubjectCode);
            Console.WriteLine("Subject name: " + subject.SubjectName);
            Console.WriteLine("Subject cost: " + subject.SubjectCost);
            Subject detailsSubject = new Subject("PX110", "Physics", "$200");
            Console.WriteLine(detailsSubject);
            Console.WriteLine("\n");


            ////Test for Enrollment
            Enrollment enrollment = new Enrollment();
            Console.WriteLine(enrollment);
            enrollment.EnrollmentDate = "05/03/26";
            enrollment.EnrollmentGrade = "A";
            enrollment.EnrollmentSemester = "2";
            Console.WriteLine("Enrollment date: " + enrollment.EnrollmentDate);
            Console.WriteLine("Enrollment grade: " + enrollment.EnrollmentGrade);
            Console.WriteLine("Enrollment semester: " + enrollment.EnrollmentSemester);
            Enrollment detailsEnrollment = new Enrollment("10/05/25", "B-", "2");
            Console.WriteLine(detailsEnrollment);
            Console.WriteLine("\n");


            //////Test for Address
            Address address = new Address();
            Console.WriteLine(address);
            address.AddressStreetName = "Cashel";
            address.AdressStreetNum = "45";
            address.AddressSuburb = "Marion";
            address.AddressPostCode = "4000";
            Console.WriteLine("Street name: " + address.AddressStreetName);
            Console.WriteLine("Street number: " + address.AdressStreetNum);
            Console.WriteLine("Suburb: " + address.AddressSuburb);
            Console.WriteLine("Post code: " + address.AddressPostCode);
            Address detailsAddress = new Address("23", "Castle", "Marion", "4000");
            Console.WriteLine(detailsAddress);







        }
    }
}
