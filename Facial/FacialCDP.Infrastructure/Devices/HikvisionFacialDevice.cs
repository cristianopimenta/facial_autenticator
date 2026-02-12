using FacialCDP.Application.DTOs.Devices;
using FacialCDP.Application.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace FacialCDP.Infrastructure.Devices
{
    public sealed class HikvisionFacialDevice : IFacialDevice
    {
        private readonly HikvisionHttpClient _client;
        private readonly ILogger<HikvisionFacialDevice> _logger;

        public HikvisionFacialDevice(HikvisionHttpClient client, ILogger<HikvisionFacialDevice> logger)
        {
            _client = client;
            _logger = logger;
        }

        public async Task EnviarPessoaAsync(TerminalRecordDto record)
        {
            _logger.LogInformation(
                "Enviando pessoa {PessoaId} - {Nome} para o device",
                record.PessoaId,
                record.Nome);

            // MOCK — aqui depois entra HTTP / SDK Hikvision
            await Task.Delay(100);
            await CriarOuAtualizarUsuario(record);
            await EnviarFace(record);
        }

        private async Task CriarOuAtualizarUsuario(TerminalRecordDto record)
        {
            var xml = new XElement("UserInfo",
                new XElement("employeeNo", record.PessoaId),
                new XElement("name", record.Nome),
                new XElement("userType", "normal"),
                new XElement("Valid",
                    new XElement("enable", "true")
                ),
                new XElement("doorRight", record.PermitirAcesso ? "1" : "0")
            );

            var content = new StringContent(xml.ToString(), Encoding.UTF8, "application/xml");

            var response = await _client.Client.PostAsync(
                "/ISAPI/AccessControl/UserInfo/Record",
                content);

            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync();
                _logger.LogError("Erro ao criar usuário {Id}: {Body}", record.PessoaId, body);
                throw new Exception("Erro Hikvision UserInfo");
            }
        }

        private async Task EnviarFace(TerminalRecordDto record)
        {
            var xml = new XElement("FaceDataRecord",
                new XElement("employeeNo", record.PessoaId),
                new XElement("faceData", record.FaceTemplateBase64)
            );

            var content = new StringContent(xml.ToString(), Encoding.UTF8, "application/xml");

            var response = await _client.Client.PostAsync(
                "/ISAPI/Intelligent/FDLib/FaceDataRecord",
                content);

            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync();
                _logger.LogError("Erro ao enviar face {Id}: {Body}", record.PessoaId, body);
                throw new Exception("Erro Hikvision FaceData");
            }
        }

        public async Task RemoverPessoaAsync(int pessoaId)
        {
            _logger.LogInformation(
                "Removendo pessoa {PessoaId} do device",
                pessoaId);

            await Task.Delay(50);
        }

        public async Task<bool> EstaOnlineAsync()
        {
            var response = await _client.Client.GetAsync("/ISAPI/System/status");
            return response.IsSuccessStatusCode;

           // await Task.Delay(20);
           // return true; // MOCK
        }

        public async Task SincronizarPessoaAsync(TerminalRecordDto pessoa)
        {
            ArgumentNullException.ThrowIfNull(pessoa);
            // SDK Hikvision ou API REST
        }
    }
}
