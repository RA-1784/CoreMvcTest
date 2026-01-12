using Microsoft.AspNetCore.Mvc;

namespace CoreMvcTest.Controllers
{
    [Route("Home")]
    public class HomeController : Controller
    {

        [Route("/")]
        [Route("")]
        [Route("Index")]
        public IActionResult Index()
        {
            return View();
        }

        [Route("Display1/{id?}")]
        public string Display1(int id)
        {
            return "the value of Id is:" + id;
        }
        [Route("Display2/{id:int}")]
        public string Display2(int id)
        {
            return "the value of id:" + id;
        }

        [Route("Display3/{id:double?}")]
        public string Display3(double id)
        {
            return "the value of id:" + id;
        }
        [Route("Display4/{id:min(50)}")]
        public string Display4(int id)
        {
            return "the value of id:" + id;
        }
        [Route("Display5/{id:max(100)}")]
        public string Display5(int id)
        {
            return "the value of id:" + id;
        }
        [Route("Display6/{id:range(51,100)}")]
        public string Display6(int id)
        {
            return "the value of id:" + id;
        }
        [Route("Display7/{name:Length(5)}")]
        public string Display7(string name)
        {
            return "Name of user is:" + name;
        }
        [Route("Display8/{name:Length(5,10)}")]
        public string Display8(string name)
        {
            return "Name of user is:" + name;
        }
        [Route("Display9/{name:minlength(7)}")]
        public string Display9(string name)
        {
            return "Name of user is:" + name;
        }
        [Route("Display10/{name:maxlength(10)}")]
        public string Display10(string name)
        {
            return "name of the user is:" + name;
        }
        [Route("Display11/{name:alpha}")]
        public string Display11(string name)
        {
            return "name of the user is:" + name;
        }
        [Route("Display12/{flag:bool}")]
        public string Display12(bool flag)
        {
            if (flag)
                return "Hello India";
            else
                return "Hello world";
        }
        [Route("Display13/{aadhar:regex(^\\d{{4}}-\\d{{4}}-\\d{{4}}$)}")]
        public string Display13(string aadhar)
        {
            return "addhar id if the user:" + aadhar;
        }
        [Route("Display14/{id}/{name}")]
        public string Display14(int id,string name)
        {
            return "id of the user:" + id + "name of the user:" + name;
        }
    }
}

