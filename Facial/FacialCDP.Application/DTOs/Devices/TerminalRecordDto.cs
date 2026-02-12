using System;
using System.Collections.Generic;
using System.Text;

namespace FacialCDP.Application.DTOs.Devices
{
    public sealed class TerminalRecordDto
    {
        public int PessoaId { get; init; }
        public string Nome { get; init; } = default!;
        public string? Documento { get; init; }
        public string FaceTemplateBase64 { get; init; } = default!;
        public bool PermitirAcesso { get; init; }
        public DateTime DataSincronizacao { get; init; }
    }
}
