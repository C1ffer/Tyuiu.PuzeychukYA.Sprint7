using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tyuiu.PuzeychukYA.Sprint7.Project.V11
{
    public partial class FormAbout_PYA : Form
    {
        public FormAbout_PYA()
        {
            InitializeComponent();

            labelProgramDescription_PYA.Text =
                "Разработчик: Пузейчук Ян Александрович, группа ПИН-26-1.\n\n" +
                "Программа «Кадровый учёт» создана в рамках изучения языка программирования C#.\n\n" +
                "Организация: Тюменский индустриальный университет, Институт математики и цифровых технологий.\n\n" +
                "Практическая работа: Спринт 7, вариант 11.\n\n" +
                "Внутреннее имя сборки: Tyuiu.PuzeychukYA.Sprint7.Project.V11.";
        }
    }
}
