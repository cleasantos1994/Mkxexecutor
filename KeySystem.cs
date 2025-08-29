using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace mkxecutor
{
    public partial class KeySystem : Form
    {
        private bool clicked;
        public KeySystem()
        {
            InitializeComponent();
        }

        private void freecontinue_Click(object sender, System.EventArgs e)
        {
            Application.Exit();
            
        }

        private void checkkey_Click(object sender, System.EventArgs e)
        {
            if (clicked)
            {

            }
        }

        private void KeySystem_Load(object sender, System.EventArgs e)
        {
            clicked = false;
        }
    }
}
