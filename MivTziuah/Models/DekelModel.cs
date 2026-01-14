namespace MivTziuah.Models
{
    public class DekelModel
    {
        public string ModelName { get; set; }
        public string Coords { get; set; }
        public bool IsTamar { get; set; }

        public DekelModel(string modelName, string coords, bool isTamar)
        {
            ModelName = modelName;
            Coords = coords;
            IsTamar = isTamar;
        }
    }
}