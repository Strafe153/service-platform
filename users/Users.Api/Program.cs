using Amazon.Lambda;
using FluentValidation;
using Users.Api;
using Users.Api.BackgroundServices;
using Users.Api.Configurations;
using Users.Api.Configurations.Authorization;
using Users.Api.Configurations.Messaging;
using Users.Api.Configurations.OpenTelemetry;
using Users.Api.Endpoints;
using Users.Api.Services;
using Users.Application;
using Users.Application.Abstractions;
using Users.Application.Services;
using Users.Domain.Aggregates.DeleteProfilePictureMessage;
using Users.Domain.Aggregates.User;
using Users.Infrastructure.Messaging;
using Users.Infrastructure.Repositories;
using Users.Infrastructure.Storage;

var builder = WebApplication.CreateBuilder(args);

builder.ConfigureOpenTelemetry();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.ConfigureDatabase(builder.Configuration);
builder.Services.ConfigureKeycloak(builder.Configuration);
builder.Services.ConfigureMassTransit(builder.Configuration);
builder.Services.ConfigureMediatR();

builder.Services.AddValidatorsFromAssembly(typeof(ApplicationAssemblyReference).Assembly);

builder.Services
    .AddProblemDetails()
    .AddExceptionHandler<ExceptionHandler>();

builder.Services.AddHostedService<DeleteProfilePictureBackgroundService>();

// Potentially move this registration to their respective projects
builder.Services.AddScoped<IUsersRepository, UsersRepository>();
builder.Services.AddScoped<IDeleteProfilePictureMessageRepository, DeleteProfilePictureMessageRepository>();

builder.Services.AddScoped<IDeleteProfilePictureMessageService, DeleteProfilePictureMessageService>();

builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IMessagePublisher, MessagePublisher>();

builder.Services.AddAWSService<IAmazonLambda>();

builder.Services.AddOptions<StorageConfiguration>().Bind(
    builder.Configuration.GetSection(ConfigConstants.Storage));

builder.Services.AddSingleton<IStorageClient, StorageClient>();

builder.Services.AddHostedService<DeleteProfilePictureBackgroundService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseExceptionHandler(_ => {});

app.RegisterUserEndpoints();

await app.RunDatabaseMigrations();

app.Run();

public partial class Program {}
