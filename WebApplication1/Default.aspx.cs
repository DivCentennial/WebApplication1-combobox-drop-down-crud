using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebAppTutorial
{
    public partial class Departments : Page
    {
        string connectionString = "Data Source=DIVYANSHOO\\SQLEXPRESS;Initial Catalog=Company;Integrated Security=True;";
        DataSet ds;
        int currentIndex = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDepartments();
                BindGrid();
                ShowRecord(0); // Show first record by default
            }
        }

        private void LoadDepartments()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter adp = new SqlDataAdapter("SELECT * FROM Department_Details", con);
                DataSet localDs = new DataSet();
                adp.Fill(localDs, "Departments");

                ddlDepartments.DataSource = localDs.Tables["Departments"];
                ddlDepartments.DataTextField = "Department_Name";
                ddlDepartments.DataValueField = "Department_ID";
                ddlDepartments.DataBind();

                ViewState["DepartmentsDataSet"] = localDs; // Store in ViewState
            }
        }


        private void BindGrid()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter adp = new SqlDataAdapter("SELECT * FROM Department_Details", con);
                DataSet gridDs = new DataSet();
                adp.Fill(gridDs, "Departments");
                GridView1.DataSource = gridDs.Tables["Departments"];
                GridView1.DataBind();
            }
        }

        private void ShowRecord(int index)
        {
            ds = ViewState["DepartmentsDataSet"] as DataSet;
            if (ds != null && ds.Tables["Departments"].Rows.Count > 0)
            {
                currentIndex = index;
                txtDeptID.Text = ds.Tables["Departments"].Rows[index]["Department_ID"].ToString();
                txtDeptName.Text = ds.Tables["Departments"].Rows[index]["Department_Name"].ToString();
                ddlDepartments.SelectedIndex = index;
            }
        }


        protected void ddlDepartments_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowRecord(ddlDepartments.SelectedIndex);
        }

        protected void btnFirst_Click(object sender, EventArgs e) => ShowRecord(0);

        protected void btnLast_Click(object sender, EventArgs e)
        {
            int lastIndex = ds.Tables["Departments"].Rows.Count - 1;
            ShowRecord(lastIndex);
        }

        protected void btnNext_Click(object sender, EventArgs e)
        {
            if (currentIndex < ds.Tables["Departments"].Rows.Count - 1)
                ShowRecord(currentIndex + 1);
        }

        protected void btnPrev_Click(object sender, EventArgs e)
        {
            if (currentIndex > 0)
                ShowRecord(currentIndex - 1);
        }
    }
}
