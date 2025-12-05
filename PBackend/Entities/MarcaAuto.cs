namespace PBackend.Entities
{
    /// <summary>
    /// Representa una marca de auto.
    /// </summary>
    public class MarcaAuto
    {
        /// <summary>
        /// Obtiene o establece el identificador único de la marca de auto.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Obtiene o establece el nombre de la marca de auto.
        /// </summary>
        public string Nombre { get; set; } = string.Empty;
    }
}
