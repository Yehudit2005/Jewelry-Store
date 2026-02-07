//using Dal_Repository; // או Dal_Repository.models אם שם ה‑namespace
using Bll_Services;
using Dal_Repository;
using Ibll_IRepository;
using IDal_IRepository;
//מאפשר ל‑ASP.NET Core לנהל ולהגן על מפתחות הצפנה בצורה מאובטחת.
using Microsoft.AspNetCore.DataProtection.Repositories;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();


builder.Services.AddSwaggerGen();

//להבין

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
            builder =>
            {
                builder
                .AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader();
            });
});


//טיפול בהזרקות השונות
//איזו מחלקות להזריק לבנאי המקבל ממשק ספציפי הדורשות  בהזרקה - כלומר "נספר" למנגנון 
//המנגנון יטפל באופן אוטומטי בהזרקה
//כלומר הפונקציה מקבלת 2 פרמטרים
//1. שם ממשק שאליו אמורים להזריק מחלקה המממשת אותו - IDal_IRepository.ITransaction
//2. שם מחלקה המממשת את הממשק אותו יזריקו בפועל-Dal_Repository.TransactionsDalRepository
//sql אנחנו נסריק את המחלקה המתקשרת עם 

//category
builder.Services.AddScoped(typeof(IDal_IRepository.IDalCategory), typeof(Dal_Repository.CategoryDal));
builder.Services.AddScoped(typeof(Ibll_IRepository.IBllCategory), typeof(Bll_Services.CategoryBll));
//company
builder.Services.AddScoped(typeof(IDal_IRepository.IDalCompany), typeof(Dal_Repository.CompanyDal));
builder.Services.AddScoped(typeof(Ibll_IRepository.IBllCompany), typeof(Bll_Services.CompanyBll));
//customer
builder.Services.AddScoped(typeof(IDal_IRepository.IDalCustomer), typeof(Dal_Repository.CustomerDal));
builder.Services.AddScoped(typeof(Ibll_IRepository.IBllCustomer), typeof(Bll_Services.CustomerBll));
//purchase
builder.Services.AddScoped(typeof(IDal_IRepository.IDallPurchase), typeof(Dal_Repository.PurchaseDal));
builder.Services.AddScoped(typeof(Ibll_IRepository.IBllPurchase), typeof(Bll_Services.PurchaseBll));
//product
builder.Services.AddScoped(typeof(IDal_IRepository.IDalProduct), typeof(Dal_Repository.ProductDal));
builder.Services.AddScoped(typeof(Ibll_IRepository.IBllProduct), typeof(Bll_Services.ProductBll));
//builder.Services.AddScoped(typeof(Ibll_IRepository.IBllOrder), typeof(Bll_Services.PurchaseBll));

//purchasedatails
builder.Services.AddScoped(typeof(IDal_IRepository.IDalPurchaseDetail), typeof(Dal_Repository.PurchaseDetailDal));
builder.Services.AddScoped(typeof(Ibll_IRepository.IBllPurchaseDetail), typeof(Bll_Services.PurchaseDetailBll));
//builder.Services.AddScoped(typeof(Ibll_IRepository.IBllOrder), typeof(Bll_Services.PurchaseDetailBll));


// Order
builder.Services.AddScoped(typeof(Ibll_IRepository.IBllOrder), typeof(Bll_Services.Order));





builder.Services.AddDbContext<Dal_Repository.Data.MyDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("jewleryConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//קביעת פוליסת ההרשאות בה נרצה להשתמש
app.UseCors("AllowAll");
app.UseStaticFiles();  // ⭐ הוסיפי את השורה הזו כאן!

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
