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
    public class AdminController : Controller
    {
        // GET: Admin
        HomeDBEntities db = new HomeDBEntities();
        bool IsValidUser()
        {
            if (Session["aid"] != null)
            {
                DisplayUserPicAndName();
                return true;
            }

            else
                return false;
        }
        void DisplayUserPicAndName()
        {
            string uid = Session["aid"].ToString();
            Decorater_Master dm = db.Decorater_Master.Find(uid);
            ViewBag.Name = "Hi," + dm.Name;

            ViewBag.Pic = dm.ProfilePic;
        }
        public ActionResult Welcome()
        {
            if (IsValidUser() == false)
                return RedirectToAction("Decorator_Login", "Home");
            return View();
        }
        [HttpGet]
        public ActionResult PostDesigns()
        {
            if (IsValidUser() == false)
                return RedirectToAction("Decorator_Login", "Home");
            List<Client_Master> lstcm = db.Client_Master.ToList();
            return View(lstcm);
        }
        [HttpPost]
        public ActionResult PostDesigns(Design_Master dm)
        {
            if (IsValidUser() == false)
                return RedirectToAction("Decorator_Login", "Home");
            string msg = "";
            HttpPostedFileBase file = Request.Files["dfile"];
            if (file.ContentLength > 0)
            {
                string fname = file.FileName;
                string FinalFileName = Path.GetRandomFileName() + "_" + fname;
                string FilePath = Server.MapPath("/content/DesignFiles");
                if (Directory.Exists(FilePath) == false)
                {
                    Directory.CreateDirectory(FilePath);
                }
                file.SaveAs(FilePath + "/" + FinalFileName);
                dm.FileName = FinalFileName;
                dm.Upload_dt = DateTime.Now;
                dm.UploadedBy = Session["aid"].ToString();
                db.Design_Master.Add(dm);
                db.SaveChanges();
                msg = "your design uploadaed successfully.";
            }
            else
                msg = "Please choose a file of design.";
            ViewBag.Result = msg;
                List<Client_Master> lstcm = db.Client_Master.ToList();
            return View(lstcm);
        }
        public ActionResult MyClients()
        {
            if (IsValidUser() == false)
                return RedirectToAction("Decorator_Login", "Home");
            List<Client_Master> cml = db.Client_Master.OrderBy(x => x.Reg_Dt).ToList();
            return View(cml);
        }
        public ActionResult MyDesign()
        {
            if (IsValidUser() == false)
                return RedirectToAction("Decorator_Login", "Home");
            string uid = Session["aid"].ToString();
            List<Design_Master> dml = db.Design_Master.Where(x => x.UploadedBy == uid).OrderBy(x => x.Upload_dt).ToList();
            return View(dml);
        }
        public ActionResult DesignRequest()
        {
            if (IsValidUser() == false)
                return RedirectToAction("Decorator_Login", "Home");
            List<Upload> dml = db.Uploads.OrderBy(x => x.Uploaded_On).ToList();
            return View(dml);
        }
        public ActionResult Feedback()
        {
            if (IsValidUser() == false)
                return RedirectToAction("Decorator_Login", "Home");
            var fb = db.Feedbacks.OrderBy(x => x.Feedback_DT).ToList();
            List<Feedback> fbl = fb;
            return View(fbl);
        }
        [HttpGet]
        public ActionResult MyProfile()
        {
            if (IsValidUser() == false)
                return RedirectToAction("Decorator_Login", "Home");
            //Load profile of current user from database.
            Decorater_Master dm = db.Decorater_Master.Find(Session["aid"].ToString());
            return View(dm);
        }
        [HttpPost]
        public ActionResult MyProfile(Decorater_Master dm)
        {
            if (IsValidUser() == false)
                return RedirectToAction("Decoration_Login", "Home");
            string msg = "";
            bool status = true;
            Decorater_Master dmn = db.Decorater_Master.Find(Session["aid"].ToString());
            // To upload file
            HttpPostedFileBase file = Request.Files["ProfilePic"];
            if (file.ContentLength > 0)
            {
                string fname = file.FileName;
                string FinalFileName = Path.GetRandomFileName() + "_" + fname;
                string FileExt = fname.Substring(fname.LastIndexOf(".")).ToUpper();
                string[] AllowedExt = new string[] { ".JPG", ".PNG", ".JPEG", ".JFIF" };
                int x = Array.IndexOf(AllowedExt, FileExt);
                if (x >= 0)
                {
                    string FilePath = Server.MapPath("/content/DecoratorPics");
                    if (Directory.Exists(FilePath) == false)
                    {
                        Directory.CreateDirectory(FilePath);
                    }
                    file.SaveAs(FilePath + "/" + FinalFileName);
                    dmn.ProfilePic = FinalFileName;
                }
                else
                {
                    status = false;
                    msg = "Please choose a valid image file for your photo.";
                }
            }
            if (status == true)
            {
                try
                {
                    //to save data in database
                    dmn.Name = dmn.Name;
                    dmn.Gender = dmn.Gender;
                    dmn.MobileNo = dmn.MobileNo;
                    dmn.ExpertiesArea = dmn.ExpertiesArea;
                    dmn.YearOfExperience = dmn.YearOfExperience;
                    dmn.Description = dmn.Description;
                    dmn.EmailId = Session["aid"].ToString();
                    db.Entry(dmn);
                    db.SaveChanges();
                    msg = "Your profile updated successfully.";
                }
                catch (Exception e)
                {
                    msg = "Sorry! unable to update your profile.";
                }

            }
            ViewBag.Message = msg;
            Decorater_Master dmDB = db.Decorater_Master.Find(Session["aid"].ToString());
            return View(dmDB);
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
                Login lg = db.Logins.Find(Session["aid"].ToString());
                Cryptography cg = new Cryptography();
                string epass = cg.EncryptMyData(CurPass);
                if (lg.Pass == epass)
                {
                    if (NewPass == ConfPass)
                    {
                        string encrPass = cg.EncryptMyData(NewPass);
                        lg.Pass = encrPass;
                        db.Entry(lg);
                        db.SaveChanges();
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
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Decorator_Login", "Home");
        }
        public ActionResult AddNotification()
        {
            if (IsValidUser() == false)
                return RedirectToAction("Decorator_Login", "Home");
            return View();
        }
        [HttpPost]
        public ActionResult AddNotification(Notification n)
        {
            if (IsValidUser() == false)
                return RedirectToAction("Decorator_Login", "Home");
            string msg = "";
            try {
                n.Notification_dt = DateTime.Now;
                db.Notifications.Add(n);
                db.SaveChanges();
                ViewBag.Result = "Notification saved succfully.";
            }
            catch(Exception e)
            {
                ViewBag.Result = "Sorry! Due to some technical issue for notification .";
            }
           
            return View();
        }
        public ActionResult ManageAlert()
        {
            var n = db.Notifications.OrderBy(x => x.Notification_dt).ToList();
            List<Notification> nl = n;
            return View(nl);
        }
        public ActionResult UpdateNotification(int id)
        {
            var n = db.Notifications.Find(id);
            Notification ni = n;
            return View(ni);
        }
        [HttpPost]
        public ActionResult UpdateNotification(Notification n)
        {
            if (IsValidUser() == false)
                return RedirectToAction("Decorator_Login", "Home");
            try
            {
                var on = db.Notifications.Find(n.NotificationId);
                on.Message = n.Message;
                db.Entry(on);
                db.SaveChanges();
                ViewBag.Result = "Notification updated succefully.";
            }
            catch(Exception e)
            {
                ViewBag.Result = "Sorry! Due to some technical issue Notification miss not updated.";
            }
            Notification nt = n;
            return View(nt);
        }
        public ActionResult DeleteNotification(int id)
        {
            try
            {
                if (IsValidUser() == false)
                    return RedirectToAction("Decorator_Login", "Home");
                var n = db.Notifications.Find(id);
                db.Notifications.Remove(n);
                db.SaveChanges();
                ViewBag.Result = "Notification updated succefully.";
            }
            catch {
                ViewBag.Result = "Sorry! Due to some technical issue Notification miss not updated.";
            }
            return RedirectToAction("ManageAlert");
        }

        public ActionResult EnquiryManagement()
        {
            if (IsValidUser() == false)
                return RedirectToAction("Decorator_Login", "Home");
            var em = db.EnquiryTables.OrderBy(x => x.Enq_dt).ToList();
            List<EnquiryTable> eml = em;
            return View(eml);
        }
        public ActionResult ComposeOnEmail()
        {
            if (IsValidUser() == false)
                return RedirectToAction("Decorator_Login", "Home");
            return View();
        }
        [HttpPost]
        public ActionResult ComposeOnEmail(string SendTo,string Subject,string Message)
        {
            if (IsValidUser() == false)
                return RedirectToAction("Decorator_Login", "Home");
            EmailSender es = new EmailSender();
            bool b = es.SendMyEmail(SendTo, Subject, Message);
            if (b == true)
                ViewBag.Message = "Email sent successfully.";
            else
                ViewBag.Message = "Sorry! unable to send email.";
            return View();
        }
       
    }
}