using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeNamespace
{
    public class Employee
    {
        private string _id, _firstname, _lastname, _position;

        public Employee(string _id, string _firstname, string _lastname, string _position)
        {
            this._id = _id;
            this._firstname = _firstname;
            this._lastname = _lastname;
            this._position = _position;
        }

        public string id
        {

            get { return _id; }
            set { _id = value; }

        }

        public string firstname
        {
            get { return _firstname; }
            set { _firstname = value; }

        }

        public string lastname
        {
            get { return _lastname; }
            set { _lastname = value; }

        }
        public string position
        {
            get { return _position; }
            set { _position = value; }
        }
    }
}
