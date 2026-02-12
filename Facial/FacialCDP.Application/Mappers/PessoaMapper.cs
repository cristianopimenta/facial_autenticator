using FacialCDP.Application.DTOs.Devices;
using FacialCDP.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace FacialCDP.Application.Mappers
{
    public static class PessoaMapper
    {
        public static TerminalRecordDto ToTerminalRecord(
            this Pessoa pessoa,
            Toten toten)
        {
            var face = pessoa.Faces.FirstOrDefault(f => !f.SyncError);

            if (face == null)
                throw new InvalidOperationException(
                    $"Pessoa {pessoa.Id} não possui face válida");

            return new TerminalRecordDto
            {
                PessoaId = pessoa.Id,
                Nome = pessoa.Nome,
                Documento = pessoa.Cpf,
                FaceTemplateBase64 = face.ToBase64(),
                PermitirAcesso = toten.PermiteTipo(pessoa.Tipo),
                DataSincronizacao = DateTime.UtcNow
            };
        }
    }
}