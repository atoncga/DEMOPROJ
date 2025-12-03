using System;

namespace DEMOPROJ.Dto;

public class CreateJobModel
{
    public required string name { get; set; }
    public required decimal beginning_salary { get; set; }
}
