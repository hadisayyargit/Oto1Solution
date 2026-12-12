using Microsoft.Maui;
using Microsoft.Maui.Controls;
using oto1.Models;
using oto1.Services;
//using Security;
using System.IO;
using System.Net.Http.Headers;
using System.Threading.Tasks;
//using Windows.Graphics.Imaging;

namespace oto1;

public partial class SignUp : ContentPage
{
    byte[] m_imageBytes;
    public Stream m_stream;

    public ServiceController MyServiceController { get; set; }

    public SignUp()
    {
        InitializeComponent();
        this.MyServiceController = new ServiceController();
    }

    private async void btnSignUp_Clicked(object sender, EventArgs e)
    {
        PersonModel person1 = new PersonModel();
        PersonModel newperson = new PersonModel();
        AppUserModel user1 = new AppUserModel();
        AppUserModel newuser = new AppUserModel();

        bool flagsuccessfull = false;

        activityIndicator.IsRunning = true;

        if (CheckValidation())
        {
            try
            {
                activityIndicator.IsRunning = false;
                ///ذخیره اطلاعات کاربر
                user1.UserId = txtUsername.Text;
                user1.Password = txtPassword.Text;
                user1.UserRole = (byte)GlobalClass.enumUserRole.userrole_postman;
                user1.IsActive = true;
                newuser = await this.MyServiceController.AddUser(user1);

                if (newuser.UserId == null)
                {
                    activityIndicator.IsRunning = false;
                    await DisplayAlert("خطا", "شناسه کاربری موجود است", "تایید");
                }

                else
                {
                    person1.FName = txtFName.Text;
                    person1.LName = txtLName.Text;
                    person1.UserId = txtUsername.Text;
                    person1.NationalCode = txtNationnalCode.Text;
                    person1.Mobilephone = txtMobile.Text;
                    person1.Email = txtEmail.Text;
                    /*
                    ///روش قدیم: ذخیره تصویر در جدول
                    if (m_imageBytes != null)
                    {
                        customer1.ThumbnailPhoto = m_imageBytes;
                    }
                    */

                    newperson = await this.MyServiceController.AddPerson(person1);

                    await Task.Delay(1000);


                    if (newperson != null)
                    {
                        if (m_imageBytes != null && m_imageBytes.Length > 0)
                        {

                            string filename = $"p{newperson.PersonId.ToString()}.png";

                            string resultUpload = await this.MyServiceController.UploadImageAsync(m_imageBytes, "person", filename);

                            if (resultUpload.StartsWith("Error") || resultUpload.StartsWith("Exception"))
                            {
                                await Shell.Current.DisplayAlert("خطا در آپلود", resultUpload, "OK");
                            }
                            else
                            {
                                string imagePathForDb = resultUpload;
                            }
                        }



                        flagsuccessfull = true;
                        await DisplayAlert("پیام", "تبریک: ثبت نامت انجام شد", "قبول");
                        //await DisplayAlert("", newLoc.Id.ToString(), "ok");

                        // UploadImage();
                        ((AppShell)App.Current.MainPage).SwitchtoTab("tabHome");

                        await Navigation.PopAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                activityIndicator.IsRunning = false;
                await DisplayAlert("خطا", ex.Message, "تایید");

            }



        }




        activityIndicator.IsRunning = false;
    }



    private bool CheckValidation()
    {
        if (txtFName.Text == "" || txtFName.Text == null)
        {
            DisplayAlert("هشدار", "نام رو وارد کن", "تایید");
            return false;
        }
        if (txtUsername.Text == "" || txtUsername.Text == null)
        {
            DisplayAlert("هشدار", "شناسه کاربری رو وارد کن", "تایید");
            return false;
        }
        if (txtPassword.Text == "" || txtPassword.Text == null)
        {
            DisplayAlert("هشدار", "گذرواژه رو وارد کن", "تایید");
            return false;
        }

        return true;
    }

    private void ClearForm()
    {
        txtFName.Text = "";
        txtLName.Text = "";
        txtUsername.Text = "";
        txtPassword.Text = "";
        txtEmail.Text = "";
        txtMobile.Text = "";
        txtNationnalCode.Text = "";
        imgUser.Source = "user5.png";
    }
    private async void btnSelectImage_Clicked(object sender, EventArgs e)
    {
        try
        {
            FileResult photo = await MediaPicker.PickPhotoAsync();
            if (photo != null)
            {
                using (var stream = await photo.OpenReadAsync())
                {
                    using (var memoryStream = new MemoryStream())
                    {
                        await stream.CopyToAsync(memoryStream);
                        m_imageBytes = memoryStream.ToArray();
                    }
                }

                await Task.Delay(200);
                if (m_imageBytes != null && m_imageBytes.Length > 0)
                {
                    imgUser.Source = ImageSource.FromStream(() => new MemoryStream(m_imageBytes));
                }
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("خطا", $"خطا در انتخاب عکس: {ex.Message}", "قبول");
        }

    }


}