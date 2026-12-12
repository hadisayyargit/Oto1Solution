using Auto1API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.Operations;
using Microsoft.EntityFrameworkCore;
//using Microsoft.IdentityModel.Tokens;
using oto1API.Models;
using System.Drawing.Printing;



namespace Auto1API.Controllers
{    
    [ApiController]
    [Route("[controller]/[action]")]
    public class Auto1Controller : ControllerBase
    {
        public Auto1Context Auto1Context { get; set; }
        public Auto1Controller(Auto1Context _auto1context)
        {
            this.Auto1Context = _auto1context;


        }

        [HttpGet]
        public string sayhello()
        {
            string s = "Hi1";

            return s;
        }

        // GET: <Auto1Controller>
        [HttpGet(Name = "GetAllCustomers")]
        public IEnumerable<CustomerModel> GetAllCustomers()
        {
            return this.Auto1Context.Customer.ToList();
        }


        [HttpGet(Name = "AuthenticateUser")]
        public AppUserModel AuthenticateUser(string userid, string password)
        {
            try
            {
                return this.Auto1Context.AppUser.Where(p => p.UserId == userid && p.Password == password).First();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        [HttpGet(Name = "GetCustomerByUserId")]
        public CustomerModel GetCustomerByUserId(string userid)
        {
            // myCup = db.Cup.Where(c => c.IsDefaultCup == true).FirstOrDefault();
            try
            {
                return this.Auto1Context.Customer.Where(p => p.UserId == userid ).First();
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        
        [HttpGet(Name = "GetVendorByUserId")]
        public VendorModel GetVendorByUserId(string userid)
        {
            try
            {
                return this.Auto1Context.Vendor.Where(p => p.UserId == userid).First();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        [HttpGet(Name = "GetPersonByUserId")]
        public PersonModel GetPersonByUserId(string userid)
        {
            try
            {
                return this.Auto1Context.Person.Where(p => p.UserId == userid).First();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        [HttpGet(Name = "GetAllCars")]
        public IEnumerable<CarModel> GetAllCars()
        {
           
            return this.Auto1Context.Car.ToList();
        }

        [HttpGet(Name = "GetAllCarsView")]
        public IEnumerable<CarModel> GetAllCarsView()
        {
            //get selected columns
            var ss = this.Auto1Context.Car.Select(s => new CarModel
            {
                CarId = s.CarId,
                PName = s.PName,
            }).ToList();

            return ss;
        }

        [HttpGet("{customerid}")]
        public IEnumerable<Customer_CarModel> GetMyCars(long customerid)
        {
            List<Customer_CarModel> mycars = new List<Customer_CarModel>();


            mycars = (from m in this.Auto1Context.Customer_Car
                      join t1 in this.Auto1Context.Customer on m.CustomerId equals t1.CustomerId into g1
                      from mt1 in g1.DefaultIfEmpty()
                      join t2 in this.Auto1Context.Car on m.CarId equals t2.CarId into g2
                      from mt2 in g2.DefaultIfEmpty()
                      select new Customer_CarModel
                      {
                          CustomerId = m.CustomerId
                          ,
                          CarId = m.CarId
                          ,
                          PName = mt2.PName
                          ,
                          Plaque = m.Plaque
                          ,  ThumbnailPhotoFile = mt2.ThumbnailPhotoFile
                          ,IsDefault=m.IsDefault

                      }).Where(m => m.CustomerId == customerid).ToList();


            /*
            mycars=myCmsList.Join(db.AppUser, c => c.AuthorId, a => a.UserId, (c, a) => new CmsView { CmsId = c.CmsId, CupId = c.CupId, Title = c.Title, Body = c.Body, AuthorId = c.AuthorId, IsActive = c.IsActive, IsChat = c.IsChat, IsSlider = c.IsSlider, ReadStatus = c.ReadStatus, ParentCmsId = c.ParentCmsId, IsHotNews = c.IsHotNews, PublishDate = c.PublishDate, PictureFile = c.PictureFile, AuthorDs = a.UserDs, AuthorThumbnail = a.ThumbnailPhoto }).ToList();

            myPredictionList = db.Database.SqlQuery<PredictionView>("spGetPrediction @cupid = {0}, @matchstate=0", new object[] { ((Cup)Session[GlobalModule.m_CurrentCup]).CupId }).OrderBy(m => m.MatchTime).OrderBy(m => m.MatchTime).ToList();
                           

            */

            return mycars;
        }

        /////////////////////////////////////////////////////////////////////

        /// <Product>


        [HttpGet(Name = "GetAllParts")]
        public IEnumerable<PartModel> GetAllParts()
        {

            return this.Auto1Context.Part.ToList();
        }

        [HttpGet(Name = "GetPart")]
        public IEnumerable<PartCarVendorModel> GetPart(int partid = -1, int manufacturerid = -1,  int vendorid = -1
            , int partlevel1id = -1, int partlevel2id = -1, int partlevel3id = -1, string partname = "", string partcode = ""
            , string viscosity = "", string performancelevel = ""   , int batteryamperage = -1, int batteryvoltage = -1, int tireyear = -1, string tireringsize = "", string tirewheels = "", string partcolor = "", string partattribute = "",int cityid=-1, int pagenumber  = 1 , int pagesize  = 10)
        {
            System.FormattableString s3 = $"sp_GetPart @partid ={partid}, @manufacturerid={manufacturerid},@cityid={cityid} ,@vendorid={vendorid} ,@partlevel1id={partlevel1id} ,@partlevel2id={partlevel2id} ,@partlevel3id={partlevel3id} ,@partname={partname} ,@partcode={partcode} , @viscosity={viscosity},@performancelevel={performancelevel}  ,@batteryamperage={batteryamperage} ,@batteryvoltage={batteryvoltage} ,@tireyear={tireyear} ,@tireringsize={tireringsize} ,@tirewheels={tirewheels} ,@partcolor={partcolor} ,@partattribute={partattribute},@pagenumber={pagenumber},@pagesize={pagesize}";


            List<PartCarVendorModel> res = this.Auto1Context.Set<PartCarVendorModel>().FromSql(s3).ToList();

            ///doesnt work
            //return this.Auto1Context.Database.SqlQuery<ProductCarVendorModel>(s3).OrderBy(m => m.PartId).OrderBy(m => m.CarId).ToList();

            return res;

        }


        [HttpGet(Name = "GetVendor_Part")]
        public IEnumerable<PartVendorViewModel> GetVendor_Part(int vendorid = -1, int pagenumber=1, int pagesize=10)
        {


            System.FormattableString s3 = $@" SELECT vp.Id, vp.PartId, vp.VendorId, vp.PriceAmount, vp.DiscountPercent, vp.Existance, p.PName 
                    FROM Vendor_Part vp 
                    INNER JOIN Part p ON p.PartId = vp.PartId 
                    WHERE vp.VendorId = {vendorid}
                    ORDER BY vp.Id 
                    OFFSET ({pagenumber} - 1) * {pagesize} ROWS 
                    FETCH NEXT 10 ROWS ONLY";

            /*
             *  Emoji / Icon Font 
             *  winkey + : 
            🫆
            😁 
            🛒🔔🔑🗝️🔒⚙️🪪🚗🚗🚗⛽⛽⛔❌✔️🔜🔚
            */

            List<PartVendorViewModel> res = new List<PartVendorViewModel>();

            try
            {
                res = this.Auto1Context.Set<PartVendorViewModel>().FromSql(s3).ToList();
            }
            catch (Exception ex)
            {

            }

            return res;
        }

        /////////////////////////////////////////////////////////////////////


        [HttpGet(Name = "GetAllLocationAddresses")]
        public IEnumerable<LocationAddressModel> GetAllLocationAddresses(Int64 customerid, int vendorid, int personid)
        {
            
            if (customerid!=-1)
            {
                return this.Auto1Context.LocationAddress.Where(a=>a.CustomerId==customerid).ToList();

            }
            else if (vendorid != -1)
            {
                return this.Auto1Context.LocationAddress.Where(a => a.VendorId == vendorid).ToList();
            }
            else 
            {
                return this.Auto1Context.LocationAddress.Where(a => a.PersonId == personid).ToList();
            }
        }

        [HttpGet("{id}")]
        public LocationAddressModel GetLocationAddress(long id)
        {            
            
            return this.Auto1Context.LocationAddress.Where(p => p.LocationAddressId == id).First();
        }

        // POST api/<Auto1Controller>
        [HttpPost]
        public void AddLocationAddress([FromBody] LocationAddressModel newlocation)
        {
            this.Auto1Context.LocationAddress.Add(newlocation);
            this.Auto1Context.SaveChanges();
        }

        
        // PUT api/<Auto1Controller>/5
        [HttpPut("{id}")]
        public void UpdateLocationAddress([FromBody] LocationAddressModel newlocation)
        {
            LocationAddressModel mylocation=this.GetLocationAddress(newlocation.LocationAddressId);
            if (mylocation!=null)
            {
                mylocation.PName=newlocation.PName;
                mylocation.Address = newlocation.Address;
                mylocation.VendorId=newlocation.VendorId;
                mylocation.CustomerId=newlocation.CustomerId;
                mylocation.Latitude=newlocation.Latitude;
                mylocation.Longitude=newlocation.Longitude;
                mylocation.CityId=newlocation.CityId;

                this.Auto1Context.LocationAddress.Entry(mylocation).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                this.Auto1Context.SaveChanges();
            }
        }


        /// <summary>
        /// 
        /// </summary>
        ///
        [HttpPut("{locationaddressid}")]
        public async Task<IActionResult> SetCurrentAddress(long locationaddressid)
        {
            try
            {
                var mylocation = await Auto1Context.LocationAddress
                    .FirstOrDefaultAsync(a => a.LocationAddressId == locationaddressid);
                if (mylocation == null)
                    return NotFound();

                var query = Auto1Context.LocationAddress.AsQueryable();
                if (mylocation.CustomerId != null)
                    query = query.Where(a => a.CustomerId == mylocation.CustomerId);
                if (mylocation.VendorId != null)
                    query = query.Where(a => a.VendorId == mylocation.VendorId);
                if (mylocation.PersonId != null)
                    query = query.Where(a => a.PersonId == mylocation.PersonId);
                await query.ExecuteUpdateAsync(s => s.SetProperty(a => a.IsCurrentAddress, false));

                mylocation.IsCurrentAddress = true;
                this.Auto1Context.LocationAddress.Entry(mylocation).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                await Auto1Context.SaveChangesAsync();
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);  
            }
        }

        // DELETE api/<Auto1Controller>/5
        [HttpDelete("{id}")]
        public void DeleteLocationAddress(Int64 id)
        {
            LocationAddressModel mylocation = this.GetLocationAddress(id);
            if (mylocation != null)
            {
                this.Auto1Context.LocationAddress.Remove(mylocation);
                this.Auto1Context.SaveChanges();
            }
        }



        [HttpGet(Name = "GetAllProvince")]
        public IEnumerable<ProvinceModel> GetAllProvince()
        {
            var provinces = (from c in Auto1Context.City
                              select new ProvinceModel { ProvinceId=c.ProvinceId, ProvinceName=c.ProvinceName}).Distinct().ToList();


            return provinces;
        }


        [HttpGet(Name = "GetAllCity")]
        public IEnumerable<CityModel> GetAllCity()
        {
            return this.Auto1Context.City.ToList();
        }

        /*
        [HttpGet(Name = "GetCitiesOfProvince")]
        public IEnumerable<CityModel> GetCitiesOfProvince(int provinceid)
        {
            return this.Auto1Context.City.Where(p => p.ProvinceId == provinceid).ToList();
        }
        */

        /////////////////////////////////////////////////////////////////////

        [HttpGet(Name = "GetAllManufacturers")]
        public IEnumerable<ManufacturerModel> GetAllManufacturers()
        {

            return this.Auto1Context.Manufacturer.ToList();
        }

        [HttpGet(Name = "GetAllVendors")]
        public IEnumerable<VendorModel> GetAllVendors()
        {

            return this.Auto1Context.Vendor.ToList();
        }

        [HttpGet(Name = "GetAllPersons")]
        public IEnumerable<PersonModel> GetAllPersons()
        {
            return this.Auto1Context.Person.ToList();
        }


        [HttpGet(Name = "GetAllPersonsByUserRole")]
        public IEnumerable<PersonModel> GetAllPersonsByUserRole(byte userrole, int cityid)
        {
            var result = (from p in Auto1Context.Person
                          join u in Auto1Context.AppUser
                              on p.UserId equals u.UserId
                          join l in Auto1Context.LocationAddress
                              on p.PersonId equals l.PersonId
                          where u.UserRole == userrole
                             && l.IsCurrentAddress == true
                             && l.CityId == cityid
                          select p).ToList();


            return result;
        }

        [HttpGet("{groupcode}")]
        public IEnumerable<BasicPrimeModel> GetBasicPrime(string groupcode)
        {
            var items = Auto1Context.BasicPrime.Where(b=>b.IsHeader==false && b.GroupCode==groupcode).ToList();


            return items;
        }
        ///////////////////////////////
        [HttpGet(Name = "GetPartLevel")]
        public IEnumerable<PartLevelModel> GetPartLevel(int partlevel1id = -1,int partlevel2id = -1, int partlevel3id = -1)
        {

            var items = Auto1Context.PartLevel.AsNoTracking().Where(b => b.PartLevel1Id == partlevel1id && b.PartLevel2Id == partlevel2id && b.PartLevel3Id == partlevel3id).ToList();

            if (partlevel1id == -1 && partlevel2id == -1 && partlevel3id == -1)
                items = Auto1Context.PartLevel.AsNoTracking().Where(b => b.PartLevel2Id == -1 && b.PartLevel3Id == -1).ToList();
            else if (partlevel1id != -1 && partlevel2id == -1 && partlevel3id == -1)
                items = Auto1Context.PartLevel.AsNoTracking().Where(b => b.PartLevel1Id == partlevel1id && b.PartLevel2Id !=-1 && b.PartLevel3Id == -1).ToList();
            else if (partlevel1id != -1 && partlevel2id != -1 &&  partlevel3id == -1)
                items = Auto1Context.PartLevel.AsNoTracking().Where(b => b.PartLevel1Id == partlevel1id && b.PartLevel2Id == partlevel2id  && b.PartLevel3Id != -1).ToList();

            return items;

        }



        ////////////////////////////
        ///
        [HttpPost]
        public void AddUser([FromBody] AppUserModel newuser)
        {
            this.Auto1Context.AppUser.Add(newuser);
            this.Auto1Context.SaveChanges();
        }

        [HttpPost]
        public CustomerModel AddCustomer([FromBody] CustomerModel newcustomer)
        {
            this.Auto1Context.Customer.Add(newcustomer);
            this.Auto1Context.SaveChanges();

            return newcustomer;
        }

        [HttpPost]
        public VendorModel AddVendor([FromBody] VendorModel newvendor)
        {
            this.Auto1Context.Vendor.Add(newvendor);
            this.Auto1Context.SaveChanges();
            return newvendor;
        }
        [HttpPost]
        public PersonModel AddPerson([FromBody] PersonModel newperson)
        {
            this.Auto1Context.Person.Add(newperson);
            this.Auto1Context.SaveChanges();
            return newperson;
        }

        [HttpPost]
        public void AddVendorPart([FromBody] Vendor_PartModel newvendorpart)
        {
            this.Auto1Context.Vendor_Part.Add(newvendorpart);
            this.Auto1Context.SaveChanges();
        }


        [HttpPut]
        public void UpdateCustomer([FromBody] CustomerModel mycustomer)
        {
            this.Auto1Context.Customer.Entry(mycustomer).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            this.Auto1Context.SaveChanges();
        }

        [HttpPut]
        public void UpdateVendor([FromBody] VendorModel myvendor)
        {
            this.Auto1Context.Vendor.Entry(myvendor).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            this.Auto1Context.SaveChanges();
        }

        [HttpPut]
        public void UpdatePerson([FromBody] PersonModel myperson)
        {
            this.Auto1Context.Person.Entry(myperson).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            this.Auto1Context.SaveChanges();
        }

        [HttpPut]
        public void UpdateUserPassword(string userid, string oldpassword, string newpassword)
        {
            AppUserModel user1 = new AppUserModel();
            try
            {
                user1 = this.Auto1Context.AppUser.Where(p => p.UserId == userid && p.Password == oldpassword).First();
                if (user1 != null)
                {
                    user1.Password = newpassword;
                    this.Auto1Context.AppUser.Entry(user1).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                    this.Auto1Context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw;
            }

        }

        [HttpPut]
        public void UpdateVendorPart([FromBody] Vendor_PartModel myvendorpart)
        {
            this.Auto1Context.Vendor_Part.Entry(myvendorpart).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            this.Auto1Context.SaveChanges();
        }

        [HttpPut]
        public void UpdateVendorPartExistance(int vendorid, int partid, int addedquantity)
        {
            try
            {
                Vendor_PartModel myVendorPart = new Vendor_PartModel();

                myVendorPart = this.Auto1Context.Vendor_Part.Where(a => a.VendorId == vendorid && a.PartId==partid).First();
                myVendorPart.Existance = myVendorPart.Existance+ addedquantity;
                myVendorPart.ModifiedTime= DateTime.Now;
                myVendorPart.Host_Name=Environment.MachineName;
                myVendorPart.User_Name = Environment.UserName;
                this.Auto1Context.Vendor_Part.Entry(myVendorPart).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                this.Auto1Context.SaveChanges();
            }
            catch (Exception ex)
            {

            }
        }



        [HttpPut]
        public AppUserModel ActivateUser(string userid, bool isactive)
        {
            AppUserModel user1 = new AppUserModel();
            try
            {
                user1 = this.Auto1Context.AppUser.Where(p => p.UserId == userid).First();
                if (user1 != null)
                {
                    user1.IsActive = isactive;
                    this.Auto1Context.AppUser.Entry(user1).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                    this.Auto1Context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                user1 = null;
            }

            return user1;
        }

    }

}
