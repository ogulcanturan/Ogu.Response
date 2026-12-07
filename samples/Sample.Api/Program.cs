using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Net.Http.Headers;
using Ogu.Response;
using Ogu.Response.Abstractions;
using Sample.Api.Models.Requests;
using Sample.Api.Models.ValidatedRequests;
using Sample.Api.Validators;
using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddValidator();
builder.Services.AddSingleton<IValidator<GetExamplesSixteenRequest, ValidatedGetExamplesSixteenRequest>, GetExamplesSixteenRequestValidator>();
builder.Services.AddSingleton<IValidator<CreateProductRequest, ValidatedCreateProductRequest>, CreateProductRequestValidator>();

builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    // Use the response envelope if automatic model-state validation is enabled.
    options.InvalidModelStateResponseFactory = context => context.ModelState.ToResponse().ToAction();

    // Let sample actions handle model state and choose their response format.
    options.SuppressModelStateInvalidFilter = true;
});

var app = builder.Build();

app.UseExceptionHandler(cfg =>
{
    cfg.Run(async (context) =>
    {
        var contextFeature = context.Features.Get<IExceptionHandlerFeature>();

        var jsonResponse = contextFeature.Error.ToResponse(ExceptionTraceLevel.None);

        context.Response.Headers[HeaderNames.RequestId] = Activity.Current?.Id ?? context.TraceIdentifier;

        await jsonResponse.ToAction().ExecuteResultAsync(context);
    });
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
