using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVCAdvancedJune25.Models
{
    public class ChangePwd
    {
        public string oldpassword { set; get; }
        [Required(ErrorMessage="Enter the password")]
        public string newpassword { set; get; }
        [Compare("newpassword",ErrorMessage="Password Missmatch")]
        public string confirmpassword { set; get; }
        public string msg { set; get; }
    }
}