using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class DataString
{
    public static string massegesData(int flag)
    {
        String msg = "";
        switch (flag)
        {
            case 0:
            msg = "نام کاربری یا رمز عبور اشتباه است";
                break;
            case 1:
            msg = "شما با موفقییت ثبت نام شده اید لطفا جهت تایید ایمیل خود وارد ایمیلتان شوید";
                break;
            case 2:
            msg = "ثبت نام انجام نشد. ایمیل شما تکراریست شما قبل عضو شده اید ";
                break;
            case 3:
            msg = "ایمیل شما تایید شد";
                break;
            case 4:
            msg = "متاسفانه ایمیل شما تایید نشد ";
                break;
            case 5:
            msg = "متاسفانه ایمیل برای شما ارسال نشده لطفا با پشتیبانی سایت در تماس باشید ";
                break;
            case 6:
            msg = "کاربر گرامی ب علت اشتباه کردن در زدن پسورد به مدت 30 ثانیه قفل شده اید. ";
                break;
            case 7:
            msg = "کاربر گرامی شما سه بار رمز خود را اشتباه زدین شما به مدت 1 دقیقه قفل شده اید. ";
                break;
            case 8:
            msg = "خطا در ثبت نام ، ثبت نام انجام نشد";
                break;
            case 9:
            msg = "شما در سایت ثبت نام نشده اید";
                break;
            case 10:
                msg = "آگهی شما ثبت شد بعد از تایید مدیر در لیست آگهی ها قرار میگیرد";
                break;
            case 11:
                msg = "متاسفانه آگهی شما ثبت نشد";
                break;
            default:
                break;
    }
        return msg;
    }
public static string AddMessege(int flag)
{
    string msg = "";
    switch (flag)
    {
        case 1:
            msg = "گروه ";
            break;
        case 2:
            msg = "دسته ";
            break;
        case 3:
            msg = "زیر دسته ";
            break;

        default:
            break;
    }
    return msg + "با موفقییت اضافه شد ";
}
public static string DeletMassege()
{
    return "با موفقییت حذف شد";
}
}
