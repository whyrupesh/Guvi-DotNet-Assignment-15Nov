using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using StudentManagement.CQRS.Interfaces;
using StudentManagement.CQRS.Mediator;
using StudentManagement.Repositories;
using StudentManagement.CQRS.Commands;
using StudentManagement.CQRS.Handlers;
using StudentManagement.CQRS.Queries;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();

builder.Services.AddSingleton<IStudentRepository, InMemoryStudentRepository>();

builder.Services.AddSingleton<IMediator, SimpleMediator>();

builder.Services.AddTransient<IRequestHandler<AddStudentCommand, int>, AddStudentHandler>();
builder.Services.AddTransient<IRequestHandler<UpdateStudentCommand, bool>, UpdateStudentHandler>();
builder.Services.AddTransient<IRequestHandler<DeleteStudentCommand, bool>, DeleteStudentHandler>();
builder.Services.AddTransient<IRequestHandler<GetAllStudentsQuery, IEnumerable<StudentManagement.Dtos.StudentDto>>, GetAllStudentsHandler>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();
app.MapControllers();

app.Run();
