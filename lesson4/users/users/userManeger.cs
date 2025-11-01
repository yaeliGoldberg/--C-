using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace users
{
    class userManeger
    {



        private List<user> user = new List<user>();

        //הוספה
        public void Adduser(string name,string pass)
        {
            user u = new user();
            u.Name = name;
            u.Pass = pass;
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Enter a name!! ");
                return;
            }

            if (user.Contains(u))
            {

                MessageBox.Show(name + " wellcome to");
            }
            else
            {
                Form2 f = new Form2();
                f.ShowDialog();
            }

            MessageBox.Show("שם זה כבר קיים במערכת , אנא נסה שנית.");
        }






    }
}
