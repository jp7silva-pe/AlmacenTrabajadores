using Microsoft.AspNetCore.Mvc;
using AlmacenTrabajadores.Data;
using AlmacenTrabajadores.Entities;
using AlmacenTrabajadores.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using AlmacenTrabajadores.Data;
using AlmacenTrabajadores.ViewModels;
using AlmacenTrabajadores.Entities;
using Microsoft.Win32;
using Microsoft.IdentityModel.Tokens;

namespace AlmacenTrabajadores.Controllers
{
    public class TrabajadoresController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _env;

        public TrabajadoresController(ApplicationDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        public IActionResult Index()
        {
            return View();
        }


        [HttpGet]
        public async Task<IActionResult> List(string? sexo)
        {
            var param = new SqlParameter("@Sexo", string.IsNullOrEmpty(sexo) ? (object)DBNull.Value : sexo);
            var list = await _db.Trabajadores
                                .FromSqlRaw("EXEC sp_ListarTrabajadores @Sexo", param)
                                .AsNoTracking()
                                .ToListAsync();

            return PartialView("_ListTable", list);
        }


        // GET para modal crear/editar, depende valor de id
        [HttpGet]
        public async Task<IActionResult> CrearOEditar(int? id)
        {
            if (id == null)
                return PartialView("_Form", new TrabajadorViewModel());

            var t = await _db.Trabajadores.FindAsync(id.Value);
            if (t == null) return NotFound();

            var vm = new TrabajadorViewModel
            {
                Id = t.Id,
                Nombres = t.Nombres,
                Apellidos = t.Apellidos,
                TipoDocumento = t.TipoDocumento,
                NumeroDocumento = t.NumeroDocumento,
                Sexo = t.Sexo,
                FechaNacimiento = t.FechaNacimiento,
                Foto = t.Foto,
                Direccion = t.Direccion
            };
            return PartialView("_Form", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Guardar(TrabajadorViewModel vm)
        {
            //Validar modelo
            if (!ModelState.IsValid)
                return PartialView("_Form", vm);

            //string fileName = null;
            string fileName = vm.Foto;
            int val = 0;

            try { 
                //Validar y guardar imagen si se adjunta
                if (vm.FotoFile != null && vm.FotoFile.Length > 0)
                {
                    var allowed = new[] { ".jpg", ".jpeg", ".png" };
                    var ext = Path.GetExtension(vm.FotoFile.FileName).ToLowerInvariant();

                    if (!allowed.Contains(ext))
                        ModelState.AddModelError("FotoFile", "Formato no permitido.");
                    if (vm.FotoFile.Length > 2 * 1024 * 1024)
                        ModelState.AddModelError("FotoFile", "Máx 2 MB.");

                    if (!ModelState.IsValid)
                        return PartialView("_Form", vm);

                    var uploads = Path.Combine(_env.WebRootPath, "images", "trabajadores");
                    if (!Directory.Exists(uploads))
                        Directory.CreateDirectory(uploads);

                    fileName = $"{Guid.NewGuid()}{ext}";
                    var filePath = Path.Combine(uploads, fileName);

                    using (var stream = System.IO.File.Create(filePath))
                    {
                        await vm.FotoFile.CopyToAsync(stream);
                    }

                    // eliminar la foto anterior si existía
                    if (!string.IsNullOrEmpty(vm.Foto))
                    {
                        var oldPath = Path.Combine(uploads, vm.Foto);
                        if (System.IO.File.Exists(oldPath))
                            System.IO.File.Delete(oldPath);
                    }
                }

                var parametros = new[]
                {
                    new SqlParameter("@Nombres", vm.Nombres),
                    new SqlParameter("@Apellidos", vm.Apellidos),
                    new SqlParameter("@TipoDocumento", vm.TipoDocumento),
                    new SqlParameter("@NumeroDocumento", vm.NumeroDocumento),
                    new SqlParameter("@Sexo", vm.Sexo),
                    new SqlParameter("@FechaNacimiento", vm.FechaNacimiento),
                    new SqlParameter("@Foto", (object)fileName ?? DBNull.Value),
                    new SqlParameter("@Direccion", vm.Direccion)
                };

                //Evaluamos para ejecutar SP según si es nuevo o edición
                if (vm.Id == 0)
                {
                    var sql = "EXEC sp_InsertarTrabajador @Nombres, @Apellidos, @TipoDocumento, @NumeroDocumento, @Sexo, @FechaNacimiento, @Foto, @Direccion";

                    await _db.Database.ExecuteSqlRawAsync(sql,parametros);
                }
                else
                {
                    val = 1;
                    var sql = "EXEC sp_ActualizarTrabajador @Id, @Nombres, @Apellidos, @TipoDocumento, @NumeroDocumento, @Sexo, @FechaNacimiento, @Foto, @Direccion";
                    var paramList = parametros.ToList();
                    paramList.Insert(0, new SqlParameter("@Id", vm.Id));

                    await _db.Database.ExecuteSqlRawAsync(sql, paramList);
                }

                return Json(new { success = true, message = (val == 0) ? "Trabajador registrado correctamente." : "Trabajador actualizado correctamente" });
            }
            catch (SqlException ex)
            {
                // Error SQL Server (SP no existe, error interno, etc.)
                return Json(new
                {
                    success = false,
                    message = $"Error de base de datos: {ex.Message}"
                });
            }
            catch (Exception ex)
            {
                // Otros errores
                return Json(new
                {
                    success = false,
                    message = $"Error inesperado: {ex.Message}"
                });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(int id)
        {
            try
            {
                var sql = "EXEC sp_EliminarTrabajador @Id";
                await _db.Database.ExecuteSqlRawAsync(sql, new SqlParameter("@Id", id));

                return Json(new { success = true, message = "Trabajador eliminado correctamente." });
            }
            catch (Exception ex)
            {
                // Captura cualquier error del SP
                return Json(new { success = false, message = ex.Message });
            }
        }


    }
}
