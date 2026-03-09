namespace Ajedrez.Backend
{
    public class TableroAjedrez
    {
        public void AnalizarConflictos(string entrada)
        {
            if (string.IsNullOrWhiteSpace(entrada)) return;

            List<Caballo> caballos = entrada.Split(',')
                .Select(c => new Caballo(c))
                .ToList();

            foreach (var principal in caballos)
            {
                List<string> conflictos = new List<string>();

                foreach (var otro in caballos)
                {
                    if (principal.TieneConflictoCon(otro))
                    {
                        conflictos.Add(otro.PosicionOriginal);
                    }
                }

                string mensajeConflictos = conflictos.Count > 0 
                    ? string.Join(", ", conflictos) 
                    : "ninguno";

                Console.WriteLine($"Analizando Caballo en {principal} => Conflicto con {mensajeConflictos}");
            }
        }
    }
}