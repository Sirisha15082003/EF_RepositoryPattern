using System;
using System.Collections.Generic;
using EF_Repository_Pattern.Models;

namespace EF_Repository_Pattern.Repository
{
    public interface IStudentRepository
    {
        IEnumerable<Students> GetAll(); //for multiple records
        Students GetById(int id); //you will get either one row or null
        int CreateStudent(Students s);
        int UpdateStudent(Students s);
        int DeleteStudent(int id);
    }
}
