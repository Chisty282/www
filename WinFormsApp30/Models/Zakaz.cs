using System;
using System.Collections.Generic;

namespace WinFormsApp30.Models;

public partial class Zakaz
{
    public int Idzakaz { get; set; }

    public string Art { get; set; } = null!;

    public string Name { get; set; } = null!;

    public int Status { get; set; }

    public string Adres { get; set; } = null!;

    public DateOnly DataZ { get; set; }

    public DateOnly? DataD { get; set; }

    public string Kolvo { get; set; } = null!;
}
