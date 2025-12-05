// ========================================
// File: Models/ParseTreeNode.cs
// ========================================
namespace CompilerProject.Models
{
    public class ParseTreeNode
    {
        public string Type { get; set; }
        public string Value { get; set; }
        public List<ParseTreeNode> Children { get; set; } = new List<ParseTreeNode>();
    }
}
