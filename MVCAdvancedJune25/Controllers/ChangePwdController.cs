using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCAdvancedJune25.Models;

namespace MVCAdvancedJune25.Controllers
{
    public class ChangePwdController : Controller

    {
        MVCNormalEntities dbobj = new MVCNormalEntities();
    
        // GET: ChangePwd
        public ActionResult pwd_Load()

        {
            var getdata = dbobj.sp_selectPwd(Session["uname"].ToString()).FirstOrDefault();

            return View(new ChangePwd
            {
                oldpassword = getdata
            }
            ); 
        }
        public ActionResult  pwd_click(ChangePwd obj)
        {
            if(ModelState.IsValid)
            {
                ObjectParameter op = new ObjectParameter("status", typeof(int));
                dbobj.sp_pwdchange(Session["uname"].ToString(), obj.oldpassword, obj.newpassword, op);//if textbox pacint to get old password no need to write obj.oldpassword
                int val = Convert.ToInt32(op.Value);
                if(val==1)
                {
                    obj.msg = "Password Changed";
                    return View("pwd_Load", obj);
                }
                else
                {
                    obj.msg = " Invalid Password ";
                    return View("pwd_Load", obj);
                }
            }
            return View("pwd_Load", obj);
        }
    }
}