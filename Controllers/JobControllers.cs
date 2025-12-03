using System;
using Dapper;
using DEMOPROJ.Dto;
using DEMOPROJ.Models;
using DEMOPROJ.Services;
using MySql.Data.MySqlClient;

namespace DEMOPROJ.Controllers;

public static class JobControllers
{
    private const string TableName = "jobs_table";

    public static void MapJobEnpoints(this IEndpointRouteBuilder builder)
    {
        builder.MapGet("jobs", GetMany);
        builder.MapGet("jobs/{Id}", GetOne);
        builder.MapPost("jobs", AddOne);
        builder.MapPut("jobs/{Id}", EditOne);
        builder.MapDelete("jobs/{Id}", DeleteOne);
    }

    private static async Task<IResult> GetMany(SQLConnectionFactory sQLConnectionFactory)
    {
        using MySqlConnection connection = sQLConnectionFactory.Create();

        const string sql = $"SELECT * FROM {TableName}";
        var jobs = await connection.QueryAsync<JobModel>(sql);

        return Results.Ok(jobs);
    }

    private static async Task<IResult> GetOne(int Id, SQLConnectionFactory sQLConnectionFactory)
    {
        using MySqlConnection connection = sQLConnectionFactory.Create();

        const string sql = $"SELECT * FROM {TableName} WHERE id = @Id;";
        var job = await connection.QuerySingleOrDefaultAsync<JobModel>(sql, new { Id });

        if (job is null)
            return Results.NotFound($"Job with ID {Id} not found.");

        return Results.Ok(job);
    }

    private static async Task<IResult> AddOne(CreateJobModel newJob, SQLConnectionFactory sQLConnectionFactory)
    {
        using MySqlConnection connection = sQLConnectionFactory.Create();

        const string sql = $@"
            INSERT INTO {TableName}
                (name, beginning_salary)
            VALUES
                (@name, @beginning_salary);
        ";

        await connection.ExecuteAsync(sql, newJob);

        return Results.Ok("New job created!");
    }

    private static async Task<IResult> EditOne(int Id, EditJobModel updatedJob, SQLConnectionFactory sQLConnectionFactory)
    {
        using MySqlConnection connection = sQLConnectionFactory.Create();

        var updates = new List<string>();
        var parameters = new DynamicParameters();
        parameters.Add("Id", Id);

        if (!string.IsNullOrWhiteSpace(updatedJob.name))
        {
            updates.Add("name = @name");
            parameters.Add("name", updatedJob.name);
        }

        if (updatedJob.beginning_salary.HasValue)
        {
            updates.Add("beginning_salary = @beginning_salary");
            parameters.Add("beginning_salary", updatedJob.beginning_salary);
        }

        if (updates.Count == 0)
        {
            return Results.BadRequest("No fields provided to update.");
        }

        string updateSql = $@"
            UPDATE {TableName}
            SET {string.Join(", ", updates)}
            WHERE id = @Id;
        ";

        var affected = await connection.ExecuteAsync(updateSql, parameters);

        if (affected == 0)
            return Results.NotFound("Job not found!");

        const string selectSql = $"SELECT * FROM {TableName} WHERE id = @Id";
        var updatedJobObj = await connection.QuerySingleAsync<JobModel>(selectSql, new { Id });

        return Results.Ok(updatedJobObj);
    }

    private static async Task<IResult> DeleteOne(int Id, SQLConnectionFactory sQLConnectionFactory)
    {
        using MySqlConnection connection = sQLConnectionFactory.Create();

        const string deleteSql = $@"
            DELETE FROM {TableName}
            WHERE id = @Id;
        ";

        var affected = await connection.ExecuteAsync(deleteSql, new { Id });

        return affected > 0
            ? Results.Ok("Job deleted!")
            : Results.NotFound("Job not found!");
    }
}
