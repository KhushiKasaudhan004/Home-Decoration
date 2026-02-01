using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Home_Decoration.Models;
using System.IO;
using Home_Decoration.App_Code;
namespace Home_Decoration.Controllers
{
    public class ClientController : Controller
    {
        // GET: Client
        HomeDBEntities DB = new HomeDBEntities();
        bool IsValidUser()
        {
            if (Session["uid"] != null)
            {

                return true;
            }

            else
                return false;
        }

        public ActionResult Welcome()
        {
            if (IsValidUser() == false)
                return RedirectToAction("Decorator_Login", "Home");
            return View();
        }
        [HttpGet]
        public ActionResult FindDesigner()
        {
            if (IsValidUser() == false)
                return RedirectToAction("Decorator_Login", "Home");
            List<Decorater_Master> dml = DB.Decorater_Master.OrderBy(x => x.Reg_dt).ToList();
            return View(dml);
        }
        [HttpPost]
        public ActionResult FindDesigner(string search)
        {
            if (IsValidUser() == false)
                return RedirectToAction("Decorator_Login", "Home");
            List<Decorater_Master> dml = DB.Decorater_Master.Where(x=>x.Name==search || x.ExpertiesArea==search).OrderBy(x => x.Reg_dt).ToList();
            return View(dml);
        }
        public ActionResult TopDesigns()
        {
            if (IsValidUser() == false)
                return RedirectToAction("Decorator_Login", "Home");
            List<Design_Master> dml = DB.Design_Master.OrderBy(x => x.Upload_dt).ToList();
            return View(dml);
        }
        public ActionResult MyDesigners()
        {
            if (IsValidUser() == false)
                return RedirectToAction("Decorator_Login", "Home");
            string uid = Session["uid"].ToString();
            List<Design_Master> lst = DB.Design_Master.Where(x => x.ForClient ==uid).ToList();

            return View(lst);
        }
        [HttpGet]
        public ActionResult MyProfile()
        {
            if (IsValidUser() == false)
                return RedirectToAction("Decorator_Login", "Home");
            //Load profile of current user from database.
            Client_Master cm = DB.Client_Master.Find(Session["uid"].ToString());

            return View(cm);
        }
        [HttpPost]
        public ActionResult MyProfile(Client_Master cm)
        {
            if (IsValidUser() == false)
                return RedirectToAction("Decorator_Login", "Home");
            string msg = "";
            bool status = true;
            //Load profile of current user from database.
            Client_Master cmn = DB.Client_Master.Find(Session["uid"].ToString());
            if (status == true)
            {
                try
                {
                    //to save data in database
                    cmn.Name = cmn.Name;
                    cmn.Gender = cmn.Gender;
                    cmn.MobileNo = cmn.MobileNo;
                    cmn.EmailId = cmn.EmailId;
                    cmn.Requirement = cmn.Requirement;
                    cmn.SiteAddress = cmn.SiteAddress;
                    cmn.NeedDesignFor = cmn.NeedDesignFor;
                    cmn.Reg_Dt = cmn.Reg_Dt;
                    cmn.EmailId = Session["uid"].ToString();
                    DB.Entry(cmn);
                    DB.SaveChanges();
                    msg = "Your profile updated successfully.";
                }
                catch (Exception e)
                {
                    msg = "Sorry! unable to update your profile.";
                }

            }
            ViewBag.Message = msg;
            Client_Master cmDB = DB.Client_Master.Find(Session["uid"].ToString());
            return View(cmDB);
        }


        public ActionResult ChangePassword()
        {
            if (IsValidUser() == false)
                return RedirectToAction("Decorator_Login", "Home");
            return View();
        }
        [HttpPost]
        public ActionResult ChangePassword(string CurPass, string NewPass, string ConfPass)
        {
            if (IsValidUser() == false)
                return RedirectToAction("Decorator_Login", "Home");
            string msg = "";
            try
            {
                Login lg = DB.Logins.Find(Session["uid"].ToString());
                Cryptography cg = new Cryptography();
                string epass = cg.EncryptMyData(CurPass);
                if (lg.Pass == epass)
                {
                    if (NewPass == ConfPass)
                    {
                        string encrPass = cg.EncryptMyData(NewPass);
                        lg.Pass = encrPass;
                        DB.Entry(lg);
                        DB.SaveChanges();
                        msg = "Your password updated successfully.";
                    }
                    else
                    {
                        msg = "New Password and Confirm Password must be same.";
                    }
                }
                else
                {
                    msg = "Invalid Current password,Please try again.";
                }
            }
            catch (Exception ex)
            {
                msg = "Sorry!unable to upload your password.";
            }
            ViewBag.Result = msg;
            return View();
        }
        public ActionResult Logout()
        {
            Session.Abandon();
            Session.Clear();
            return RedirectToAction("Decorator_Login", "Home");
        }
        public ActionResult UploadFile()
        {
            if (IsValidUser() == false)
                return RedirectToAction("Decoration_Login", "Home");
            return View();
        }
        [HttpPost]
        public ActionResult UploadFile(Upload up)
        {
            if (IsValidUser() == false)
                return RedirectToAction("Client_Registration", "Client");
            HttpPostedFileBase File = Request.Files["upfile"];
            string msg = "";
            if (File.ContentLength > 0)
            {
                string fname = File.FileName;
                string ext = fname.Substring(fname.LastIndexOf('.'));
                string FinalName = Path.GetRandomFileName() + "-" + fname;
                string FolderPath = Server.MapPath("/Content/UserUploaded");
                if (Directory.Exists(FolderPath) == false)
                {
                    Directory.CreateDirectory(FolderPath);

                }
                File.SaveAs(FolderPath + "/" + FinalName);
                //database start
                try
                {
                    up.FileName = FinalName;
                    up.UploadedBy = Session["uid"].ToString();
                    up.Uploaded_On = DateTime.Now;
                    DB.Uploads.Add(up);
                    DB.SaveChanges();
                    msg = "Your file uploaded succefully.";
                }
                catch (Exception ex)
                {
                    msg = "Sorry! unable to uploade your file.";
                }
            }
            else
                msg = "Please choose a file to upload.";
            ViewBag.Result = msg;
            return View();
        }
        public ActionResult Feedback()
        {
            if (IsValidUser() == false)
                return RedirectToAction("Decoration_Login", "Home");
            return View();
        }
        [HttpPost]
        public ActionResult Feedback(Feedback fb)
        {
            if (IsValidUser() == false)
                return RedirectToAction("Decoration_Login", "Home");
            try
            {
                fb.UserId = Session["uid"].ToString();
                fb.Feedback_DT = DateTime.Now;
                DB.Feedbacks.Add(fb);
                DB.SaveChanges();
                ViewBag.Result = "Thanks for your valuable feedback.";
            }
            catch (Exception ex)
            {
                ViewBag.Result = "Sorry!We are unable to save your Feedback. ";
            }
            return View();
        }
       
    }
}  


