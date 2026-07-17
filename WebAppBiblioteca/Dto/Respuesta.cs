namespace WebAppBiblioteca.Dto
{
    public class Respuesta
    {
        public int Status {  get; set; }
        public bool isSucces {  get; set; }
        public string StatusMessage { get; set; } = string.Empty;
        public Object Value { get; set; }
    }
}
