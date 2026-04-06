using System;

namespace EmployeeBonusApp
{
    public abstract class Employee
    {
        public string EmpId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public decimal Wage { get; set; }

        public Employee(string empId, string firstName, string lastName, decimal wage)
        {
            EmpId = empId;
            FirstName = firstName;
            LastName = lastName;
            Wage = wage;
        }

        public abstract decimal CalculateBonus();
        public abstract string GetEmployeeType();
    }

    public class FullTimeEmployee : Employee
    {
        public FullTimeEmployee(string empId, string firstName, string lastName, decimal salary) 
            : base(empId, firstName, lastName, salary) { }

        public override decimal CalculateBonus()
        {
            // พนักงานประจำ คำนวนรายได้พิเศษจากเงินเดือน * 1.2
            return Wage * 1.2m;
        }

        public override string GetEmployeeType()
        {
            return "พนักงานประจำ";
        }
    }

    public class PartTimeEmployee : Employee
    {
        public PartTimeEmployee(string empId, string firstName, string lastName, decimal dailyWage) 
            : base(empId, firstName, lastName, dailyWage) { }

        public override decimal CalculateBonus()
        {
            // พนักงานพาร์ทไทม์ คำนวนรายได้พิเศษเป็นเงินค่าจ้างแรงงาน 5 วัน
            return Wage * 5m;
        }

        public override string GetEmployeeType()
        {
            return "พนักงานพาร์ทไทม์";
        }
    }
}
