using SCleanArchitecture.SimpleAPI.Application.Extensions;
using SCleanArchitecture.SimpleAPI.Infrastructure.Extentions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddApplicationServices();//هنا يتم استدعاء ملف المجمع للخدمات طبقة الapplication
builder.Services.AddInfrastructureServices();//هنا يتم استدعاء ملف المجمع للخدمات طبقة الInfrastructure

/*
✅ عند تشغيل المشروع
، سيتم تسجيل كل الـ Services والـ Repositories تلقائيًا.

من ثم 
✅ الـ Controller 
سيستدعي IUserService بسهولة دون الحاجة لإنشاء كائن يدوي.

اي سيقوم بأستخدام الخدمات بعد ان تم استدعاء في ال program
*/


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())//بمعنى ان البيئة تكون في وضع التطوير
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();//لتفعيل الcontroller

app.Run();
