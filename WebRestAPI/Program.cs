using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WebRest.EF.Data;

using System.Text.Json.Serialization;
using WebRestAPI.Code;
using WebRest.EF.Models;

var builder = WebApplication.CreateBuilder(args);


var connectionString = builder.Configuration.GetConnectionString("WebRestOracleConnection");
builder.Services.AddDbContext<WebRestOracleContext>
	(options => options.UseOracle(connectionString)
	.UseLoggerFactory(LoggerFactory.Create(builder => builder.AddConsole()))
	);


// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddSwaggerGen();

var loggerFactory = LoggerFactory.Create(builder =>
{
	builder.AddFilter("Microsoft", LogLevel.Warning)
		   .AddFilter("System", LogLevel.Warning)
		   .AddFilter("SampleApp.Program", LogLevel.Debug)
		   .AddConsole();
});


// Auto Mapper Configurations
var mapperConfig = new MapperConfiguration(mc =>
{
	mc.AddProfile(new MappingProfile());
}, loggerFactory); 


 

IMapper mapper = mapperConfig.CreateMapper();
builder.Services.AddSingleton(mapper);











var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	app.MapOpenApi();
}

if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
