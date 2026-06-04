using System;
using System.Collections.Generic;

namespace WinFormsApp30.Models;

public partial class Client
{
    public int Idclient { get; set; }

    public string Login { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string Name { get; set; } = null!;

    public int Rol { get; set; }

    public string Pochta { get; set; } = null!;

    public string Number { get; set; } = null!;
}
