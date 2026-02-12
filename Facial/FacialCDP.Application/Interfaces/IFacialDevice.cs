using FacialCDP.Application.DTOs.Devices;
using System;
using System.Collections.Generic;
using System.Text;

namespace FacialCDP.Application.Interfaces
{
    public interface IFacialDevice
    {
        Task EnviarPessoaAsync(TerminalRecordDto record);
        Task RemoverPessoaAsync(int pessoaId);
        Task<bool> EstaOnlineAsync();

        Task SincronizarPessoaAsync(TerminalRecordDto pessoa);
    }
}
