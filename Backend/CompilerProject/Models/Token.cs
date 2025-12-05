// ========================================
// File: Models/Token.cs
// ========================================
namespace CompilerProject.Models
{
    public class Token
    {
        public string Type { get; set; }
        public string Value { get; set; }
        public int Line { get; set; }
        public int Column { get; set; }
    }
}