using FacialCDP.Application.Interfaces;
using FacialCDP.Application.Mappers;

namespace FacialCDP.Application.UseCases
{
    public class SincronizarFacialUseCase
    {
        private readonly IPessoaRepository _pessoaRepo;
        private readonly ITotenRepository _totenRepo;
        private readonly IFacialDevice _device;
        private readonly IFacialDeviceFactory _deviceFactory;
        
   

        public async Task ExecuteAsync(int totenId)
        {
            var toten = await _totenRepo.GetByIdAsync(totenId);
            var pessoas = await _pessoaRepo.GetPessoasComFaceAsync();
            var devfacial = _deviceFactory.Criar(toten.Tipo);


            foreach (var pessoa in pessoas)
            {
                if (!pessoa.PodeSerSincronizada(toten, true,DateTime.UtcNow))
                {
                    return;
                }
                var record = pessoa.ToTerminalRecord(toten);
                var _device = _deviceFactory.Criar(toten.Tipo);
                await _device.EnviarPessoaAsync(record);
                 
            }
        }
    }
}
