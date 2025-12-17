using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using SalarioPlus.Models;
using SalarioPlus.ViewModels;

// ✅ PDF
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace SalarioPlus.Controllers
{
    public class DesprendiblesController : Controller
    {
        private readonly BdSalarioplusContext _context;

        public DesprendiblesController(BdSalarioplusContext context)
        {
            _context = context;
        }

        // =========================================================
        // INDEX (EMPRESA) + FILTROS
        // /Desprendibles/Index?desde=2025-12-01&hasta=2025-12-16&documento=1023
        // =========================================================
        [HttpGet]
        public async Task<IActionResult> Index(DateTime? desde, DateTime? hasta, string? documento)
        {
            var idEmpresa = HttpContext.Session.GetInt32("IdEmpresa");
            if (idEmpresa == null)
                return RedirectToAction("Index", "Login");

            var query = _context.Desprendibles
                .Include(d => d.IdempleadoNavigation)
                .Where(d => d.IdempleadoNavigation != null &&
                            d.IdempleadoNavigation.Idempresa == idEmpresa.Value)
                .AsNoTracking();

            // ✅ Fechas (hasta incluye el día completo)
            if (desde.HasValue)
            {
                var d0 = desde.Value.Date;
                query = query.Where(x => x.FechaEnvio >= d0);
            }

            if (hasta.HasValue)
            {
                var h1 = hasta.Value.Date.AddDays(1);
                query = query.Where(x => x.FechaEnvio < h1);
            }

            // ✅ Documento (OPCIONAL) - EXACTO
            if (!string.IsNullOrWhiteSpace(documento))
            {
                var doc = new string(documento.Trim().Where(char.IsDigit).ToArray()); // lo que escribió el usuario

                if (!string.IsNullOrWhiteSpace(doc))
                {
                    query = query.Where(x =>
                        x.IdempleadoNavigation != null &&
                        x.IdempleadoNavigation.Documento != null &&
                        x.IdempleadoNavigation.Documento
                            .Replace(".", "")
                            .Replace("-", "")
                            .Replace(" ", "")
                        == doc
                    );
                }
            }


            var lista = await query
                .OrderByDescending(d => d.FechaEnvio)
                .ToListAsync();

            ViewBag.Desde = desde?.ToString("yyyy-MM-dd");
            ViewBag.Hasta = hasta?.ToString("yyyy-MM-dd");
            ViewBag.Documento = documento ?? "";

            return View(lista);
        }



        // =========================================================
        // DETAILS (EMPRESA / EMPLEADO)
        // =========================================================
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var desprendible = await _context.Desprendibles
                .Include(d => d.IdempleadoNavigation)
                    .ThenInclude(e => e.IdempresaNavigation)
                .Include(d => d.DetalleDesprendibles)
                    .ThenInclude(det => det.IdhaberNavigation)
                .FirstOrDefaultAsync(d => d.Iddesprendible == id);

            if (desprendible == null)
                return NotFound();

            var vm = new DesprendibleEmpleadoViewModel
            {
                IdDesprendible = desprendible.Iddesprendible,
                Periodo = desprendible.Periodo,
                FechaEnvio = desprendible.FechaEnvio,
                NombreEmpleado = desprendible.IdempleadoNavigation?.Nombre ?? "",
                NombreEmpresa = desprendible.IdempleadoNavigation?.IdempresaNavigation?.Nombre ?? "",
                TipoContrato = desprendible.IdempleadoNavigation?.TipoContrato ?? "",
                SalarioBase = desprendible.SalarioBase,
                SalarioTotal = desprendible.SalarioTotal,
                Detalles = desprendible.DetalleDesprendibles
                    .Select(det => new DesprendibleDetalleItemVM
                    {
                        NombreHaber = det.IdhaberNavigation?.Nombre ?? "",
                        Monto = det.Monto,
                        Tipo = det.IdhaberNavigation?.TipoConcepto ?? TipoConcepto.PagoEmpleado
                    })
                    .ToList()
            };

            return View(vm);
        }

        // =========================================================
        // PDF (EMPRESA / EMPLEADO)
        // /Desprendibles/Pdf/12
        // =========================================================
        [HttpGet]
        public async Task<IActionResult> Pdf(int id)
        {
            var d = await _context.Desprendibles
                .Include(x => x.IdempleadoNavigation)
                    .ThenInclude(e => e.IdempresaNavigation)
                .Include(x => x.DetalleDesprendibles)
                    .ThenInclude(dd => dd.IdhaberNavigation)
                .FirstOrDefaultAsync(x => x.Iddesprendible == id);

            if (d == null)
                return NotFound();

            // ✅ seguridad: empresa o empleado
            var idEmpresaSesion = HttpContext.Session.GetInt32("IdEmpresa");
            var idEmpleadoSesion = HttpContext.Session.GetInt32("IdEmpleado");

            if (idEmpresaSesion != null)
            {
                if (d.IdempleadoNavigation?.Idempresa != idEmpresaSesion.Value)
                    return Forbid();
            }
            else if (idEmpleadoSesion != null)
            {
                if (d.Idempleado != idEmpleadoSesion.Value)
                    return Forbid();
            }
            else
            {
                return RedirectToAction("Index", "Login");
            }

            var vm = new DesprendibleEmpleadoViewModel
            {
                IdDesprendible = d.Iddesprendible,
                Periodo = d.Periodo,
                FechaEnvio = d.FechaEnvio,
                NombreEmpleado = d.IdempleadoNavigation?.Nombre ?? "",
                NombreEmpresa = d.IdempleadoNavigation?.IdempresaNavigation?.Nombre ?? "",
                TipoContrato = d.IdempleadoNavigation?.TipoContrato ?? "",
                SalarioBase = d.SalarioBase,
                SalarioTotal = d.SalarioTotal,
                Detalles = d.DetalleDesprendibles.Select(det => new DesprendibleDetalleItemVM
                {
                    NombreHaber = det.IdhaberNavigation?.Nombre ?? "",
                    Monto = det.Monto,
                    Tipo = det.IdhaberNavigation?.TipoConcepto ?? TipoConcepto.PagoEmpleado
                }).ToList()
            };

            var pdfBytes = new DesprendiblePdfDocument(vm).GeneratePdf();

            var safeEmpleado = (vm.NombreEmpleado ?? "Empleado").Replace(" ", "_");
            var safePeriodo = (vm.Periodo ?? "Periodo").Replace(" ", "_").Replace("/", "-");
            var fileName = $"Desprendible_{safeEmpleado}_{safePeriodo}.pdf";

            return File(pdfBytes, "application/pdf", fileName);
        }

        // =========================================================
        // ENVIAR (GENERAR)
        // =========================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Enviar(int idEmpleado)
        {
            var empleado = await _context.Empleados
                .Include(e => e.EmpleadoHabers)
                    .ThenInclude(eh => eh.IdhaberNavigation)
                .FirstOrDefaultAsync(e => e.Idempleado == idEmpleado);

            if (empleado == null)
                return NotFound();

            decimal salarioBase = empleado.SalarioBase;
            decimal pagosEmpleado = 0;
            decimal deduccionesEmpleado = 0;

            foreach (var h in empleado.EmpleadoHabers)
            {
                var tipo = h.IdhaberNavigation?.TipoConcepto ?? TipoConcepto.PagoEmpleado;

                if (tipo == TipoConcepto.PagoEmpleado)
                    pagosEmpleado += h.MontoHaber;
                else if (tipo == TipoConcepto.DeduccionEmpleado)
                    deduccionesEmpleado += h.MontoHaber;
            }

            decimal salarioTotal = salarioBase + pagosEmpleado - deduccionesEmpleado;

            var nuevo = new Desprendible
            {
                Idempleado = empleado.Idempleado,
                Periodo = DateTime.Now.ToString("MMMM yyyy"),
                SalarioBase = salarioBase,
                SalarioTotal = salarioTotal,
                FechaEnvio = DateTime.Now
            };

            _context.Desprendibles.Add(nuevo);
            await _context.SaveChangesAsync();

            foreach (var haber in empleado.EmpleadoHabers)
            {
                _context.DetalleDesprendibles.Add(new DetalleDesprendible
                {
                    Iddesprendible = nuevo.Iddesprendible,
                    Idhaber = haber.Idhaber,
                    Monto = haber.MontoHaber
                });
            }

            await _context.SaveChangesAsync();

            TempData["Mensaje"] = "Desprendible generado correctamente.";
            return RedirectToAction("Index", "EmpleadoHabers");
        }

        // =========================================================
        // MIS DESPRENDIBLES (EMPLEADO) + FILTRO POR FECHAS
        // /Desprendibles/MisDesprendibles?idEmpleado=1&desde=2025-12-01&hasta=2025-12-16
        // =========================================================
        [HttpGet]
        public async Task<IActionResult> MisDesprendibles(int idEmpleado, DateTime? desde, DateTime? hasta)
        {
            var empleado = await _context.Empleados
                .Include(e => e.IdempresaNavigation)
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Idempleado == idEmpleado);

            if (empleado == null)
                return NotFound();

            var query = _context.Desprendibles
                .Where(d => d.Idempleado == idEmpleado)
                .AsNoTracking()
                .AsQueryable();

            if (desde.HasValue)
            {
                var from = desde.Value.Date;
                query = query.Where(d => d.FechaEnvio >= from);
            }

            if (hasta.HasValue)
            {
                var toExclusive = hasta.Value.Date.AddDays(1);
                query = query.Where(d => d.FechaEnvio < toExclusive);
            }

            var lista = await query
                .OrderByDescending(d => d.FechaEnvio)
                .Select(d => new DesprendibleEmpleadoListaItemVM
                {
                    IdDesprendible = d.Iddesprendible,
                    Periodo = d.Periodo,
                    SalarioBase = d.SalarioBase,
                    SalarioTotal = d.SalarioTotal,
                    FechaEnvio = d.FechaEnvio
                })
                .ToListAsync();

            var vm = new DesprendiblesEmpleadoListaVM
            {
                IdEmpleado = empleado.Idempleado,
                NombreEmpleado = empleado.Nombre,
                NombreEmpresa = empleado.IdempresaNavigation?.Nombre ?? "Sin empresa",
                Desprendibles = lista
            };

            ViewBag.Desde = desde?.ToString("yyyy-MM-dd");
            ViewBag.Hasta = hasta?.ToString("yyyy-MM-dd");

            return View("MisDesprendibles", vm);
        }

        // =========================================================
        // Scaffold (si lo usas)
        // =========================================================
        public IActionResult Create()
        {
            ViewData["Idempleado"] = new SelectList(_context.Empleados, "Idempleado", "Idempleado");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Iddesprendible,SalarioBase,SalarioTotal,Periodo,Idempleado")] Desprendible desprendible)
        {
            if (ModelState.IsValid)
            {
                desprendible.FechaEnvio = DateTime.Now;
                _context.Add(desprendible);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["Idempleado"] = new SelectList(_context.Empleados, "Idempleado", "Idempleado", desprendible.Idempleado);
            return View(desprendible);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var desprendible = await _context.Desprendibles.FindAsync(id);
            if (desprendible == null) return NotFound();

            ViewData["Idempleado"] = new SelectList(_context.Empleados, "Idempleado", "Idempleado", desprendible.Idempleado);
            return View(desprendible);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Iddesprendible,SalarioBase,SalarioTotal,Periodo,Idempleado,FechaEnvio")] Desprendible desprendible)
        {
            if (id != desprendible.Iddesprendible) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(desprendible);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Desprendibles.Any(e => e.Iddesprendible == id))
                        return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["Idempleado"] = new SelectList(_context.Empleados, "Idempleado", "Idempleado", desprendible.Idempleado);
            return View(desprendible);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var desprendible = await _context.Desprendibles
                .Include(d => d.IdempleadoNavigation)
                .FirstOrDefaultAsync(m => m.Iddesprendible == id);

            if (desprendible == null) return NotFound();

            return View(desprendible);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var desprendible = await _context.Desprendibles.FindAsync(id);
            if (desprendible != null)
            {
                _context.Desprendibles.Remove(desprendible);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // =========================================================
        // ✅ Clase PDF interna
        // =========================================================
        private class DesprendiblePdfDocument : IDocument
        {
            private readonly DesprendibleEmpleadoViewModel _m;

            public DesprendiblePdfDocument(DesprendibleEmpleadoViewModel model)
            {
                _m = model;
            }

            public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

            public void Compose(IDocumentContainer container)
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(32);
                    page.DefaultTextStyle(x => x.FontSize(10).FontFamily("Helvetica"));

                    page.Header().Element(Header);
                    page.Content().Element(Content);
                    page.Footer().Element(Footer);
                });
            }

            void Header(IContainer c)
            {
                c.Column(col =>
                {
                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Column(col2 =>
                        {
                            col2.Item().Text("SALARIOPLUS").FontSize(16).SemiBold();
                            col2.Item().Text("Desprendible de nómina")
                                .FontSize(11)
                                .FontColor(Colors.Grey.Darken2);
                        });

                        row.ConstantItem(240).AlignRight().Column(col2 =>
                        {
                            col2.Item().Text(_m.NombreEmpresa).SemiBold();
                            col2.Item().Text($"Periodo: {_m.Periodo}").FontColor(Colors.Grey.Darken2);
                            col2.Item().Text($"Fecha: {_m.FechaEnvio:dd/MM/yyyy HH:mm}").FontColor(Colors.Grey.Darken2);
                        });
                    });

                    col.Item().PaddingTop(10)
                        .LineHorizontal(1)
                        .LineColor(Colors.Grey.Lighten2);
                });
            }

            void Content(IContainer c)
            {
                var pagos = _m.Detalles.Where(x => x.Tipo == TipoConcepto.PagoEmpleado).ToList();
                var dedu = _m.Detalles.Where(x => x.Tipo == TipoConcepto.DeduccionEmpleado).ToList();
                var aportes = _m.Detalles.Where(x => x.Tipo == TipoConcepto.AporteEmpresa).ToList();
                var beneficios = _m.Detalles.Where(x => x.Tipo == TipoConcepto.BeneficioNoMonetario).ToList();

                decimal totalPagos = pagos.Sum(x => x.Monto);
                decimal totalDedu = dedu.Sum(x => x.Monto);
                decimal neto = _m.SalarioBase + totalPagos - totalDedu;

                c.Column(col =>
                {
                    col.Item().PaddingTop(14).Element(card =>
                    {
                        card.Border(1).BorderColor(Colors.Grey.Lighten2).Padding(14).Row(r =>
                        {
                            r.RelativeItem().Column(x =>
                            {
                                x.Item().Text("Empleado").FontColor(Colors.Grey.Darken2).FontSize(9);
                                x.Item().Text(_m.NombreEmpleado).SemiBold().FontSize(12);

                                x.Item().PaddingTop(6).Text("Tipo de contrato").FontColor(Colors.Grey.Darken2).FontSize(9);
                                x.Item().Text(_m.TipoContrato).SemiBold();
                            });

                            r.ConstantItem(260).AlignRight().Column(x =>
                            {
                                x.Item().Text("Salario base").FontColor(Colors.Grey.Darken2).FontSize(9);
                                x.Item().Text(Money(_m.SalarioBase)).SemiBold().FontSize(12);

                                x.Item().PaddingTop(6).Text("Neto a pagar (+ Haberes)").FontColor(Colors.Grey.Darken2).FontSize(9);
                                x.Item().Text(Money(neto)).SemiBold().FontSize(14).FontColor(Colors.Green.Darken2);
                            });
                        });
                    });

                    col.Item().PaddingTop(12).Row(r =>
                    {
                        r.RelativeItem().Element(x => Kpi(x, "Pagos al empleado", Money(totalPagos), Colors.Blue.Darken2));
                        r.ConstantItem(12);
                        r.RelativeItem().Element(x => Kpi(x, "Deducciones", "-" + Money(totalDedu), Colors.Red.Darken2));
                        r.ConstantItem(12);
                        r.RelativeItem().Element(x => Kpi(x, "Total detalles", Money(_m.SalarioTotal), Colors.Black));
                    });

                    col.Item().PaddingTop(16).Text("Detalle por conceptos").SemiBold().FontSize(12);

                    col.Item().PaddingTop(10).Element(x => SectionTable(x, "Pagos al empleado", pagos));
                    col.Item().PaddingTop(10).Element(x => SectionTable(x, "Deducciones al empleado", dedu));
                    col.Item().PaddingTop(10).Element(x => SectionTable(x, "Aportes pagados por la empresa", aportes));
                    col.Item().PaddingTop(10).Element(x => SectionTable(x, "Beneficios no monetarios", beneficios));
                });
            }

            void Footer(IContainer c)
            {
                c.Column(col =>
                {
                    col.Item().PaddingTop(12)
                        .LineHorizontal(1)
                        .LineColor(Colors.Grey.Lighten2);

                    col.Item().PaddingTop(8).Row(r =>
                    {
                        r.RelativeItem().Text("Documento generado por SalarioPlus")
                            .FontColor(Colors.Grey.Darken2)
                            .FontSize(9);

                        r.ConstantItem(120).AlignRight().Text(t =>
                        {
                            t.DefaultTextStyle(x => x.FontSize(9).FontColor(Colors.Grey.Darken2));
                            t.Span("Página ");
                            t.CurrentPageNumber();
                            t.Span(" / ");
                            t.TotalPages();
                        });
                    });
                });
            }

            void Kpi(IContainer c, string label, string value, string color)
            {
                c.Border(1).BorderColor(Colors.Grey.Lighten2).Padding(12).Column(col =>
                {
                    col.Item().Text(label).FontSize(9).FontColor(Colors.Grey.Darken2);
                    col.Item().Text(value).SemiBold().FontSize(13).FontColor(color);
                });
            }

            void SectionTable(IContainer c, string title, System.Collections.Generic.List<DesprendibleDetalleItemVM> items)
            {
                c.Border(1).BorderColor(Colors.Grey.Lighten2).Padding(12).Column(col =>
                {
                    col.Item().Text(title).SemiBold();

                    if (items.Count == 0)
                    {
                        col.Item().PaddingTop(6).Text("Sin elementos.").FontColor(Colors.Grey.Darken2);
                        return;
                    }

                    col.Item().PaddingTop(8).Table(t =>
                    {
                        t.ColumnsDefinition(cols =>
                        {
                            cols.RelativeColumn();
                            cols.ConstantColumn(120);
                        });

                        t.Header(h =>
                        {
                            h.Cell().Element(CellHead).Text("Concepto");
                            h.Cell().Element(CellHead).AlignRight().Text("Monto");
                        });

                        foreach (var it in items)
                        {
                            t.Cell().Element(CellBody).Text(it.NombreHaber);
                            t.Cell().Element(CellBody).AlignRight().Text(Money(it.Monto));
                        }

                        static IContainer CellHead(IContainer x) =>
                            x.Background(Colors.Grey.Lighten4)
                             .PaddingVertical(6).PaddingHorizontal(8)
                             .DefaultTextStyle(s => s.SemiBold().FontSize(9));

                        static IContainer CellBody(IContainer x) =>
                            x.BorderBottom(1).BorderColor(Colors.Grey.Lighten3)
                             .PaddingVertical(6).PaddingHorizontal(8);
                    });
                });
            }

            string Money(decimal v) =>
                v.ToString("C0", CultureInfo.GetCultureInfo("es-CO"));
        }
    }
}
