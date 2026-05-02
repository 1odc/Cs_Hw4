using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cs_Hw4
{
    public class Passport
    {
        string number;
        string fullname;
        DateTime issueDate;

        public Passport(string number, string fullname, DateTime issueDate)
        {
            if (string.IsNullOrWhiteSpace(number))
                throw new Exception("Invalid passport number");

            if (string.IsNullOrWhiteSpace(fullname))
                throw new Exception("Invalid name");

            if (issueDate > DateTime.Now)
                throw new Exception("Invalid date");

            this.number = number;
            this.fullname = fullname;
            this.issueDate = issueDate;
        }

        public void Print()
        {
            Console.WriteLine(number);
            Console.WriteLine(fullname);
            Console.WriteLine(issueDate.ToShortDateString());
        }
    }
}
