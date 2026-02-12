using FacialCDP.Application.DTOs.Devices;
using FacialCDP.Application.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace FacialCDP.Infrastructure.Devices
{
    public sealed class ControlIdFacialDevice : IFacialDevice
    {
        private readonly ControlIdHttpClient _client;
        private readonly ILogger<ControlIdFacialDevice> _logger;

        public ControlIdFacialDevice(
            ControlIdHttpClient client,
            ILogger<ControlIdFacialDevice> logger)
        {
            _client = client;
            _logger = logger;
        }

        public async Task<bool> EstaOnlineAsync()
        {
            var response = await _client.Client.GetAsync("/ping");
            return response.IsSuccessStatusCode;
        }

        public async Task EnviarPessoaAsync(TerminalRecordDto record)
        {
            await CriarOuAtualizarUsuario(record);
            await EnviarFace(record);
        }

        private async Task CriarOuAtualizarUsuario(TerminalRecordDto record)
        {
            var payload = new
            {
                id = record.PessoaId,
                name = record.Nome,
                registration = record.Documento,
                enabled = record.PermitirAcesso
            };

            var content = new StringContent(
                JsonSerializer.Serialize(payload),
                Encoding.UTF8,
                "application/json");

            var response = await _client.Client.PostAsync("/users", content);

            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync();
                _logger.LogError("Erro Control iD usuário {Id}: {Body}", record.PessoaId, body);
                throw new Exception("Erro Control iD User");
            }
        }

        private async Task EnviarFace(TerminalRecordDto record)
        {
            var payload = new
            {
                user_id = record.PessoaId,
                face = record.FaceTemplateBase64
            };

            var content = new StringContent(
                JsonSerializer.Serialize(payload),
                Encoding.UTF8,
                "application/json");

            var response = await _client.Client.PostAsync("/faces", content);

            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync();
                _logger.LogError("Erro Control iD face {Id}: {Body}", record.PessoaId, body);
                throw new Exception("Erro Control iD Face");
            }
        }

        private async Task<HttpResponseMessage> SendAsync(
  string url,
  HttpContent content)
        {
            _logger.LogInformation("➡️ ControlId REQUEST {Url}", url);

            var response = await _client.Client.PostAsync(url, content);

            var body = await response.Content.ReadAsStringAsync();

            _logger.LogInformation(
                "⬅️ ControlId RESPONSE {Status} {Body}",
                response.StatusCode,
                body);

            return response;
        }

        public Task RemoverPessoaAsync(int pessoaId)
        {
            throw new NotImplementedException();
        }

        public Task SincronizarPessoaAsync(TerminalRecordDto pessoa)
        {
            throw new NotImplementedException();
        }      
    }
}
