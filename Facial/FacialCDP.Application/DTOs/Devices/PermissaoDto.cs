using System;
using System.Collections.Generic;
using System.Text;

namespace FacialCDP.Application.DTOs.Devices
{
    public sealed class PermissaoDto
    {
        public string TipoToten { get; init; } = string.Empty;
        public bool Permitido { get; init; }
    }
}
