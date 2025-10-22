using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiendaShared;
using TiendaShared.Models;
using TiendaWeb.Data;
using System.Linq;
using System.Text.RegularExpressions;

namespace TiendaWeb.Controllers
{
    [ApiController] // Indica que este controlador es de tipo API
    [Route("api/[controller]")] // Define la ruta base: /api/productos
    public class ProductosController : ControllerBase
    {
        private readonly TiendaContext _context;

        // Inyección del DbContext para poder acceder a la base de datos
        public ProductosController(TiendaContext context)
        {
            _context = context;
        }

        // ============================================================
        // GET: /api/productos
        // Devuelve la lista completa de productos
        // ============================================================
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Producto>>> GetProductos()
        {
            var productos = await _context.Productos.ToListAsync(); // Trae todos los productos
            return Ok(productos); // Retorna 200 OK con la lista
        }

        // ============================================================
        // GET: /api/productos/{id}
        // Devuelve un producto específico por su Id
        // ============================================================
        [HttpGet("{id}")]
        public async Task<ActionResult<Producto>> GetProducto(int id)
        {
            var producto = await _context.Productos.FindAsync(id); // Busca el producto por Id

            if (producto == null)
            {
                return NotFound(); // Retorna 404 si no existe
            }

            return Ok(producto); // Retorna 200 OK con el producto
        }

        // ============================================================
        // POST: /api/productos
        // Crea un nuevo producto en la base de datos con validaciones
        // ============================================================
        [HttpPost]
        public async Task<ActionResult<Producto>> PostProducto([FromBody] Producto producto)
        {
            // ====================================================
            // Validaciones manuales para garantizar que aparezcan errores
            // ====================================================

            // Validar nombre: obligatorio y al menos una letra
            if (string.IsNullOrWhiteSpace(producto.Nombre))
                ModelState.AddModelError("nombre", "El nombre es obligatorio");
            else if (!Regex.IsMatch(producto.Nombre, @"[A-Za-z]"))
                ModelState.AddModelError("nombre", "El nombre debe contener al menos una letra");

            // Validar precio
            if (producto.Precio <= 0 || producto.Precio > 10000)
                ModelState.AddModelError("precio", "El precio debe ser entre 0.01 y 10000");

            // Validar stock
            if (producto.Stock < 0)
                ModelState.AddModelError("stock", "El stock no puede ser negativo");

            // ====================================================
            // Retornar errores si existen
            // ====================================================
            if (!ModelState.IsValid)
            {
                var errores = ModelState
                    .Where(ms => ms.Value.Errors.Count > 0)
                    .ToDictionary(
                        kv => kv.Key.ToLower(), // nombre del campo en minúscula
                        kv => kv.Value.Errors.Select(e => e.ErrorMessage).FirstOrDefault()
                    );

                return BadRequest(new { errors = errores });
            }

            // ====================================================
            // Guardar producto en la base de datos
            // ====================================================
            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProducto), new { id = producto.Id }, producto);
        }
    }
}
