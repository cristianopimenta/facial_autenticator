using System;
using System.Collections.Generic;
using System.Text;

namespace FacialCDP.Domain.Entities
{
    public class Toten
    {
        public int Id { get; private set; }
        public string Tipo { get; private set; } = default!;
        public string? TiposSincronizados { get; private set; }

        public string? Descricao { get; private set; }

        protected Toten() { }

        public bool PermiteTipo(string tipoPessoa)
        {
            if (string.IsNullOrWhiteSpace(TiposSincronizados))
                return true;

            return TiposSincronizados
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Any(t => t.Trim().Equals(tipoPessoa, StringComparison.OrdinalIgnoreCase));
        }
    }
}