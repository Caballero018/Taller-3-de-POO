namespace VigaResistente.Backend
{
    public abstract class ComponenteViga 
    {
        public abstract int ObtenerPeso(int acumuladoSecuencia);
    }

    public class Larguero : ComponenteViga
    {
        public override int ObtenerPeso(int acumuladoSecuencia) => acumuladoSecuencia + 1;
    }

    public class Conexion : ComponenteViga
    {
        public override int ObtenerPeso(int acumuladoSecuencia) => acumuladoSecuencia * 2;
    }
}
