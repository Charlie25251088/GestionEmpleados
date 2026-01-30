using GestionEmpleados.Models;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GestionEmpleados.Controllers
{
    public class EmpleadosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmpleadosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Empleados
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Empleados.Include(e => e.Departamento);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Empleados/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var empleado = await _context.Empleados
                .Include(e => e.Departamento)
                .FirstOrDefaultAsync(m => m.empleado_id == id);
            if (empleado == null)
            {
                return NotFound();
            }

            return View(empleado);
        }

        // GET: Empleados/Create
        public IActionResult Create()
        {
            ViewData["departamento_id"] = new SelectList(
                _context.Departamentos,
                "departamento_id",
                "nombre"
            );

            return View();
        }


        // POST: Empleados/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        public IActionResult Create(Empleado empleado)
        {
            _context.Empleados.Add(empleado);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }


        // GET: Empleados/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var empleado = await _context.Empleados.FindAsync(id);
            if (empleado == null)
                return NotFound();

            ViewData["departamento_id"] = new SelectList(
                _context.Departamentos,
                "departamento_id",
                "nombre",
                empleado.departamento_id
            );

            return View(empleado);
        }


        // POST: Empleados/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditPost(Empleado empleado)
        {
            var empleadoBD = _context.Empleados
                .FirstOrDefault(e => e.empleado_id == empleado.empleado_id);

            if (empleadoBD == null)
                return NotFound();

            empleadoBD.nombre = empleado.nombre;
            empleadoBD.apellido = empleado.apellido;
            empleadoBD.email = empleado.email;
            empleadoBD.telefono = empleado.telefono;
            empleadoBD.departamento_id = empleado.departamento_id;

            _context.SaveChanges();

            return RedirectToAction("Index");
        }





        // GET: Empleados/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var empleado = await _context.Empleados
                .Include(e => e.Departamento)
                .FirstOrDefaultAsync(m => m.empleado_id == id);
            if (empleado == null)
            {
                return NotFound();
            }

            return View(empleado);
        }

        // POST: Empleados/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var empleado = await _context.Empleados.FindAsync(id);
            if (empleado != null)
            {
                _context.Empleados.Remove(empleado);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EmpleadoExists(int id)
        {
            return _context.Empleados.Any(e => e.empleado_id == id);
        }
    }
}
