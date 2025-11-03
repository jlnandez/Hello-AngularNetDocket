var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configurar CORS - ACTUALIZA con el puerto correcto
// builder.Services.AddCors(options =>
// {
//     options.AddPolicy("AllowAngular",
//         policy =>
//         {
//             policy.WithOrigins("http://localhost:4200") // Frontend Angular
//                   .AllowAnyHeader()
//                   .AllowAnyMethod();
//         });
// });

//docker
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();


// docker
app.UseCors("AllowAll");


// Usar CORS - IMPORTANTE: debe ir antes de UseAuthorization
//app.UseCors("AllowAngular");

app.UseAuthorization();

app.MapControllers();

app.Run();