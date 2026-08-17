using productosss.Data;
using productosss.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace productosss.Controllers
{
    public class ProductosController : Controller
    {
        private readonly AppDbContext _context;

        public ProductosController(AppDbContext context)
        {
            _context = context;
        }

        // Vista única: lista + formulario (crear / editar)
        public async Task<IActionResult> Index(int? id)
        {
            ViewBag.Productos = await _context.Productos.OrderBy(p => p.Nombre).ToListAsync();

            if (id.HasValue)
            {
                var producto = await _context.Productos.FindAsync(id.Value);
                if (producto == null)
                {
                    return NotFound();
                }

                ViewBag.EsEdicion = true;
                return View(producto);
            }

            ViewBag.EsEdicion = false;
            return View(new Producto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Guardar(Producto producto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Productos = await _context.Productos.OrderBy(p => p.Nombre).ToListAsync();
                ViewBag.EsEdicion = producto.Id > 0;
                return View("Index", producto);
            }

            if (producto.Id == 0)
            {
                _context.Productos.Add(producto);
                TempData["Mensaje"] = "Producto creado correctamente.";
            }
            else
            {
                var existente = await _context.Productos.FindAsync(producto.Id);
                if (existente == null)
                {
                    return NotFound();
                }

                existente.Nombre = producto.Nombre;
                existente.Codigo = producto.Codigo;
                existente.Cantidad = producto.Cantidad;
                existente.Precio = producto.Precio;
                TempData["Mensaje"] = "Producto actualizado correctamente.";
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto != null)
            {
                _context.Productos.Remove(producto);
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Producto eliminado correctamente.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
