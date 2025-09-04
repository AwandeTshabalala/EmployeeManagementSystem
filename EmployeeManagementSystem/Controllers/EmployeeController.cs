using EmployeeManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;




namespace EmployeeManagementSystem.Controllers
{
    public class EmployeeController : Controller
    {

        private static readonly EmployeeService _employeeService = new EmployeeService();


        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult AddEmployee()
        {
            var redirect = CheckAdminSession();
            if (redirect != null) return redirect;


            return View();
        }

        [HttpPost]
        public IActionResult AddEmployee(Employee employee)
        {
            if (ModelState.IsValid)
            {
                _employeeService.AddEmployee(employee);
  
                return RedirectToAction("ViewEmployee");
            }
            return View(employee);
        }

        public IActionResult ViewEmployee()
        {
            var redirect = CheckAdminSession();
            if (redirect != null) return redirect;

            var employees = _employeeService.GetAllEmployees();
            return View(employees);
        }

        [HttpGet]
        public IActionResult EditEmployee(int id)
        {
            var redirect = CheckAdminSession();
            if (redirect != null) return redirect;


            var employee = _employeeService.GetEmployeeById(id);
            if (employee == null) return NotFound();
            return View(employee);
        }

        [HttpPost]
        public IActionResult EditEmployee(Employee updatedEmployee)
        {
            if (ModelState.IsValid)
            {
                _employeeService.UpdateEmployee(updatedEmployee);
                return RedirectToAction("ViewEmployee"); 
            }
            return View(updatedEmployee); 
        }

        [HttpGet]
        public IActionResult DeleteEmployee(int id)
        {
            var redirect = CheckAdminSession();
            if (redirect != null) return redirect;


            var employee = _employeeService.GetEmployeeById(id);
            if (employee == null) return NotFound();
            return View(employee);
        }

        [HttpPost, ActionName("DeleteEmployee")]
        public IActionResult DeleteConfirmed(int id)
        {
            _employeeService.RemoveEmployee(id);
            return RedirectToAction("ViewEmployee");
        }

        private bool IsAdminLoggedIn()
        {
            return !string.IsNullOrEmpty(HttpContext.Session.GetString("AdminUsername"));
        }

        private IActionResult CheckAdminSession()
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("Login", "ViewEmployee");
            return null;
        }
    }
}
