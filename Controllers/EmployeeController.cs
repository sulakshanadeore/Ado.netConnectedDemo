using Ado.netConnectedDemo.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace Ado.netConnectedDemo.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IConfiguration _config;
        string cnstring = null;
        public EmployeeController(IConfiguration config)
        {
                _config=config;
             cnstring = _config.GetConnectionString("DefaultConnection");
        }


        public ActionResult Update(int id)
        {
            SqlConnection cn = new SqlConnection(cnstring);
            SqlCommand cmd = new SqlCommand("Select * from emp where empid=@id", cn);
            cmd.Parameters.AddWithValue("id", id);
            cn.Open();
            SqlDataReader dr=cmd.ExecuteReader();
            Employee emp = new Employee();
            if (dr.HasRows) {

                dr.Read();
                emp.EmployeeName = dr["EmpName"].ToString();
                emp.Salary =Convert.ToSingle(dr["Sal"]);
            }
            cn.Close();
            cn.Dispose();
            return View(emp);
        }
        [HttpPost]  
        public ActionResult Update(int id,Employee emp)
        {
            SqlConnection cn = new SqlConnection(cnstring);
            SqlCommand cmd = new SqlCommand("update Emp set EmpName=@EmpName,Sal=@Sal where empid=@id", cn);
            cmd.Parameters.AddWithValue("@id", id);

            cmd.Parameters.AddWithValue("@EmpName", emp.EmployeeName); 

            cmd.Parameters.AddWithValue("@Sal", emp.Salary);
            cn.Open();
            cmd.ExecuteNonQuery();
                        cn.Close();
            cn.Dispose();
            return View();
        }


        public ActionResult CreateEmployee()
        {

            return View();
        }

        [HttpPost]
        public ActionResult CreateEmployee(Employee emp)
        {
            SqlConnection cn = new SqlConnection(cnstring);
            SqlCommand cmd = new SqlCommand("insert into Emp values(@EmpName,@Sal)", cn);
            cmd.Parameters.AddWithValue("@EmpName",emp.EmployeeName);

            cmd.Parameters.AddWithValue("@Sal", emp.Salary);
            cn.Open();
            cmd.ExecuteNonQuery();

            cn.Close();
            cn.Dispose();
            return View();
        }



        // GET: EmployeeController
        public ActionResult Index()
        {
            List<Employee> emplist=new List<Employee>();    
          SqlConnection cn=new SqlConnection(cnstring);
            SqlCommand cmd = new SqlCommand("select * from emp", cn);
            cn.Open();
            SqlDataReader dr=cmd.ExecuteReader();
            while (dr.Read())
            {

                emplist.Add(new Employee
                {
                    Id = Convert.ToInt32(dr["EmpId"]),
                    EmployeeName = dr["EmpName"].ToString(),
                    Salary = Convert.ToSingle(dr["Sal"])
                });
               

            }

            cn.Close();
            cn.Dispose();

            return View(emplist);
        }

        // GET: EmployeeController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: EmployeeController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: EmployeeController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: EmployeeController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: EmployeeController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: EmployeeController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: EmployeeController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
