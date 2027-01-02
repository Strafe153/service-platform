using Amazon.Lambda;
using Amazon.SecretsManager;
using FluentValidation;
using Users.Api;
using Users.Api.BackgroundServices;
using Users.Api.Configurations;
using Users.Api.Configurations.Authorization;
using Users.Api.Configurations.Messaging;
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

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

using var secretsManager = builder.Configuration
    .GetAWSOptions()
    .CreateServiceClient<IAmazonSecretsManager>();

SecretsManagerService secretsManagerService = new(secretsManager);

await builder.ConfigureOpenTelemetryAsync(secretsManagerService);
await builder.Services.ConfigureDatabaseAsync(secretsManagerService);
await builder.Services.ConfigureMassTransitAsync(secretsManagerService);
await builder.Services.ConfigureKeycloakAsync(secretsManagerService);
await builder.Services.ConfigureStorageAsync(secretsManagerService);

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

await app.RunDatabaseMigrationsAsync();

app.Run();

public partial class Program {}
