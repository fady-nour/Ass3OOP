using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ass3OOP
{
    #region part from 1 to 4
    public enum securitylevel {
        Guest,
        Developer,
        Secretary,
        DBA,
        SecurityOfficer
    }
    class HiringDate
    {
        public int Day { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public HiringDate(int Day , int Month , int Year)
        {
            this.Day = Day;
            this.Month = Month;
            this.Year = Year;
        }

    }

    internal class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        private char gender;
        private char Gender {
            get
            { return gender; }
            set
            {
                if (value == 'F' && value == 'M')
                     gender = value; 
            }
        }
        public double Salary { get; set; }
        public securitylevel security {  get; set; }
        public HiringDate hiredate { get; set; }
        public Employee(int id, string name,char gender,double salary, securitylevel s,HiringDate hire)
        {
            Id=id;
            Name=name;
            Gender=gender;
            Salary=salary;
            this.hiredate = hire;
            security = s;
        }
        public override string ToString()
        {
            return $"ID: {Id}, Name: {Name}, Gender: {Gender}, Salary: {string.Format(CultureInfo.InvariantCulture, "{0:C}", Salary)}, Hire Date: {hiredate}, Security Level: {security}";
        }


    }
    #endregion
}
