using FacialCDP.Domain.Entities;

namespace FacialCDP.Application.Interfaces;

public interface IPessoaRepository
{
    Task<IReadOnlyList<Pessoa>> GetPessoasComFaceAsync();

    Task<Pessoa?> GetByIdAsync(int id);

    Task AtualizarAsync(Pessoa pessoa);
}
