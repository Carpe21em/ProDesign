using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProDesign
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void buttonEnter_Click(object sender, EventArgs e)  //вход обычного пользователя
        {
            if (!string.IsNullOrWhiteSpace(textPass.Text))
            {
                string UserPass = "userYo";
                if (textPass.Text == UserPass)
                {
                    UserInterface form = new UserInterface();
                    this.Hide();
                    form.FormClosed += (s, g) => this.Show();   //при закрытии формы UserInterface эта форма будет показана
                    form.Show();
                    textPass.Clear();
                }
                else
                {
                     MessageBox.Show("Такого пользователя не существует. Введен неверный пароль !", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                 MessageBox.Show("Сначала введите пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void buttonAdminEnter_Click(object sender, EventArgs e)    //вход админа
        {

        }
    }
}
