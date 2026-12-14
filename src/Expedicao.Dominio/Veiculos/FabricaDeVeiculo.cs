namespace Expedicao.Dominio.Veiculos;

public abstract class FabricaDeVeiculo
{
    public abstract TipoDeVeiculo Tipo { get; }

    public Veiculo Registrar(string placa)
    {
        GarantirPlacaPreenchida(placa);
        return CriarVeiculo(placa.Trim().ToUpperInvariant());
    }

    protected abstract Veiculo CriarVeiculo(string placa);

    private static void GarantirPlacaPreenchida(string placa)
    {
        if (string.IsNullOrWhiteSpace(placa))
            throw new PlacaInvalidaException();
    }
}

public sealed class FabricaDeCaminhaoGrande : FabricaDeVeiculo
{
    public override TipoDeVeiculo Tipo => TipoDeVeiculo.CaminhaoGrande;

    protected override Veiculo CriarVeiculo(string placa) => new CaminhaoGrande(placa);
}

public sealed class FabricaDeCaminhaoPequeno : FabricaDeVeiculo
{
    public override TipoDeVeiculo Tipo => TipoDeVeiculo.CaminhaoPequeno;

    protected override Veiculo CriarVeiculo(string placa) => new CaminhaoPequeno(placa);
}
