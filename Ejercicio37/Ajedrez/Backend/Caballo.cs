namespace Ajedrez.Backend
{
    public class Caballo
    {
        public string PosicionOriginal { get; }
        public int Columna { get; }
        public int Fila { get; }

        public Caballo(string coordenadas)
        {
            PosicionOriginal = coordenadas.Trim().ToUpper();
            Columna = PosicionOriginal[0] - 'A' + 1;
            Fila = int.Parse(PosicionOriginal[1].ToString());
        }

        public bool TieneConflictoCon(Caballo otro)
        {
            if (this == otro) return false;

            int diffCol = Math.Abs(this.Columna - otro.Columna);
            int diffFila = Math.Abs(this.Fila - otro.Fila);

            return (diffCol == 2 && diffFila == 1) || (diffCol == 1 && diffFila == 2);
        }

        public override string ToString() => PosicionOriginal;
    }
}
