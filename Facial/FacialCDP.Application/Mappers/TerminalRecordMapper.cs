using FacialCDP.Application.DTOs.Devices;
using FacialCDP.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace FacialCDP.Application.Mappers
{
    public static class TerminalRecordMapper
    {
        public static TerminalRecordDto ToTerminalRecord(Pessoa pessoa)
        {
            return new TerminalRecordDto
            {
                PessoaId = pessoa.Id,
                Nome = pessoa.Nome,
                Documento = pessoa.Cpf,
                DataSincronizacao = DateTime.Now,
                FaceTemplateBase64 = "",
                PermitirAcesso = true
            };
        }
    }
}
