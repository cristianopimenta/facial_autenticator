using FacialCDP.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace FacialCDP.Infrastructure.Devices
{
    public sealed class FacialDeviceFactory : IFacialDeviceFactory
    {
        private readonly IServiceProvider _provider;

        public FacialDeviceFactory(IServiceProvider provider)
        {
            _provider = provider;
        }

        public IFacialDevice Criar(string tipo) =>
            tipo.ToLower() switch
            {
                "hikvision" => _provider.GetRequiredService<HikvisionFacialDevice>(),
                "controlid" => _provider.GetRequiredService<ControlIdFacialDevice>(),
                _ => throw new NotSupportedException($"Device {tipo} não suportado")
            };
    }
}
