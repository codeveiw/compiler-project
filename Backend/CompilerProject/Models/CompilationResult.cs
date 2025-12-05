// ========================================
// File: Models/CompilationResult.cs
// ========================================
namespace CompilerProject.Models
{
    public class CompilationResult
    {
        public List<Token> Tokens { get; set; }
        public ParseTreeNode ParseTree { get; set; }
        public Dictionary<string, SymbolTableEntry> SymbolTable { get; set; }
        public List<string> SemanticErrors { get; set; }
        public List<string> IntermediateCode { get; set; }
        public List<string> OptimizedCode { get; set; }
        public List<string> OptimizationLog { get; set; }
        public List<string> TargetCode { get; set; }
    }
}