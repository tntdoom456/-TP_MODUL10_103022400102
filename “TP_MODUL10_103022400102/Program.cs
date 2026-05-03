var builder = WebApplication.CreateBuilder(args);

// 1. WAJIB ADA: Mendaftarkan dukungan untuk Controller
builder.Services.AddControllers();

// 2. WAJIB ADA: Mendaftarkan Swagger untuk dokumentasi API
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 3. WAJIB ADA: Mengaktifkan UI Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

// 4. WAJIB ADA: Memetakan rute ke Controller kamu (FilmController)
app.MapControllers();

app.Run();