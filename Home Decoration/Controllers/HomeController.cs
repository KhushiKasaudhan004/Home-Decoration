using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Net;
using Home_Decoration.App_Code;
using Home_Decoration.Models;
namespace Home_Decoration.Controllers
{
    public class HomeController : Controller
    {
        HomeDBEntities DB = new HomeDBEntities();
        // GET: Home
        
        public ActionResult Index()
        {
            var n = DB.Notifications.OrderByDescending(x => x.Notification_dt).Take(5).ToList();
            List<Notification> nl = n;
            return View(n);
        }
        public ActionResult About()
        {
            return View();
        }

        [HttpGet]
        public ActionResult Client_Registration()
       {
           return View();
        }

       [HttpPost]
      public ActionResult Client_Registration(Client_Master cm)
        {
            string msg = "";
            //start :Captcha verification
            var myresp = Request.Form["g-recaptcha-response"];
             WebClient wc = new WebClient();
           String url="https://www.google.com/recaptcha/api/siteverify"+"?secret=6Lc8LbEhAAAAACU8ezPStIOf80acpc1ZGeaU1A16&response=" + myresp;
            string captchaResult = wc.DownloadString(url);
           int n = captchaResult.IndexOf("true");
            //End:captcha verification 
            if (n >= 0)
           {
                //Password Encrypttion start from here...
                Cryptography cg = new Cryptography();
                string Pass = Request["Pass"];
                string EncrPass = cg.EncryptMyData(Pass);

                //Adding part
                        cm.Reg_Dt = DateTime.Now;
                try
                {
                    //Adding record in reg table
                    DB.Client_Master.Add(cm);
                    Login lg = new Login();
                    lg.Userid = cm.EmailId;
                    lg.Pass = EncrPass;
                    lg.UserType = "CLIENT";
                    //adding record in login table
                    DB.Logins.Add(lg);
                    DB.SaveChanges();
                    msg = "Congraculations !! you are registered successfully.";
                }
                catch(Exception e)
                {
                    msg = "Sorry! due to some technical issue; we are unable to register.";
                }
                  
            } else
                msg = "Please use google recaptcha.";
           ViewBag.Result = msg;
            return View();
       }
       public ActionResult Decoration_Registration()
       {
            return View();
       }
        [HttpPost]
        public ActionResult Decoration_Registration(Decorater_Master dm)
        {
           string msg = "";
            //start :Captcha verification
           var myresp = Request.Form["g-recaptcha-response"];
            WebClient wc = new WebClient();
            String url = "https://www.google.com/recaptcha/api/siteverify" + "?secret=6Lc8LbEhAAAAACU8ezPStIOf80acpc1ZGeaU1A16&response=" + myresp;
            string captchaResult = wc.DownloadString(url);
            int n = captchaResult.IndexOf("true");
            //End:captcha verification 
            if (n >= 0)
            {
                //Password Encrypttion start from here...
                Cryptography cg = new Cryptography();
                string Pass = Request["Passs"];
                string EncrPass = cg.EncryptMyData(Pass);
                // To upload file
                HttpPostedFileBase file = Request.Files["ProfilePic"];
                if (file.ContentLength > 0)
                {
                    string fname = file.FileName;
                   // string FinalFileName = Path.GetRandomFileName() + "_" + fname;
                    string FileExt = fname.Substring(fname.LastIndexOf(".")).ToUpper();
                    string[] AllowedExt = new string[] { ".JPG", ".PNG", ".JPEG", ".JFIF" };
                    int x = Array.IndexOf(AllowedExt, FileExt);
                    if (x >= 0)
                    {
                        string FilePath = Server.MapPath("/content/DecoratorPics");
                        //if (Directory.Exists(FilePath) == false)
                        //{
                        //    Directory.CreateDirectory(FilePath);
                        //}
                        //file.SaveAs(FilePath + "/" + FinalFileName);
                        //dm.ProfilePic = FinalFileName;
                        dm.Reg_dt = DateTime.Now;
                        try
                        {
                            //Adding record in reg table
                            DB.Decorater_Master.Add(dm);
                            Login lg = new Login();
                            lg.Userid = dm.EmailId;
                            lg.Pass = EncrPass;
                            lg.UserType = "DECORATER";
                            //adding record in login table
                            DB.Logins.Add(lg);
                            DB.SaveChanges();
                            msg = "Congraculations !! you are registered successfully.";
                        }
                        catch
                        {
                            msg = "Sorry! due to some technical issue; we are unable to register.";
                        }
                    }
                    else
                        msg = "Please choose a valid image file for your photo.";
                }
                else
                    msg = "Please choose youe photo.";
            }
            else
                msg = "Please use google recaptcha.";
            ViewBag.Result = msg;
           return View();
        }
        public ActionResult NewDesigns ()
        {
            return View();
        }
        public ActionResult HomeDesign()
        {
            return View();
        }
        public ActionResult BlackHome()
        {
            return View();
        }
        public ActionResult RedHome()
        {
            return View();
        }
        public ActionResult WhiteHome()
        {
            return View();
        }
        public ActionResult PinkHome()
        {
            return View();
        }
        public ActionResult YellowHome()
        {
            return View();
        }
        public ActionResult Design_Category()
        {
            return View();
        }
        public ActionResult Bedroom_Design()
        {
            return View();
        }
        public ActionResult Hall_Design()
        {
            return View();
        }
        public ActionResult Garden_Design()
        {
            return View();
        }
        public ActionResult KidsRoom_Design()
        {
            return View();
        }
        public ActionResult House_Architecture()
        {
            return View();
        }
        public ActionResult Developers_page()
        {
            return View();
        }
        public ActionResult Contacts()

        {
            return View();
        }
        
        public ActionResult Decorator_Login()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Decorator_Login(Login lg)
        {
            string msg= "";
            Cryptography cg = new Cryptography();
            lg.Pass = cg.EncryptMyData(lg.Pass);
            Login lgDB = DB.Logins.Find(lg.Userid);
            if (lgDB != null)
            {
                if (lg.Pass == lgDB.Pass && lg.UserType == lgDB.UserType)
                {
                    if (lg.UserType == "DECORATER")
                    {
                       //creating session
                        Session["aid"] = lg.Userid;
                        return RedirectToAction("Welcome", "Admin");
                    }
                    else if (lg.UserType == "CLIENT") 
                    {
                        //creating session
                        Session["uid"] = lg.Userid;
                        return RedirectToAction("Welcome", "Client");
                    }
                }
                else
                    msg = "Invalied password or Usertype.Please try again.";
            }
            else
            {
                msg = "Invalid Userid .Please try again.";
            }
            ViewBag.Res = msg;
            return View();
        }
        [HttpPost]
        public ActionResult saveenquiry (string Name,string Email,string MobNo,string Message)
        {
            string msg = "";
            try
            {
                EnquiryTable eq = new EnquiryTable();
                eq.Name = Name;
                eq.EmailId = Email;
                eq.Message = Message;
                eq.MobileNo = MobNo;
                eq.Enq_dt = DateTime.Now;
                DB.EnquiryTables.Add(eq);
                DB.SaveChanges();
                msg = "SUCCESS";
            }
            catch(Exception e)
            {
                msg = "Fail";
            }
            return Json( msg,JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult sendOTP(string userid,string usertype)
       {
            
            Login lg = DB.Logins.SingleOrDefault(x => x.Userid == userid && x.UserType == usertype);
            string res = "";
            if (lg != null)
            {
                try
                {
                    EmailSender es = new EmailSender();
                    int otp = es.GenerateOTP();
                    es.SendMyEmail(userid, "OTP to recover pasword", "Hello,Someone tried to recover password of your" +otp+ "Please don,t share this OTP with anyone.");
                    ForgotPassword fp = new ForgotPassword();
                    fp.UserId = userid;
                    fp.code = otp;
                    fp.Date_Time = DateTime.Now;
                    fp.Isused = false;
                    DB.ForgotPasswords.Add(fp);
                    DB.SaveChanges();
                    res = "SUCCESS";
                }
                catch (Exception e)
                {
                    res = "FAIL";
                }
            }
            else
                res = "FAIL";
            return Json(res, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult verifyOTP(string userid, int otp)
        {
            string res = "";
           List< ForgotPassword >lst = DB.ForgotPasswords.Where(x => x.UserId == userid && x.code == otp && x.Isused == false).OrderByDescending(x => x.ForgotId).Take(1).ToList();
            if (lst.Count > 0)
                res = "SUCCESS";
            else
                res = "FAIL";
            return Json(res, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult changepass(string userid, string newpass, string confpass)
        {
            string res = "";
            try
            {
                Login lg = DB.Logins.Find(userid);
                Cryptography cg = new Cryptography();
                string epass = cg.EncryptMyData(newpass);
                lg.Pass = epass;
                List<ForgotPassword> lstfp = DB.ForgotPasswords.Where(x => x.UserId == userid).OrderByDescending(x => x.ForgotId).Take(1).ToList();
                ForgotPassword fp = lstfp[0];
                fp.Isused = true;
                DB.Entry(lg);
                DB.Entry(fp);
                DB.SaveChanges();
                res = "SUCCESS";
            }
            catch(Exception e)
            {
                res = "FAIL";
            }
            return Json(res, JsonRequestBehavior. AllowGet);
        }

    }
}