using Compartilhado;

namespace Expedicao.Dominio.Veiculos;

public abstract class Veiculo(string placa) : IEntidade
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Placa { get; } = placa;
    public bool EmUso { get; private set; }

    public abstract string Modelo { get; }
    public abstract decimal CapacidadeKg { get; }

    public bool Suporta(decimal pesoKg) => pesoKg <= CapacidadeKg;

    internal void GarantirQueEstaLivre()
    {
        if (EmUso)
            throw new VeiculoEmUsoException(this);
    }

    internal void Reservar()
    {
        GarantirQueEstaLivre();
        EmUso = true;
    }

    internal void Liberar() => EmUso = false;
}
