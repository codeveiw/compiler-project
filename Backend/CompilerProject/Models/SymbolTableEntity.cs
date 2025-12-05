// ========================================
// File: Models/SymbolTableEntry.cs
// ========================================
namespace CompilerProject.Models
{
    public class SymbolTableEntry
    {
        public string Name { get; set; }
        public string DataType { get; set; }
        public bool IsInitialized { get; set; }
        public int Scope { get; set; }
    }
}
