namespace FacialCDP.Domain.Entities;

public class Pessoa
{
    public int Id { get; private set; }
    public string Nome { get; private set; } = default!;
    public string? Cpf { get; private set; }
    public string Tipo { get; private set; } = default!;
    public DateTime? DataNascimento { get; private set; }

    public ICollection<Face> Faces { get; private set; } = new List<Face>();

    protected Pessoa() { }

    public bool PossuiFaceValida()
        => Faces.Any(f => !f.SyncError);

    public bool PodeSerSincronizada(
        Toten toten,
        bool bloquearMenores,
        DateTime dataAtual)
    {
        if (!PossuiFaceValida())
            return false;

        if (!toten.PermiteTipo(Tipo))
            return false;

        if (bloquearMenores && DataNascimento.HasValue)
        {
            var maioridade = dataAtual.AddYears(-18);
            if (DataNascimento > maioridade)
                return false;
        }

        return true;
    }
}

