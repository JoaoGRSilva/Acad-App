using System;
using System.Collections.Generic;
using System.Text;

namespace MauiApp1.Models;

public class ExerciseSet
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public int Number { get; set; }
    public float Weight { get; set; }
    public int Repetitions { get; set; }



}
