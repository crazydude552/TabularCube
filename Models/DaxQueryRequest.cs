namespace TabularCube.Models
{
    public class DaxQueryRequest
    {
        public string Query { get; set; }
        public string Server { get; set; } // e.g., "localhost:51348"
    }
}
