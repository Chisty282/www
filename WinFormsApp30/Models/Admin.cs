using System;
using System.Collections.Generic;

namespace WinFormsApp30.Models;

public partial class Admin
{
    public int Idadmin { get; set; }

    public string Login { get; set; } = null!;

    public string Password { get; set; } = null!;
}
