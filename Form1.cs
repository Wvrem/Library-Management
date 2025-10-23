using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Practice._1_Library_Management_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Console.WriteLine();
        }
    }
    public class Book
    {
        public int Year { get; set; }
        public string Author { get; set; }
        public string Title { get; set; }
        public int ISBN { get; set; }
        public Book(int year, string author, string title, int isbn)
        {
            Year = year;
            Author = author;
            Title = title;
            ISBN = isbn;
        }
        public void Printinfo()
        {
            Console.WriteLine($"Information from book includes: Year: {Year}, Author: {Author}, Title: {Title}, ISBN: {ISBN}");
        }
    }
    public class Member
    {
        public int MemberID { get; set; }
        public string Name { get; set; }
        public double Phone { get; set; }
        public string lastName;
        public Member(int memberid, string name, double phone)
        {
            MemberID = memberid;
            Name = name;
            Phone = phone;
        }
        public void PrintMemberInfo()
        { Console.WriteLine($"information of member includes: MemberID: {MemberID}, Name: {Name}, Phone: {Phone}");}

    }
    public class Plan
    {
       static void Main()
        {
            Book book = new Book(1233,"Jessica","Habbits",198745320);
            Member member = new Member(155567, "Rose", 20256743209);
            member.lastName = "Casper";
            Console.WriteLine(member.lastName);
            book.Printinfo();
            member.PrintMemberInfo();
        }
    }
}
