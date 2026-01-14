using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsOOP
{
    internal class PersonName
    {
        private string _fullname, _title, _fname, _lname;
        public string fullname { get { return _fullname; } set { _fullname = value; } }
        public string title { get { return _title; } set { _title = value; } }
        public string fname { get { return _fname; } set { _fname = value; } }
        public string lname { get { return _lname; } set { _lname = value; } }

        public PersonName()
        {

        }

        public PersonName(string FullName)
        {
            splitName(FullName);
        }

        public void splitName()
        {

            string[] parts = fullname.Split(' ');

            if(parts.Length == 2)
            {
                fname = parts[0];
                lname = parts[1];
            }
            else if(parts.Length == 3 || parts.Length == 4)
            {
                fname = parts[1];
                if (parts.Length > 3)
                {
                    lname = parts[2] + " " + parts[3];
                }
                else lname = parts[2];

                title = parts[0];
                
            }

                //for (int i = 0; i < parts.Length; i++)
                //{
                //    string word = parts[i];

                //    if (word.EndsWith("."))
                //    {
                //        title += word;
                //    }
                //    else if (!word.EndsWith("."))
                //    {
                //        title = parts[0];
                //    }

                //}

        }

        public void splitName(string FullName)
        {
            fullname = FullName;

        }
    }
}
