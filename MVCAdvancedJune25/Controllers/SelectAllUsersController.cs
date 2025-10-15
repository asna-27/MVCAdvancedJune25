using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCAdvancedJune25.Models;

namespace MVCAdvancedJune25.Controllers
{
    public class SelectAllUsersController : Controller
    {
        MVCNormalEntities dbobj = new MVCNormalEntities();
        // GET: SelectAllUsers
        public ActionResult DisplayAll_SP_Load()
        {
            var data = dbobj.sp_SelectAll().ToList();
            ViewBag.userdetails = data;
            return View();
        }
    }
}