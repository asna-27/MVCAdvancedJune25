using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCAdvancedJune25.Models;

namespace MVCAdvancedJune25.Controllers
{
    public class LoginDBController : Controller
    {
        MVCNormalEntities dbobj=new MVCNormalEntities();
        // GET: LoginDB
        public ActionResult Login_PageLoad()
        {
            return View();
        }

        public ActionResult Login_Click(LoginCls objcls)
        {

            if(ModelState.IsValid)
            {
                ObjectParameter op = new ObjectParameter("status", typeof(int));
                dbobj.sp_login(objcls.Uname, objcls.Password, op);
                int val = Convert.ToInt32(op.Value);
                if(val==1)
                {
                    Session["uname"] = objcls.Uname;
                    return RedirectToAction("Home");
                }
                else
                {
                    ModelState.Clear();
                    objcls.msg="Invalid login";
                    return View("Login_PageLoad", objcls);
                }
            }
            return View("Login_PageLoad", objcls);
        }
        public ActionResult Home()
        {
            return View();
        }
    }
}