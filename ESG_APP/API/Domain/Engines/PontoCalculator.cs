public static class PontoCalculator
{
    public static int CalcularPontos(decimal peso, string tipo)
    {
        return tipo switch
        {
            "Plastico" => (int)(peso * 10),
            "Vidro" => (int)(peso * 5),
            _ => (int)(peso * 3)
        };
    }
}