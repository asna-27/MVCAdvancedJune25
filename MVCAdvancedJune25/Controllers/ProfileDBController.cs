using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCAdvancedJune25.Models;

namespace MVCAdvancedJune25.Controllers
{

    public class ProfileDBController : Controller
    {
        MVCNormalEntities dbobj = new MVCNormalEntities();
        // GET: ProfileDB
        public ActionResult Profile_Load()
        {
            var getData = dbobj.sp_profile(Session["uname"].ToString()).FirstOrDefault();
            return View(new ProfileCls
            {
                name = getData.Name,
                age = getData.Age,
                address = getData.Address,
                email = getData.Email,
                photo = getData.Photo
            });
        }
        public ActionResult Profile_Update(ProfileCls obj)
        {
            dbobj.sp_profile_Update(Session["uname"].ToString(), obj.age, obj.address);
            var getdata = dbobj.sp_profile(Session["uname"].ToString()).FirstOrDefault();

            return View("Profile_Load", new ProfileCls
            {
                name = getdata.Name,
                age = getdata.Age,
                address = getdata.Address,
                email = getdata.Email,
                photo = getdata.Photo,
                msg="Updated"
            });
        }
    }
}