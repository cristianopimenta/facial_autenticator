using System;
using System.Collections.Generic;
using System.Text;

namespace FacialCDP.Application.Interfaces
{
    public interface IFacialDeviceFactory
    {
        IFacialDevice Criar(string tipo);
    }
}
