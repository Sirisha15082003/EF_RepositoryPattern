using System;
using System.Collections.Generic;
using System.Linq;
using EF_Repository_Pattern.Database;
using EF_Repository_Pattern.Models;

namespace EF_Repository_Pattern.Repository
{
    public class StudentRepository : IStudentRepository
    {
        StudentDbContext s = new StudentDbContext(); //Tight coupling no IOC
        int IStudentRepository.CreateStudent(Students stud)
        {
            //Configure context to save the record in the backend
            s.Students.Add(stud); //new record is added in DbSet
            var x = s.SaveChanges(); //adds to the database
            return x;
        }

        int IStudentRepository.DeleteStudent(int id)
        {
            var student = s.Students.Find(id);
            if (student != null)
            {
                s.Students.Remove(student);
                return s.SaveChanges();
            }
            return 0;

        }

        IEnumerable<Students> IStudentRepository.GetAll()
        {
            return s.Students.ToList();  //from dbset                                 
        }

        Students IStudentRepository.GetById(int id)
        {
            return s.Students.Find(id);
        }

        int IStudentRepository.UpdateStudent(Students stud1)
        {
            var es = s.Students.Find(stud1.studentID);
            if(es != null)
            {
                es.Name = stud1.Name;
                es.Age = stud1.Age;
                es.Email = stud1.Email;

                return s.SaveChanges();
            }
            return 0;
        }
    }
}