using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TheHealthClubApplication
{
    public partial class receiptForm : Form
    {
        //  Declaramos la variable pública
        public RichTextBox miRichTextBox;

        public receiptForm()
        {
            InitializeComponent();

            
            miRichTextBox = this.richTextBoxOutput;
        }

        private void receiptForm_Load(object sender, EventArgs e)
        {
          
        }
    }
}
