# ShopApi

ASP.NET Core 8 Web API — მაღაზიები, პროდუქტები და **კატეგორიები** (EF Core + SQL Server).

ორიგინალი პროექტი: https://github.com/Guga13guga/ShopApi

## დავალება
> გადახედეთ პროექტს, გაუშვით ლოკალზე და ეცადეთ დაამატოთ ერთი ახალი კონტროლერი.

## რა დავამატე — `CategoriesController`
არსებული პროექტის სტრუქტურით (Model → DTO → Interface → Service → Controller):

| ფაილი | რა არის |
|-------|---------|
| `Models/CategoryModel.cs` | ცხრილი `Categories` (Id, Name, Description) |
| `Dtos/CategoryDto.cs` | რას იღებს/აბრუნებს API + ვალიდაცია (`[Required]`, `[MaxLength]`) |
| `Interfaces/ICategoryService.cs` | სერვისის კონტრაქტი |
| `Services/CategoryService.cs` | ბიზნეს ლოგიკა (მაგ. ერთნაირი სახელით ორი კატეგორია არ შეიძლება) |
| `Controllers/CategoriesController.cs` | 5 endpoint |
| `Database/ShopDbContext.cs` | დაემატა `DbSet<CategoryModel> Categories` |
| `Migrations/*_AddCategories.cs` | EF Core მიგრაცია ახალი ცხრილისთვის |
| `Program.cs` | `AddScoped<ICategoryService, CategoryService>()` — DI რეგისტრაცია |

### Endpoint-ები
| მეთოდი | მისამართი | პასუხი |
|--------|-----------|--------|
| GET | `/api/categories` | 200 + სია |
| GET | `/api/categories/{id}` | 200 / 404 (ProblemDetails) |
| POST | `/api/categories` | 201 Created + Location / 400 ვალიდაცია / 409 დუბლიკატი |
| PUT | `/api/categories/{id}` | 204 / 404 / 409 |
| DELETE | `/api/categories/{id}` | 204 / 404 |

## ლოკალზე გაშვება
1. `appsettings.json`-ში შეცვალე `ConnectionStrings:ShopDb` შენი SQL Server-ის მიხედვით
   (ორიგინალში სერვერის სახელი კოდში იყო ჩაწერილი — `Data Source=GUGA` — ამიტომ გადავიტანე კონფიგურაციაში).
2. ბაზის შექმნა მიგრაციებით:
   ```bash
   dotnet tool install --global dotnet-ef --version 8.0.*
   dotnet ef database update
   ```
3. გაშვება:
   ```bash
   dotnet run
   ```
4. გახსენი `https://localhost:<port>/swagger` — იქ ჩანს Products, Shop და Categories.
