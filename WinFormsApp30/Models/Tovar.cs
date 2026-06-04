using System;
using System.Collections.Generic;

namespace WinFormsApp30.Models;

public partial class Tovar
{
    public int Idtovar { get; set; }

    public string Art { get; set; } = null!;

    public string Name { get; set; } = null!;

    public int Kategoria { get; set; }

    public string Opisanie { get; set; } = null!;

    public int Proizvod { get; set; }

    public int Postav { get; set; }

    public decimal Price { get; set; }

    public string? Sale { get; set; }

    public string Ost { get; set; } = null!;

    public int Mera { get; set; }
}
