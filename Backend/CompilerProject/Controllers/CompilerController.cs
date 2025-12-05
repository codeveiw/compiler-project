// ========================================
// File: Controllers/CompilerController.cs
// ========================================
using Microsoft.AspNetCore.Mvc;
using CompilerProject.Models;
using CompilerProject.Services;

namespace CompilerProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CompilerController : ControllerBase
    {
        private readonly CompilerService _compilerService;

        public CompilerController()
        {
            _compilerService = new CompilerService();
        }

        /// <summary>
        /// Compile source code and return all compilation phases results
        /// </summary>
        /// <param name="request">Source code to compile</param>
        /// <returns>Compilation result with all phases</returns>
        [HttpPost("compile")]
        public ActionResult<CompilationResult> Compile([FromBody] CompileRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.SourceCode))
                {
                    return BadRequest(new { error = "Source code cannot be empty" });
                }

                var result = _compilerService.CompileCode(request.SourceCode);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        /// <summary>
        /// Get only lexical analysis (tokens)
        /// </summary>
        [HttpPost("lexical")]
        public ActionResult<List<Token>> LexicalAnalysis([FromBody] CompileRequest request)
        {
            try
            {
                var tokens = _compilerService.LexicalAnalysis(request.SourceCode);
                return Ok(tokens);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        /// <summary>
        /// Health check endpoint
        /// </summary>
        [HttpGet("health")]
        public ActionResult<object> HealthCheck()
        {
            return Ok(new 
            { 
                status = "healthy", 
                timestamp = DateTime.UtcNow,
                message = "Compiler API is running"
            });
        }
    }
}