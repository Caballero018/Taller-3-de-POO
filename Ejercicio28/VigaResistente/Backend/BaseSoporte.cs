namespace VigaResistente.Backend
{
    public class BaseSoporte
    {
        public int Capacidad { get; }
        public bool EsValida { get; }

        public BaseSoporte(char tipo)
        {
            EsValida = true;
            Capacidad = tipo switch
            {
                '%' => 10,
                '&' => 30,
                '#' => 90,
                _ => Invalidar()
            };
        }

        private int Invalidar()
        {
            return -1; 
        }
    }
}