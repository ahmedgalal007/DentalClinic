# Dental Clinic Dr. Mohamed Galal

The website of عيادة الدكتور محمد جلال in Asafra Bahri, Alexandria. Arabic is at `/` and English under `/en`.

## Run it on your computer

You need the .NET SDK 10 or later. There is no database to install: the site makes a SQLite file by itself.

    dotnet run --project src/DentalClinic.Web

Open https://localhost:7180, and the admin at https://localhost:7180/admin. On your computer, the first account is
`admin@clinic.local` with the password `first-sign-in`.

Run the tests with `dotnet test`.

## Before patients see it

The admin's first page lists what is missing: phone, WhatsApp, address, place on the map, hours, photos and the doctor's degrees.
The public pages leave out what isn't there yet.

The texts of the treatment pages are general drafts. Each page asks search engines not to list it until somebody opens it in
the admin and saves it with the doctor's approval. After that, it shows the date of the review and joins the sitemap.

## Put it on a server

`docker build -t dental-clinic .` makes an image that listens on port 8080. Without Docker, `dotnet publish src/DentalClinic.Web -c Release`
makes the files for any server with the ASP.NET Core 10 runtime.

| Setting | What it is |
| --- | --- |
| `Site__Url` | The public address, such as `https://example.com`. Canonical links, the sitemap and the JSON-LD use it. Search engines may list the site only there: until it is set, and at any other address, every page tells them not to. |
| `Admin__Email`, `Admin__Password` | The first account, of at least 10 characters. They are only read while there are no accounts. |
| `Data__Directory` | The folder of the database, photos and sign-in keys. In the image, it is `/data`. |
| `ASPNETCORE_FORWARDEDHEADERS_ENABLED` | Set it to `true` behind a proxy that handles HTTPS, such as nginx, Caddy or most hosting panels. Without a proxy, leave it out. |

Keep the data folder on a disk that survives a new version, and back it up: it is everything that isn't in this repository.
It holds patients' names and phone numbers, so keep the backups private. Run one copy of the site at a time.

### On MonsterASP.NET, or other Windows hosting

1. Make the files, for a 32-bit application pool, in `src/DentalClinic.Web/bin/WindowsHosting`:

       dotnet publish src/DentalClinic.Web -p:PublishProfile=WindowsHosting

2. In the control panel, under *Scripting* > *Environment variables*, add `Admin__Email`, `Admin__Password` and
   `Data__Directory` = `../private/clinic`. That folder is beside `wwwroot`, so visitors can't open it and a new version doesn't replace it.
3. Zip what is inside the folder, not the folder itself. Upload it in *Files*, and unzip it into `/wwwroot` with both options ticked: overwrite, and
   restart the application pool.
4. On the free plan, open a support ticket to turn on HTTPS. Don't sign in to the admin before it works.

A test copy needs no `Site__Url`. Set it when the site has its own domain.

## Where things are

| Folder in `src/DentalClinic.Web` | What it holds |
| --- | --- |
| `Pages` | The public pages, and the admin in `Pages/Admin` |
| `Site` | Languages and addresses, JSON-LD, sitemap, phone numbers and map links |
| `Data` | The database, its migrations and the first texts |
| `Appointments` | Free times and bookings |
| `Videos` | Case videos. YouTube keeps the films, and the site keeps their titles and covers |
| `Photos` | Uploaded photos, made smaller and saved as WebP |
| `RichTextEditor` | The source of the article editor. Its built file is in `wwwroot/js`. |

After a change to the classes in `Data`, run `dotnet tool restore` and
`dotnet ef migrations add <Name> --project src/DentalClinic.Web -o Data/Migrations`. The site updates its database when it starts.

The code is under the license in `LICENSE`. For the parts made by others, see `THIRD-PARTY-NOTICES.md`.
