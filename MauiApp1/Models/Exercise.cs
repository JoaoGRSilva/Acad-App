using System;
using System.Collections.Generic;
using System.Text;

namespace MauiApp1.Models;

public class Exercise
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string MuscularGroup { get; set; } = string.Empty;

}
