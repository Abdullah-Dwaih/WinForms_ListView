using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class FrmListView : Form
    {
        public FrmListView()
        {
            InitializeComponent();
        }

        private void btn_Add_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_Id.Text) || string.IsNullOrEmpty(txt_Name.Text))
            {
                MessageBox.Show("Not valid");
                return;
            }

            ListViewItem Item = new ListViewItem(txt_Id.Text.Trim());

            if (rad_Male.Checked ) 
                Item.ImageIndex = 0;
            else
                Item.ImageIndex = 1;

            Item.SubItems.Add(txt_Name.Text.Trim());

            listView1.Items.Add(Item);

            txt_Name.Clear();
            txt_Id.Clear();
            txt_Id.Focus();
        }

        private void btn_Remove_Click(object sender, EventArgs e)
        {
            if (listView1.Items.Count > 0)
            {
                listView1.Items.Remove(listView1.SelectedItems[0]);
            }
            else
            {
                MessageBox.Show("No Items to Delete");
                return;
            }
        }

        private void btn_Random_Click(object sender, EventArgs e)
        {
            for (int i = 1; i<=10; i++)
            {
                ListViewItem Item = new ListViewItem(i.ToString());

                if (i % 2 == 0)
                    Item.ImageIndex = 0;
                else
                    Item.ImageIndex= 1;

                Item.SubItems.Add("Person" + i.ToString());

                listView1.Items.Add(Item);
            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            listView1.View = View.Details;
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            listView1.View = View.SmallIcon;
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            listView1.View = View.LargeIcon;
        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            listView1.View = View.Tile;
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            listView1.View = View.List;
        }

        private void btn_Clear_Click(object sender, EventArgs e)
        {
            
                listView1.Items.Clear();
            
        }
    }
}
