using Ado.netConnectedDemo.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.SqlTypes;

namespace Ado.netConnectedDemo.Controllers
{
    public class DisconnectedEmployeeController : Controller
    {
        private readonly IConfiguration _config;
        private string? cnstring;
        private SqlConnection cn;
        private SqlDataAdapter da;
        DataSet ds = new DataSet();
        public DisconnectedEmployeeController(IConfiguration config)
        {
            _config = config;
            cnstring = _config.GetConnectionString("DefaultConnection");
             cn = new SqlConnection(cnstring);
            da = new SqlDataAdapter("select * from emp", cn);
            da.MissingSchemaAction = MissingSchemaAction.AddWithKey;
            da.Fill(ds, "Emp");
        }
        // GET: DisconnectedEmployeeController
        public ActionResult Index()
        {

           
            List<Employee> emplist=new List<Employee>();
            for (int i = 0; i < ds.Tables["Emp"].Rows.Count;i++)
            {
                DataRow drow =ds.Tables["Emp"].Rows[i];
                Employee emp = new Employee();
                emp.Id = Convert.ToInt32(drow["EmpId"]);
                emp.EmployeeName =drow["EmpName"].ToString();
                emp.Salary = Convert.ToSingle(drow["Sal"]);

                emplist.Add(emp);

            }


            return View(emplist);
        }

        // GET: DisconnectedEmployeeController/Details/5
        public ActionResult Details(int id)
        {

            DataRow emp = ds.Tables["Emp"].Rows.Find(id);
           
                Employee emp1 = new Employee();
                emp1.Id = Convert.ToInt32(emp["EmpId"]);
                emp1.EmployeeName = emp["EmpName"].ToString();
                emp1.Salary = Convert.ToSingle(emp["Sal"]);

              

            
            return View(emp1);
        }

        // GET: DisconnectedEmployeeController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: DisconnectedEmployeeController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                DataRow drow=ds.Tables["Emp"].NewRow();
                //DataTable dt=ds.Tables["Emp"];
                //DataRow drow=dt.NewRow();//Empty row

                drow["EmpName"] = collection["EmployeeName"].ToString();
                drow["Sal"] = Convert.ToSingle(collection["Salary"]);

                ds.Tables["Emp"].Rows.Add(drow);

                SqlCommandBuilder bldr = new SqlCommandBuilder(da);
                da.Update(ds.Tables["Emp"]);
                


                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: DisconnectedEmployeeController/Edit/5
        public ActionResult Edit(int id)
        {

            DataRow emp=ds.Tables["Emp"].Rows.Find(id);
            if (emp!=null)
            {
                Employee    emp1=new Employee();
                emp1.Id = Convert.ToInt32(emp["EmpId"]);
                emp1.EmployeeName = emp["EmpName"].ToString();
                emp1.Salary = Convert.ToSingle(emp["Sal"]);

                return View(emp1);

            }
            else {
                ViewBag.msg = "This employeeid doesn't exist";
                
                return View(); }
            
        }

        // POST: DisconnectedEmployeeController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                DataRow emp = ds.Tables["Emp"].Rows.Find(id);
                if (emp != null)
                {
                //    emp["EmpId"] = Convert.ToInt32(collection["Id"]);
                    emp["EmpName"] =collection["EmployeeName"].ToString();
                    emp["Sal"] = Convert.ToSingle(collection["Salary"]);

                    SqlCommandBuilder bldr = new SqlCommandBuilder(da);
                    da.Update(ds.Tables["Emp"]);



                    return RedirectToAction(nameof(Index));
                }
                return View();
            }
            catch
            {
                return View();
            }
        }

        // GET: DisconnectedEmployeeController/Delete/5
        public ActionResult Delete(int id)
        {
            DataRow emp = ds.Tables["Emp"].Rows.Find(id);
            if (emp != null)
            {
                Employee emp1 = new Employee();
                emp1.Id = Convert.ToInt32(emp["EmpId"]);
                emp1.EmployeeName = emp["EmpName"].ToString();
                emp1.Salary = Convert.ToSingle(emp["Sal"]);

                return View(emp1);

            }
            else
            {
                ViewBag.msg = "This employeeid doesn't exist";

                return View();
            }
        }

        // POST: DisconnectedEmployeeController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                DataRow emp = ds.Tables["Emp"].Rows.Find(id);
                if (emp != null)
                {
                    emp.Delete();
                    SqlCommandBuilder bldr = new SqlCommandBuilder(da);
                    da.Update(ds.Tables["Emp"]);
                    return RedirectToAction("Index");

                }
                else
                    return View();
            }
            catch
            {
                return View();
            }
        }
    }
}
