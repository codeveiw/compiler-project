// ========================================
// File: Services/CompilerService.cs
// ========================================
using CompilerProject.Models;
using System.Text.RegularExpressions;

namespace CompilerProject.Services
{
    public class CompilerService
    {
        private readonly List<string> keywords = new List<string> 
        { 
            "int", "float", "double", "char", "string", "bool",
            "if", "else", "while", "for", "return", "void", "class"
        };

        private readonly List<string> operators = new List<string> 
        { 
            "+", "-", "*", "/", "=", "==", "!=", "<", ">", "<=", ">=", "&&", "||"
        };

        // ========================================
        // PHASE 1: Lexical Analysis (Scanner)
        // ========================================
        public List<Token> LexicalAnalysis(string sourceCode)
        {
            var tokens = new List<Token>();
            var lines = sourceCode.Split('\n');

            for (int lineNum = 0; lineNum < lines.Length; lineNum++)
            {
                string line = lines[lineNum];
                if (string.IsNullOrWhiteSpace(line)) continue;

                int column = 0;
                int i = 0;

                while (i < line.Length)
                {
                    // Skip whitespace
                    if (char.IsWhiteSpace(line[i]))
                    {
                        i++;
                        column++;
                        continue;
                    }

                    // Check for multi-character operators
                    if (i < line.Length - 1)
                    {
                        string twoChar = line.Substring(i, 2);
                        if (operators.Contains(twoChar))
                        {
                            tokens.Add(new Token 
                            { 
                                Type = "OPERATOR", 
                                Value = twoChar, 
                                Line = lineNum + 1, 
                                Column = column 
                            });
                            i += 2;
                            column += 2;
                            continue;
                        }
                    }

                    // Check for single character operators
                    if (operators.Contains(line[i].ToString()))
                    {
                        tokens.Add(new Token 
                        { 
                            Type = "OPERATOR", 
                            Value = line[i].ToString(), 
                            Line = lineNum + 1, 
                            Column = column 
                        });
                        i++;
                        column++;
                        continue;
                    }

                    // Check for numbers
                    if (char.IsDigit(line[i]))
                    {
                        string number = "";
                        int startCol = column;
                        while (i < line.Length && (char.IsDigit(line[i]) || line[i] == '.'))
                        {
                            number += line[i];
                            i++;
                            column++;
                        }
                        tokens.Add(new Token 
                        { 
                            Type = "NUMBER", 
                            Value = number, 
                            Line = lineNum + 1, 
                            Column = startCol 
                        });
                        continue;
                    }

                    // Check for identifiers and keywords
                    if (char.IsLetter(line[i]) || line[i] == '_')
                    {
                        string identifier = "";
                        int startCol = column;
                        while (i < line.Length && (char.IsLetterOrDigit(line[i]) || line[i] == '_'))
                        {
                            identifier += line[i];
                            i++;
                            column++;
                        }

                        string tokenType = keywords.Contains(identifier) ? "KEYWORD" : "IDENTIFIER";
                        tokens.Add(new Token 
                        { 
                            Type = tokenType, 
                            Value = identifier, 
                            Line = lineNum + 1, 
                            Column = startCol 
                        });
                        continue;
                    }

                    // Special characters
                    switch (line[i])
                    {
                        case ';':
                            tokens.Add(new Token { Type = "SEMICOLON", Value = ";", Line = lineNum + 1, Column = column });
                            break;
                        case '(':
                            tokens.Add(new Token { Type = "LPAREN", Value = "(", Line = lineNum + 1, Column = column });
                            break;
                        case ')':
                            tokens.Add(new Token { Type = "RPAREN", Value = ")", Line = lineNum + 1, Column = column });
                            break;
                        case '{':
                            tokens.Add(new Token { Type = "LBRACE", Value = "{", Line = lineNum + 1, Column = column });
                            break;
                        case '}':
                            tokens.Add(new Token { Type = "RBRACE", Value = "}", Line = lineNum + 1, Column = column });
                            break;
                        case ',':
                            tokens.Add(new Token { Type = "COMMA", Value = ",", Line = lineNum + 1, Column = column });
                            break;
                    }

                    i++;
                    column++;
                }
            }

            return tokens;
        }

        // ========================================
        // PHASE 2: Syntax Analysis (Parser)
        // ========================================
        public ParseTreeNode SyntaxAnalysis(List<Token> tokens)
        {
            var root = new ParseTreeNode 
            { 
                Type = "PROGRAM", 
                Value = "root" 
            };

            int i = 0;
            while (i < tokens.Count)
            {
                // Variable Declaration: int x = 10;
                if (tokens[i].Type == "KEYWORD" && IsDataType(tokens[i].Value))
                {
                    var declaration = ParseDeclaration(tokens, ref i);
                    if (declaration != null)
                    {
                        root.Children.Add(declaration);
                    }
                }
                else
                {
                    i++;
                }
            }

            return root;
        }

        private bool IsDataType(string value)
        {
            return value == "int" || value == "float" || value == "double" || 
                   value == "char" || value == "string" || value == "bool";
        }

        private ParseTreeNode ParseDeclaration(List<Token> tokens, ref int i)
        {
            var declaration = new ParseTreeNode 
            { 
                Type = "DECLARATION", 
                Value = tokens[i].Value 
            };

            i++; // Move to identifier

            if (i < tokens.Count && tokens[i].Type == "IDENTIFIER")
            {
                var identifier = new ParseTreeNode 
                { 
                    Type = "IDENTIFIER", 
                    Value = tokens[i].Value 
                };
                declaration.Children.Add(identifier);
                i++;

                // Check for assignment
                if (i < tokens.Count && tokens[i].Value == "=")
                {
                    var assignment = new ParseTreeNode 
                    { 
                        Type = "ASSIGNMENT", 
                        Value = "=" 
                    };
                    i++; // Move past =

                    // Build expression tree
                    var expression = ParseExpression(tokens, ref i);
                    assignment.Children.Add(expression);
                    declaration.Children.Add(assignment);
                }

                // Skip semicolon
                if (i < tokens.Count && tokens[i].Type == "SEMICOLON")
                {
                    i++;
                }
            }

            return declaration;
        }

        private ParseTreeNode ParseExpression(List<Token> tokens, ref int i)
        {
            var expression = new ParseTreeNode 
            { 
                Type = "EXPRESSION", 
                Value = "expr" 
            };

            while (i < tokens.Count && tokens[i].Type != "SEMICOLON")
            {
                var exprNode = new ParseTreeNode 
                { 
                    Type = tokens[i].Type, 
                    Value = tokens[i].Value 
                };
                expression.Children.Add(exprNode);
                i++;
            }

            return expression;
        }

        // ========================================
        // PHASE 3: Semantic Analysis
        // ========================================
        public (Dictionary<string, SymbolTableEntry>, List<string>) SemanticAnalysis(ParseTreeNode parseTree)
        {
            var symbolTable = new Dictionary<string, SymbolTableEntry>();
            var errors = new List<string>();

            AnalyzeNode(parseTree, symbolTable, errors, 0);

            return (symbolTable, errors);
        }

        private void AnalyzeNode(ParseTreeNode node, Dictionary<string, SymbolTableEntry> symbolTable, 
                                 List<string> errors, int scope)
        {
            if (node.Type == "DECLARATION")
            {
                string dataType = node.Value;
                string identifier = node.Children[0].Value;

                // Check for redeclaration
                if (symbolTable.ContainsKey(identifier))
                {
                    errors.Add($"Error at line {node.Children[0].Value}: Variable '{identifier}' is already declared");
                }
                else
                {
                    var entry = new SymbolTableEntry
                    {
                        Name = identifier,
                        DataType = dataType,
                        IsInitialized = node.Children.Count > 1,
                        Scope = scope
                    };
                    symbolTable[identifier] = entry;

                    // Check if variables in expression are declared
                    if (node.Children.Count > 1)
                    {
                        var assignment = node.Children[1];
                        if (assignment.Children.Count > 0)
                        {
                            CheckExpression(assignment.Children[0], symbolTable, errors);
                        }
                    }
                }
            }

            foreach (var child in node.Children)
            {
                AnalyzeNode(child, symbolTable, errors, scope);
            }
        }

        private void CheckExpression(ParseTreeNode expression, Dictionary<string, SymbolTableEntry> symbolTable, 
                                     List<string> errors)
        {
            foreach (var node in expression.Children)
            {
                if (node.Type == "IDENTIFIER" && !symbolTable.ContainsKey(node.Value))
                {
                    errors.Add($"Error: Variable '{node.Value}' used before declaration");
                }
            }
        }

        // ========================================
        // PHASE 4: Intermediate Code Generation (Three Address Code)
        // ========================================
        public List<string> IntermediateCodeGeneration(ParseTreeNode parseTree)
        {
            var threeAddressCode = new List<string>();
            int tempCounter = 0;

            GenerateCodeForNode(parseTree, threeAddressCode, ref tempCounter);

            return threeAddressCode;
        }

        private void GenerateCodeForNode(ParseTreeNode node, List<string> code, ref int tempCounter)
        {
            if (node.Type == "DECLARATION" && node.Children.Count > 1)
            {
                string identifier = node.Children[0].Value;
                var assignment = node.Children[1];

                if (assignment.Children.Count > 0)
                {
                    var expression = assignment.Children[0];
                    string result = GenerateExpressionCode(expression, code, ref tempCounter);
                    code.Add($"{identifier} = {result}");
                }
            }

            foreach (var child in node.Children)
            {
                GenerateCodeForNode(child, code, ref tempCounter);
            }
        }

        private string GenerateExpressionCode(ParseTreeNode expression, List<string> code, ref int tempCounter)
        {
            var tokens = expression.Children;

            if (tokens.Count == 1)
            {
                return tokens[0].Value;
            }

            // Handle operator precedence (* / before + -)
            for (int i = 0; i < tokens.Count; i++)
            {
                if (tokens[i].Value == "*" || tokens[i].Value == "/")
                {
                    if (i > 0 && i < tokens.Count - 1)
                    {
                        string temp = $"t{tempCounter++}";
                        code.Add($"{temp} = {tokens[i - 1].Value} {tokens[i].Value} {tokens[i + 1].Value}");
                        return temp;
                    }
                }
            }

            // Handle addition and subtraction
            for (int i = 0; i < tokens.Count; i++)
            {
                if (tokens[i].Value == "+" || tokens[i].Value == "-")
                {
                    if (i > 0 && i < tokens.Count - 1)
                    {
                        string temp = $"t{tempCounter++}";
                        code.Add($"{temp} = {tokens[i - 1].Value} {tokens[i].Value} {tokens[i + 1].Value}");
                        return temp;
                    }
                }
            }

            return tokens[0].Value;
        }

        // ========================================
        // PHASE 5: Code Optimization
        // ========================================
        public (List<string>, List<string>) CodeOptimization(List<string> intermediateCode)
        {
            var optimized = new List<string>(intermediateCode);
            var log = new List<string>();

            // Constant Folding
            PerformConstantFolding(optimized, log);

            // Copy Propagation
            PerformCopyPropagation(optimized, log);

            return (optimized, log);
        }

        private void PerformConstantFolding(List<string> code, List<string> log)
        {
            for (int i = 0; i < code.Count; i++)
            {
                var match = Regex.Match(code[i], @"(\w+)\s*=\s*(\d+\.?\d*)\s*([+\-*/])\s*(\d+\.?\d*)");
                if (match.Success)
                {
                    string target = match.Groups[1].Value;
                    double left = double.Parse(match.Groups[2].Value);
                    string op = match.Groups[3].Value;
                    double right = double.Parse(match.Groups[4].Value);

                    double result = op switch
                    {
                        "+" => left + right,
                        "-" => left - right,
                        "*" => left * right,
                        "/" => right != 0 ? left / right : 0,
                        _ => 0
                    };

                    code[i] = $"{target} = {result}";
                    log.Add($"Constant Folding: {left} {op} {right} = {result}");
                }
            }
        }

        private void PerformCopyPropagation(List<string> code, List<string> log)
        {
            var copies = new Dictionary<string, string>();

            for (int i = 0; i < code.Count; i++)
            {
                var match = Regex.Match(code[i], @"(\w+)\s*=\s*(\w+)$");
                if (match.Success)
                {
                    string target = match.Groups[1].Value;
                    string source = match.Groups[2].Value;
                    copies[target] = source;
                }
            }
        }

        // ========================================
        // PHASE 6: Target Code Generation (Assembly-like)
        // ========================================
        public List<string> TargetCodeGeneration(List<string> optimizedCode)
        {
            var assemblyCode = new List<string>
            {
                "; Assembly-like Target Code",
                "; Generated by C# Compiler Project",
                "; Date: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                ""
            };

            foreach (var line in optimizedCode)
            {
                var parts = line.Split('=');
                if (parts.Length == 2)
                {
                    string target = parts[0].Trim();
                    string value = parts[1].Trim();

                    GenerateAssemblyForStatement(target, value, assemblyCode);
                }
            }

            assemblyCode.Add("");
            assemblyCode.Add("HALT  ; End of program");
            return assemblyCode;
        }

        private void GenerateAssemblyForStatement(string target, string value, List<string> assembly)
        {
            // Simple number assignment
            if (Regex.IsMatch(value, @"^\d+\.?\d*$"))
            {
                assembly.Add($"MOV {target}, {value}");
                return;
            }

            // Arithmetic operation
            var opMatch = Regex.Match(value, @"(\w+)\s*([+\-*/])\s*(\w+)");
            if (opMatch.Success)
            {
                string left = opMatch.Groups[1].Value;
                string op = opMatch.Groups[2].Value;
                string right = opMatch.Groups[3].Value;

                string instruction = op switch
                {
                    "+" => "ADD",
                    "-" => "SUB",
                    "*" => "MUL",
                    "/" => "DIV",
                    _ => "MOV"
                };

                assembly.Add($"LOAD R1, {left}");
                assembly.Add($"LOAD R2, {right}");
                assembly.Add($"{instruction} R1, R2");
                assembly.Add($"STORE {target}, R1");
                return;
            }

            // Variable assignment
            assembly.Add($"LOAD R1, {value}");
            assembly.Add($"STORE {target}, R1");
        }

        // ========================================
        // Main Compilation Method
        // ========================================
        public CompilationResult CompileCode(string sourceCode)
        {
            var result = new CompilationResult();

            try
            {
                // Phase 1: Lexical Analysis
                result.Tokens = LexicalAnalysis(sourceCode);

                // Phase 2: Syntax Analysis
                result.ParseTree = SyntaxAnalysis(result.Tokens);

                // Phase 3: Semantic Analysis
                var (symbolTable, errors) = SemanticAnalysis(result.ParseTree);
                result.SymbolTable = symbolTable;
                result.SemanticErrors = errors;

                // Phase 4: Intermediate Code Generation
                result.IntermediateCode = IntermediateCodeGeneration(result.ParseTree);

                // Phase 5: Code Optimization
                var (optimized, log) = CodeOptimization(result.IntermediateCode);
                result.OptimizedCode = optimized;
                result.OptimizationLog = log;

                // Phase 6: Target Code Generation
                result.TargetCode = TargetCodeGeneration(result.OptimizedCode);
            }
            catch (Exception ex)
            {
                result.SemanticErrors = new List<string> { $"Compilation Error: {ex.Message}" };
            }

            return result;
        }
    }
}