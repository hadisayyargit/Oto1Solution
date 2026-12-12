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
        VendorModel vendor1 = new VendorModel();
        VendorModel newvendor = new VendorModel();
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
                user1.UserRole = (byte)GlobalClass.enumUserRole.userrole_vendor;
                user1.IsActive = true;
                newuser = await this.MyServiceController.AddUser(user1);

                if (newuser.UserId == null)
                {
                    activityIndicator.IsRunning = false;
                    await DisplayAlert("خطا", "شناسه کاربری موجود است", "تایید");
                }

                else
                {
                    vendor1.PName = txtFName.Text;
                    vendor1.UserId = txtUsername.Text;
                    vendor1.Telephone = txtPhone.Text;
                    vendor1.Mobilephone = txtMobile.Text;
       

                    newvendor = await this.MyServiceController.AddVendor(vendor1);

                    await Task.Delay(1000);


                    if (newvendor != null)
                    {
                        if (m_imageBytes != null && m_imageBytes.Length > 0)
                        {

                            string filename = $"v{newvendor.VendorId.ToString()}.png";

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
        txtPhone.Text = "";
        txtMobile.Text = "";
        txtUsername.Text = "";
        txtPassword.Text = "";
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