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
        CustomerModel customer1 = new CustomerModel();
        CustomerModel newcustomer = new CustomerModel();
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
                user1.UserRole = (byte)GlobalClass.enumUserRole.userrole_customer;
                user1.IsActive = true;
                newuser = await this.MyServiceController.AddUser(user1);

                if (newuser.UserId == null)
                {
                    activityIndicator.IsRunning = false;
                    await DisplayAlert("خطا","شناسه کاربری موجود است", "تایید");
                }

                else
                {
                    ///ذخیره اطلاعات مشتری
                    customer1.FName = txtFName.Text;
                    customer1.LName = txtLName.Text;
                    customer1.UserId = txtUsername.Text;
                    customer1.NationalCode=txtNationnalCode.Text;
                    customer1.Mobilephone=txtMobile.Text;
                    /*
                    ///روش قدیم: ذخیره تصویر در جدول
                    if (m_imageBytes != null)
                    {
                        customer1.ThumbnailPhoto = m_imageBytes;
                    }
                    */

                    newcustomer = await this.MyServiceController.AddCustomer(customer1);

                    await Task.Delay(1000);


                    if (newcustomer != null)
                    {
                        if (m_imageBytes != null && m_imageBytes.Length > 0)
                        {

                            string filename = $"c{newcustomer.CustomerId.ToString()}.png";

                            string resultUpload = await this.MyServiceController.UploadImageAsync(m_imageBytes, "customer", filename);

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
            DisplayAlert("هشدار", "نام مشتری رو وارد کن", "تایید");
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


    private async Task<bool> UploadImage()
    {

        bool resultUpload = false;

        if (m_imageBytes != null)
        {
            using (var memoryStream = new MemoryStream())
            {

                memoryStream.WriteAsync(m_imageBytes, 0, m_imageBytes.Length);

                //await m_stream.CopyToAsync(memoryStream);

                memoryStream.Position = 0;

                string imageURL = "https://khordadnet.ir/mysites/oto1/assets/customer/";
                //imageURL = "https://example.com/upload/";
                //imageURL = "https://upload.wikimedia.org/wikipedia/commons/thumb/f/fc/";

                //resultUpload = await this.MyServiceController.UploadImageAsync(memoryStream, imageURL);




                using (var client = new HttpClient())
                {
                    var content = new MultipartFormDataContent();
                    var streamContent = new StreamContent(memoryStream);
                    streamContent.Headers.ContentType = new MediaTypeHeaderValue("image/png");
                    content.Add(streamContent, "file", "cst2.png");

                    try
                    {
                        var response = await client.PostAsync(imageURL, content);
                        response.EnsureSuccessStatusCode();

                        if (response.IsSuccessStatusCode)
                        {
                            resultUpload = true;
                        }
                        else
                        {
                            resultUpload = false;
                        }
                    }
                    catch (Exception ex)
                    {
                        resultUpload = true;
                    }
                }


            }

        }
        return true;
    }

    private void streamtobytes()
    {

        //// تبدیل عکس به بایت
        using (var memoryStream = new MemoryStream())
        {
            m_stream.CopyToAsync(memoryStream);
            m_imageBytes = memoryStream.ToArray();
        }

    }
}