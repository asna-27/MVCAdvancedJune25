using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCAdvancedJune25.Models;

namespace MVCAdvancedJune25.Controllers
{
    public class DBInsertController : Controller
    {
        MVCNormalEntities dbobj = new MVCNormalEntities();
        // GET: DBInsert
        public ActionResult Insert_PageLoad()
        {//DropDownList
            List<stclass> stList = new List<stclass>
            {
                new stclass{sId=1,sName="Kerala" },
                new stclass{sId=2,sName="Karnataka"},
                new stclass{sId=3,sName="Thamilnadu"}

        };
            ViewBag.Selstates = new SelectList(stList, "sId","sName");//data passing to controller to view-act as session
            

           InsertCls user = new InsertCls();
            user.MyFavoriteQual = getQualificationData();
            return View(user);
        }

     

        public List<CheckBoxListHelper> getQualificationData()
        {
            List<CheckBoxListHelper> sts = new List<CheckBoxListHelper>()
            {
                new CheckBoxListHelper{ Value="SSLC",Text="SSLC",IsChecked=true},
                new CheckBoxListHelper{ Value="PLUSTWO",Text="PLUSTWO",IsChecked=false},
                new CheckBoxListHelper{ Value="BCA",Text="BCA",IsChecked=false},
                new CheckBoxListHelper{ Value="MCA",Text="MCA",IsChecked=false},
                new CheckBoxListHelper{ Value="B.TECH",Text="B.TECH",IsChecked=false},
            };
            return sts;
        }


        public ActionResult Insert_click(InsertCls clsobj, HttpPostedFileBase file, FormCollection form)
        {
            if (ModelState.IsValid)
            {
                if (file.ContentLength > 0)
                {
                    string fname = Path.GetFileName(file.FileName);
                    var s = Server.MapPath("~/PHS");
                    string pa = Path.Combine(s, fname);
                    file.SaveAs(pa);
                    var fullpath = Path.Combine("~\\PHS", fname);
                    clsobj.Photo = fullpath;//set
                }


                //DropDownList should paste in this function also otherwise after button click the data will lose
                List<stclass> stList = new List<stclass>
            {
                new stclass{sId=1,sName="Kerala" },
                new stclass{sId=2,sName="Karnataka"},
                new stclass{sId=3,sName="Thamilnadu"}

            };
                ViewBag.Selstates = new SelectList(stList, "sId", "sName");

                int selectedId = Convert.ToInt32(form["Selstates"]);//1
                stclass selectedItem = stList.FirstOrDefault(c => c.sId == selectedId);
                clsobj.sId = selectedItem.sId;//set
                clsobj.sName = selectedItem.sName;//set




                var quid = string.Join(",", clsobj.selectedQual);
                clsobj.Qual = quid;//set
                clsobj.MyFavoriteQual = getQualificationData();//get


                dbobj.sp_insert(clsobj.Name, clsobj.Age, clsobj.Address, clsobj.Email, clsobj.Photo, clsobj.Gender, clsobj.sName, clsobj.Qual, clsobj.Username, clsobj.pwd);
                clsobj.msg = "successfully inserted";
                return View("Insert_PageLoad", clsobj);
            }


            else
            {
                List<stclass> stList = new List<stclass>
            {
                new stclass{sId=1,sName="Kerala" },
                new stclass{sId=2,sName="Karnataka"},
                new stclass{sId=3,sName="Thamilnadu"}

        };
                ViewBag.Selstates = new SelectList(stList, "sId", "sName");
                clsobj.MyFavoriteQual = getQualificationData();
            }
            return View("Insert_PageLoad", clsobj);
           
        }
        
    }
}
