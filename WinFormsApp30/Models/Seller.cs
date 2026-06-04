using System;
using System.Collections.Generic;

namespace WinFormsApp30.Models;

public partial class Seller
{
    public int Idseller { get; set; }

    public string Login { get; set; } = null!;

    public string Password { get; set; } = null!;
}
