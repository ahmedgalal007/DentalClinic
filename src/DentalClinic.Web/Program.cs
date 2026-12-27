using System.Text.Encodings.Web;
using System.Text.Unicode;
using System.Threading.RateLimiting;
using DentalClinic.Web.Appointments;
using DentalClinic.Web.Data;
using DentalClinic.Web.Photos;
using DentalClinic.Web.Site;
using DentalClinic.Web.Videos;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.WebEncoders;

var builder = WebApplication.CreateBuilder(args);

// The database with the photos, and the keys of the sign-in cookies. A backup of this folder is a backup of the site.
var dataDirectory = Path.Combine(builder.Environment.ContentRootPath, builder.Configuration["Data:Directory"] ?? "App_Data");
Directory.CreateDirectory(dataDirectory);

builder.Services.AddDbContext<ClinicDb>(options => options.UseSqlite($"Data Source={Path.Combine(dataDirectory, "clinic.db")}"));
builder.Services.AddDataProtection()
  .SetApplicationName("DentalClinic")
  .PersistKeysToFileSystem(new DirectoryInfo(Path.Combine(dataDirectory, "keys")));

builder.Services.AddIdentityCore<IdentityUser>(options =>
  {
    options.User.RequireUniqueEmail = true;
    options.Password.RequiredLength = 10;
    options.Password.RequireDigit = options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = options.Password.RequireNonAlphanumeric = false;
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
  })
  .AddEntityFrameworkStores<ClinicDb>()
  .AddSignInManager();
builder.Services.AddAuthentication(IdentityConstants.ApplicationScheme).AddIdentityCookies();
builder.Services.ConfigureApplicationCookie(options =>
{
  options.LoginPath = "/admin/signin";
  options.AccessDeniedPath = "/admin/signin";
  options.ExpireTimeSpan = TimeSpan.FromHours(12);
});

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<HtmlCleaner>();
builder.Services.AddScoped<SiteContext>();
builder.Services.AddScoped<StructuredData>();
builder.Services.AddScoped<AppointmentCalendar>();
builder.Services.AddScoped<PhotoStore>();
builder.Services.AddScoped<VideoList>();
builder.Services.AddHttpClient<YouTubeCovers>(client => client.Timeout = TimeSpan.FromSeconds(10));

builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services.AddRazorPages(options =>
{
  options.Conventions.AuthorizeFolder("/Admin");
  options.Conventions.AllowAnonymousToPage("/Admin/SignIn");
  options.Conventions.AddEnglishAddresses();
});

// Sends Arabic letters as they are, not as codes six times as long.
builder.Services.Configure<WebEncoderOptions>(options => options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All));
// A case has two photos.
const int largestForm = 2 * PhotoStore.MaxBytes + 1_000_000;
builder.Services.Configure<FormOptions>(options => options.MultipartBodyLengthLimit = largestForm);

builder.Services.AddResponseCompression(options => options.EnableForHttps = true);
builder.Services.AddRateLimiter(options =>
{
  options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
  options.AddPolicy("forms", http => HttpMethods.IsPost(http.Request.Method)
    ? RateLimitPartition.GetFixedWindowLimiter(http.Connection.RemoteIpAddress?.ToString() ?? "",
      _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(10) })
    : RateLimitPartition.GetNoLimiter("no form"));
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
  app.UseExceptionHandler("/error/500");
  app.UseHsts();
}

app.Use((context, next) =>
{
  // Kestrel and IIS both read it from here. IIS has another limit of its own, in web.config.
  if (context.Features.Get<IHttpMaxRequestBodySizeFeature>() is { IsReadOnly: false } limit) limit.MaxRequestBodySize = largestForm;

  var headers = context.Response.Headers;
  headers.ContentSecurityPolicy = "default-src 'self'; img-src 'self' data: blob:; style-src 'self' 'unsafe-inline'; "
    + "frame-src https://www.google.com https://www.youtube-nocookie.com; frame-ancestors 'none'; base-uri 'self'; form-action 'self'; object-src 'none'";
  headers.XContentTypeOptions = "nosniff";
  headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
  if (!SiteContext.IsPublicAddress(context.Request, app.Configuration)) headers["X-Robots-Tag"] = "noindex, nofollow";
  return next();
});

// Compressing a page that repeats what a stranger sent can give its secrets away, so the admin isn't compressed.
app.UseWhen(context => !context.Request.Path.StartsWithSegments("/admin"), pages => pages.UseResponseCompression());

app.UseLanguageOfAddress();
app.UseStatusCodePagesWithReExecute("/error/{0}");
app.UseHttpsRedirection();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapPhotos();
app.MapSitemap();
app.MapRazorPages().WithStaticAssets();

await app.Services.PrepareDatabaseAsync();
app.Run();

public partial class Program;
