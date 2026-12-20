using DynamicContentApp.Controllers;
using DynamicContentApp.DataLayer;
using DynamicContentApp.Logger;
using DynamicContentApp.Models;
using DynamicContentApp.Service;
using log4net;
using log4net.Config;
using log4net.Repository.Hierarchy;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Rewrite;
using Microsoft.Extensions.Options;
using WebMarkupMin.AspNetCore8;
using WebMarkupMin.NUglify;
using DynamicContentApp.Logger;

var builder = WebApplication.CreateBuilder(args);
//builder.Services.AddExceptionHandler(new GlobalExceptionHandler());
builder.Services.AddControllersWithViews(p => p.Filters.Add(new LogFilterAttribute()));
var applicationMode = builder.Configuration["SystemConfig:ApplicationMode"];

builder.Logging.ClearProviders();          // optional: log4net only
builder.Logging.AddLog4Net("log4net.config");
// Add only a file provider for errors





var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.Configure<SystemConfigOptions>(builder.Configuration.GetSection(SystemConfigOptions.SystemConfig));
var inMemoryProvider = new InMemoryFileProvider();
builder.Services.AddSingleton(inMemoryProvider);
//builder.Services.AddScoped<DynamicContentDAL>(sp =>
//{
//    //var config = sp.GetRequiredService<IConfiguration>();
//   // string connStr = config.GetConnectionString("DefaultConnection");
//    return new DynamicContentDAL(connectionString);
//});
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Set session timeout
    options.Cookie.HttpOnly = true;                // Security: prevent client-side script access
    options.Cookie.IsEssential = true;             // Required for GDPR compliance
});
builder.Services.AddHttpContextAccessor();


// Add services to the container.
//builder.Services.AddControllersWithViews();
builder.Services.AddControllersWithViews().AddRazorRuntimeCompilation(options =>
    {
        //options.FileProviders.Clear();
        options.FileProviders.Add(inMemoryProvider);
    });
builder.Services.AddScoped<IViewRenderService, ViewRenderService>();
builder.Services.AddScoped<IControllerRenderService, ControllerRenderService>();
builder.Services.AddScoped<ICMSService, CMSService>();
//**********************
// To compress and minify HTML -Add following nuget packages 
//dotnet add package WebMarkupMin.AspNetCore8
builder.Services.AddWebMarkupMin(opts =>
{
    opts.AllowMinificationInDevelopmentEnvironment = true;
    opts.AllowCompressionInDevelopmentEnvironment = true;
}).AddHtmlMinification(htmlOpts =>
{
    htmlOpts.CssMinifierFactory = new NUglifyCssMinifierFactory();
    htmlOpts.JsMinifierFactory = new NUglifyJsMinifierFactory();
}).AddHttpCompression();
// In your middleware pipeline (before MapControllers / MapRazorPages):
//builder.Services.AddWebMarkupMin(options =>
//{
//    options.AllowMinificationInDevelopmentEnvironment = true; // Set to false if you only want it in Production
//    options.AllowCompressionInDevelopmentEnvironment = true;
//})
//.AddHtmlMinification(options =>
//{
//    options.MinificationSettings.RemoveRedundantAttributes = true;
//    options.MinificationSettings.RemoveHttpProtocolFromAttributes = true;
//    options.MinificationSettings.RemoveHttpsProtocolFromAttributes = true;
//})
//.AddHttpCompression();

//*******************************

var app = builder.Build();
//app.Use(new LogFilterAttribute("Microsoft", LogLevel.Error));
// 1. Create a rewrite options object
var options = new RewriteOptions();



// 2. Add a custom rule to exclude static files and rewrite the rest
options.Add(context =>
{
   
    app.Logger.LogInformation("Application routing  starting... at {Utc} requeste url {URL}", DateTime.UtcNow, context.HttpContext.Request.GetDisplayUrl());
    var request = context.HttpContext.Request;
    var path = request.Path.Value;
    path = path?.ToUpper();
    if (applicationMode == "CONTENT_MANAGEMENT")
    {
        bool isLoginController = !string.IsNullOrEmpty(path) && path.Contains("/LOGIN/");

        bool isDynamicController = !string.IsNullOrEmpty(path) && path.Contains("/CONTENTTREE");
        bool isLookupController = !string.IsNullOrEmpty(path) && path.Contains("/LOOKUPTREE");
        // Check if the path looks like a static file (contains a file extension)
        bool isStaticFile = !string.IsNullOrEmpty(path) && path.Contains('.');
        bool isLoginFile = !string.IsNullOrEmpty(path) && path.Contains("LOGIN");
        bool isDesktopFile = !string.IsNullOrEmpty(path) && path.Contains("DESKTOPMAIN");

        bool isMediaFile = !string.IsNullOrEmpty(path) && path.Contains("/UNIVERSALCMS/MEDIA/");


      


        if (isMediaFile)
        {
            context.HttpContext.Request.Path = "/home/RenderMedia";
        }

        bool isPublish = !string.IsNullOrEmpty(path) && path.ToUpper().Contains("/PUBLISH");

        if (isPublish)
        {
            context.HttpContext.Request.Path = "/publish/PublisAssetInPublishQueue";
        }

        bool isDuplicate = !string.IsNullOrEmpty(path) && path.ToUpper().Contains("/DUPLICATE");
        if (isDuplicate)
        {
            if (path.ToUpper().Contains("/DUPLICATE/MOVEASSETITEM"))
                {
                context.HttpContext.Request.Path = "/duplicate/MoveAssetItem";
            }
            if (path.ToUpper().Contains("/DUPLICATE/RENAMEASSETITEM"))
                {
                context.HttpContext.Request.Path = "/duplicate/RenameAssetItem";
            }
            if (path.ToUpper().Contains("/DUPLICATE/DUPLICATEASSETITEM"))
                {
                context.HttpContext.Request.Path = "/duplicate/DuplicateAssetItem";

            }

        }
        // if (isLoginFile == true )
        if (isLoginFile ==true && isLoginController == false)
        {
            if (path.Contains("/SIGNOF"))
            {
                context.HttpContext.Request.Path = "/login/SignOff";

            }
            else
            {
                context.HttpContext.Request.Path = "/home/Login";
                // context.HttpContext.Request.Path = "/home/Login";
            }
        }
        if (isDesktopFile)
        {
            context.HttpContext.Request.Path = "/home/Desktopmain";
        }
        bool isJasonToModel = !string.IsNullOrEmpty(path) && path.Contains("JSONTOMODEL");
        if (isJasonToModel)
        {
            context.HttpContext.Request.Path = "/CONTENTTREE/JsonToModel";
        }
        // If it's not a static file, rewrite internally to your generic endpoint
        if (!isStaticFile && !isDynamicController && !isLookupController && !isLoginFile && !isDesktopFile && !isMediaFile && !isPublish && !isDuplicate && !isLoginController)
            //if (!isStaticFile && !isDynamicController && !isLookupController && !isLoginFile && !isDesktopFile && !isMediaFile && !isPublish )
            {
            bool isSitePage = !string.IsNullOrEmpty(path) && path.Contains("/UNIVERSALCMS/");
            if (isSitePage == false)
            {
                context.HttpContext.Request.Path = "/home/login";
            }
            else
            {
                context.HttpContext.Request.Path = "/Generic/Start";
            }

            //context.HttpContext.Request.Path = "/Generic/Start";
            // context.HttpContext.Request.Path = "/home/login";
        }
        context.Result = RuleResult.SkipRemainingRules;
        app.Logger.LogInformation("Application routing  ended... at {Utc} requeste url {URL}", DateTime.UtcNow, context.HttpContext.Request.GetDisplayUrl());
    }
    else
    {
        bool isMediaFile = !string.IsNullOrEmpty(path) && path.Contains("/UNIVERSALCMS/MEDIA/");
        bool isPublish = !string.IsNullOrEmpty(path) && path.ToUpper().Contains("/PUBLISH");
        bool isStaticFile = !string.IsNullOrEmpty(path) && path.Contains('.');

        if (isMediaFile )
        {
            context.HttpContext.Request.Path = "/home/RenderMedia";
        }

        if (!isMediaFile && !isStaticFile && !isPublish)
        {
            context.HttpContext.Request.Path = "/Generic/Start";
        }
       // context.HttpContext.Request.Path = "/Generic/Start";
        context.Result = RuleResult.SkipRemainingRules;
    }

  


    
});

// 3. Register the rewriting middleware
app.UseRewriter(options);



// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    //app.UseExceptionHandler("/Home/Error");
    app.UseDeveloperExceptionPage();
}

//app.Use(async (context, next) =>
//{
//    var url = context.Request.Path.Value;


//    if (url.Contains("/home/privacy"))
//    {

//        context.Request.Path = "/home/index";
//    }

//    await next();
//});
app.UseStaticFiles();

app.UseRouting();
app.UseSession(); //Enable session middleware (must be after UseRouting and before UseAuthorization)


app.UseAuthorization();
app.UseWebMarkupMin();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
