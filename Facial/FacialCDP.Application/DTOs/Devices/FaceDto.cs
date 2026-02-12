using System;
using System.Collections.Generic;
using System.Text;

namespace FacialCDP.Application.DTOs.Devices
{
    public sealed class FaceDto
    {
        public int FaceId { get; init; }
        public byte[] Template { get; init; } = [];
    }
}
