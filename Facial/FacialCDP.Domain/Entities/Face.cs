using System;
using System.Collections.Generic;
using System.Text;

namespace FacialCDP.Domain.Entities
{
    public class Face
    {
        public int Id { get; private set; }

        // Template biométrico (normalizado)
        public byte[] Template { get; private set; } = Array.Empty<byte>();

        public bool SyncError { get; private set; }

        protected Face() { } // EF Core

        public Face(byte[] template)
        {
            if (template == null || template.Length == 0)
                throw new ArgumentException("Template facial inválido");

            Template = template;
            SyncError = false;
        }

        public string ToBase64()
            => Convert.ToBase64String(Template);

        public void MarcarErroSincronizacao()
            => SyncError = true;

        public void LimparErro()
            => SyncError = false;
    }
}
