using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace app10
{
    public partial class Form1 : Form
    {
        MySqlConnection connection = new MySqlConnection();
        DataSet myDS = new DataSet();
        MySqlDataAdapter myDA;

        int recount;
        int recPOS;

        public Form1()
        {
            InitializeComponent();
        }

        private void getAllRecoreds()
        {
            string getALLSQL = "SELECT * FROM information";
            myDA = new MySqlDataAdapter(getALLSQL, connection);
            myDS.Tables.Clear();
            myDA.Fill(myDS, "myTBL");
            recount = myDS.Tables["myTBL"].Rows.Count;
        }


        private void Form1_Load(object sender, EventArgs e)
        {



            string connectionString = @"server=localhost;user id=root;password=;database=studentdb";
            connection = new MySqlConnection(connectionString);
            connection.Open();
            MessageBox.Show(connection.State.ToString());
            this.getAllRecoreds();



            txtsid.Text = myDS.Tables["myTBL"].Rows[0][0].ToString();
            txtsname.Text = myDS.Tables["myTBL"].Rows[0][1].ToString();
            txtsbatch.Text = myDS.Tables["myTBL"].Rows[0][2].ToString();
            txtscourse.Text = myDS.Tables["myTBL"].Rows[0][3].ToString();
            txtsaddress.Text = myDS.Tables["myTBL"].Rows[0][4].ToString();
            connection.Close();



        }

        private void btnconnect_Click(object sender, EventArgs e)
        {





        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            if (connection.State == ConnectionState.Closed)
            {
                connection.Open();

                string insertSQL = "INSERT INTO information VALUES('" + txtsid.Text + "','" + txtsname.Text + "','" + txtsbatch.Text + "','"
                    + txtscourse.Text + "','" + txtsaddress.Text + "')";

                MySqlCommand sqlcmd = new MySqlCommand(insertSQL, connection);
                sqlcmd.ExecuteNonQuery();
                MessageBox.Show("New Recoard Added mudari");


                this.getAllRecoreds();
                this.calltoDGV();

            }
            else
            {

            }
        }
        private void clear()
        {
            txtsid.Text = "";
            txtsname.Text = "";
            txtsbatch.Text = "";
            txtscourse.Text = "";
            txtsaddress.Text = "";

        }

        private void recordcallFormDB()
        {
            txtsid.Text = myDS.Tables["myTBL"].Rows[recPOS][0].ToString();
            txtsname.Text = myDS.Tables["myTBL"].Rows[recPOS][1].ToString();
            txtsbatch.Text = myDS.Tables["myTBL"].Rows[recPOS][2].ToString();
            txtscourse.Text = myDS.Tables["myTBL"].Rows[recPOS][3].ToString();
            txtsaddress.Text = myDS.Tables["myTBL"].Rows[recPOS][4].ToString();
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            DialogResult = MessageBox.Show("Do you really want to update this selected record", "Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (DialogResult == DialogResult.Yes)
            {
                if (connection.State != ConnectionState.Open)
                {
                    connection.Open();
                }

                string updateSQL = "UPDATE information SET S_name= '" + txtsname.Text.Trim() + "',S_batch='" + txtsbatch.Text.Trim() + "',S_course='" + txtscourse.Text.Trim() + "',S_address='" + txtsaddress.Text.Trim() + "'WHERE S_id='" + int.Parse(txtsid.Text.Trim()) + "'";

                MessageBox.Show(updateSQL);

                MySqlCommand sqlcmd = new MySqlCommand(updateSQL, connection);

                sqlcmd.ExecuteNonQuery();

                MessageBox.Show("Record updated");
                this.clear();
                this.getAllRecoreds();
                this.calltoDGV();


                if (connection.State != ConnectionState.Closed)
                {
                    connection.Close();
                }

            }
        }

        private void btnnext_Click(object sender, EventArgs e)
        {
            recPOS++;
            if (recPOS <= recount - 1)
            {
                this.recordcallFormDB();
            }
            else
            {
                DialogResult respond = MessageBox.Show("You are in the last recored.\nDo you want to move to first Record are you sure?", "Next", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button1);
                if (respond == DialogResult.Yes)
                {
                    recPOS = 0;
                    this.recordcallFormDB();
                }
                else
                {



                }




            }
        }

        private void btnprevious_Click(object sender, EventArgs e)
        {
            recPOS--;
            if (recPOS >= 0)
            {
                this.recordcallFormDB();
            }
            else
            {
                DialogResult respond = MessageBox.Show("You are in the last recored.\nDo you want to move to first Record?", "Previous", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button1);
                if (respond == DialogResult.Yes)
                {
                    recPOS = recount - 1;
                    this.recordcallFormDB();
                }
                else
                {

                }




            }
        }

        private void btndelet_Click(object sender, EventArgs e)
        {
            DialogResult = MessageBox.Show("Do you really want to delete this selected record", "Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (DialogResult == DialogResult.Yes)
            {
                if (connection.State != ConnectionState.Open)
                {
                    connection.Open();
                }

                string deleteSQL = "DELETE FROM information WHERE S_id='" + int.Parse(txtsid.Text.Trim()) + "'";

                MySqlCommand sqlcmd = new MySqlCommand(deleteSQL, connection);

                sqlcmd.ExecuteNonQuery();

                MessageBox.Show("Record Deleted");
                this.clear();
                this.getAllRecoreds();
                this.calltoDGV();

                if (connection.State != ConnectionState.Closed)
                {
                    connection.Close();
                }

            }
        }

        private void calltoDGV()
        {
            dgv.DataSource = myDS.Tables["myTBL"];

            dgv.Columns[0].HeaderText = "Student ID";
            dgv.Columns[1].HeaderText = "Full Name";
            dgv.Columns[2].HeaderText = "Batch";
            dgv.Columns[3].HeaderText = "Course";
            dgv.Columns[4].HeaderText = "Address";

            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

             




        private void btngrid_Click(object sender, EventArgs e)
        {
            if (connection.State != ConnectionState.Open)
            {
                connection.Open();
            }
            dgv.Refresh();
            dgv.DataSource = myDS.Tables["myTBL"];

            dgv.Columns[1].HeaderText = "Student ID";
            dgv.Columns[2].HeaderText = "Full Name";
            dgv.Columns[3].HeaderText = "Batch";
            dgv.Columns[4].HeaderText = "Course";
            dgv.Columns[5].HeaderText = "Address";

            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;


            connection.Close();
        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowid = e.RowIndex;
            txtsid.Text = dgv.Rows[rowid].Cells[1].Value.ToString();
            txtsname.Text = dgv.Rows[rowid].Cells[2].Value.ToString();
            txtsbatch.Text = dgv.Rows[rowid].Cells[3].Value.ToString();
            txtscourse.Text = dgv.Rows[rowid].Cells[4].Value.ToString();
            txtsaddress.Text = dgv.Rows[rowid].Cells[5].Value.ToString();
        }

        private void dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnRows_Click(object sender, EventArgs e)
        {
            for(int x = 0; x <= dgv.Rows.Count -1;x++)
            {
                bool val = Convert.ToBoolean(dgv.Rows[x].Cells[0].Value);
                if(val)
                {
                    MessageBox.Show(dgv.Rows[x].Cells[1].Value.ToString());
                }
            }
        }
    }
}

   









    



