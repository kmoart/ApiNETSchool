using System;
using System.Collections.Generic;

namespace ApiNETSchool.Models;

public partial class Estudiante
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string? AltImg { get; set; }

    public virtual ICollection<Notum> Nota { get; set; } = new List<Notum>();
}
