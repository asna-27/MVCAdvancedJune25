using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVCAdvancedJune25.Models
{


    public class stclass//dropdown-subclass or helper class
    {
        public int sId { get; set; }
        public string sName { get; set; }
    }
    public class CheckBoxListHelper//Checkbox-subclass or helper class
    {
        public string Value{get;set;}
        public string Text { get; set; }
        public bool IsChecked { get; set; }
    }
    public class InsertCls//dataTransferObject class-value transfer to view

    {
        public int sId { get; set; }
        public string sName { get; set; }
        public List<CheckBoxListHelper> MyFavoriteQual { get; set; }
        public string[] selectedQual { get; set; }

        [Required(ErrorMessage="Enter the name")]
        public string Name { get; set; }
        [Range(18,50,ErrorMessage="Enter the age")]
        public int Age {  get; set; }
        [Required(ErrorMessage = "Enter the Address")]
        public string Address {  get; set; }
        [EmailAddress(ErrorMessage = "Enter valid email id")]
        public string Email {  get; set; }
        public string Photo {  get; set; }
        public string Gender {  get; set; }
        public string Qual {  get; set; }
        public string Username {  get; set; }
        public string pwd {  get; set; }
        [Compare("pwd",ErrorMessage="Password mismatch")]
        public string CPassword { get; set; }
        public string msg { get; set; }

    }
}