namespace Expedicao.Dominio.Veiculos;

public sealed class CaminhaoGrande(string placa) : Veiculo(placa)
{
    public override string Modelo => "Caminhão grande";
    public override decimal CapacidadeKg => 14_000m;
}

public sealed class CaminhaoPequeno(string placa) : Veiculo(placa)
{
    public override string Modelo => "Caminhão pequeno";
    public override decimal CapacidadeKg => 3_500m;
}
