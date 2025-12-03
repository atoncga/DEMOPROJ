using System;

namespace DEMOPROJ.Models;

public class JobModel
{
    public int id { get; set; }
    public required string name { get; set; }
    public required decimal beginning_salary { get; set; }
}
