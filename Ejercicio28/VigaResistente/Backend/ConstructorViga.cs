using VigaResistente.Backend;

public class ConstructorViga
{
    public void Evaluar(string estructura)
    {
        if (string.IsNullOrEmpty(estructura)) return;

        var baseViga = new BaseSoporte(estructura[0]);
        if (baseViga.Capacidad == -1)
        {
            Console.WriteLine("La viga está mal construida!");
            return;
        }

        int pesoTotal = 0;
        int secuenciaActual = 0;
        bool ultimaFueConexion = false;

        for (int i = 1; i < estructura.Length; i++)
        {
            char token = estructura[i];

            if (token == '=')
            {
                var l = new Larguero();
                secuenciaActual = l.ObtenerPeso(secuenciaActual);
                pesoTotal += secuenciaActual;
                ultimaFueConexion = false;
            }
            else if (token == '*')
            {
                if (ultimaFueConexion) 
                {
                    Console.WriteLine("La viga está mal construida!");
                    return;
                }
                var c = new Conexion();
                pesoTotal += c.ObtenerPeso(secuenciaActual);
                secuenciaActual = 0; 
                ultimaFueConexion = true;
            }
            else
            {
                Console.WriteLine("La viga está mal construida!");
                return;
            }
        }

        if (pesoTotal <= baseViga.Capacidad)
            Console.WriteLine("La viga soporta el peso!");
        else
            Console.WriteLine("La viga NO soporta el peso!");
    }
}
