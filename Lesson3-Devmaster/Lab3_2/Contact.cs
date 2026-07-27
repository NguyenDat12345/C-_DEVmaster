using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3_2
{
    class Contact
    {
        //khai bao cac truong
        private int id;
        private string firstname;
        private string lastname;
        private string address;
        private string phone;
        private string email;

        //tao contructor khong tham so
        public Contact()
        {
            id = 0;
            firstname = "";
            lastname = "";
            address = "";
            phone = "";
            email = "";
        }

        //tao contructor co tham so
        public Contact(int id, string firstname, string lastname, string address, string phone, string email)
        {
            this.id = id;
            this.firstname = firstname;
            this.lastname = lastname;
            this.address = address;
            this.phone = phone;
            this.email = email;
        }

        //tao thuoc tinh
        public int Id
        {
            get { return id; }
            set { id = value; }
        }
        public string Firstname
        {
            get { return firstname; }
            set { firstname = value; }
        }
        public string Lastname
        {
            get { return lastname; }
            set { lastname = value; }
        }
        public string Address
        {
            get { return address; }
            set { address = value; }
        }
        public string Phone
        {
            get { return phone; }
            set { phone = value; }
        }
        public string Email
        {
            get { return email; }
            set { email = value; }
        }

        //dinh nghia phuong thuc Display
        public void Display()
        {
            Console.WriteLine("Contact ID: " + id);
            Console.WriteLine("Name: {0} {1}", lastname, firstname);
            Console.WriteLine("Address: " + address);
            Console.WriteLine("Phone: " + phone);
            Console.WriteLine("Email: " + email);
        }
    }
}
