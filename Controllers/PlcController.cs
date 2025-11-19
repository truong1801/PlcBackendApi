using Microsoft.AspNetCore.Mvc;
using PlcBackendApi.Entities;
using PlcBackendApi.Interfaces;
using Microsoft.EntityFrameworkCore;
using PlcBackendApi.Data;
using ClosedXML.Excel;
using System.IO;
namespace PlcBackendApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PlcController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IPlcService _plcService;
        public PlcController(IPlcService plcService, AppDbContext context)
        {
            _plcService = plcService;
            _context = context;
        }

        [HttpGet("getdata")]
        public async Task<IActionResult> GetStatus()
        {
            try
            {
                var data = await _context.Stb_Weight
                                         .OrderByDescending(x => x.CreatedAt)
                                         .Take(100)
                                         .ToListAsync();

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Lỗi: " + ex.Message);
            }
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchByDate(
            [FromQuery] DateTime? from,
            [FromQuery] DateTime? to,
            [FromQuery] string? machineId)
        {
            try
            {
                var query = _context.Stb_Weight.AsQueryable();


                if (from.HasValue)
                {

                    query = query.Where(x => x.CreatedAt >= from.Value);
                }

                if (to.HasValue)
                {

                    query = query.Where(x => x.CreatedAt <= to.Value);
                }

                if (!string.IsNullOrEmpty(machineId))
                {
                    query = query.Where(x => x.MachineId == machineId);
                }

                var result = await query
                                    .OrderByDescending(x => x.CreatedAt)
                                    .Take(1000)
                                    .ToListAsync();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Lỗi: " + ex.Message);
            }
        }

        [HttpGet("export")]
        public async Task<IActionResult> ExportToExcel(
            [FromQuery] DateTime? from,
            [FromQuery] DateTime? to,
            [FromQuery] string? machineId)
        {
            try
            {
                var query = _context.Stb_Weight.AsQueryable();

                if (from.HasValue) query = query.Where(x => x.CreatedAt >= from.Value);
                if (to.HasValue) query = query.Where(x => x.CreatedAt <= to.Value);
                if (!string.IsNullOrEmpty(machineId)) query = query.Where(x => x.MachineId == machineId);

                var data = await query.OrderByDescending(x => x.CreatedAt).Take(5000).ToListAsync();

                if (data.Count == 0) return BadRequest("Không có dữ liệu để xuất.");


                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("LichSuCan");


                    worksheet.Cell(1, 1).Value = "ID";
                    worksheet.Cell(1, 2).Value = "Mã Máy";
                    worksheet.Cell(1, 3).Value = "Giá Trị (g)";
                    worksheet.Cell(1, 4).Value = "Thời Gian";

                    var headerRow = worksheet.Row(1);                
                    headerRow.Style.Font.Bold = true;
                    headerRow.Style.Fill.BackgroundColor = XLColor.BlueViolet;

                    int row = 2;
                    foreach (var item in data)
                    {
                        worksheet.Cell(row, 1).Value = item.Id;
                        worksheet.Cell(row, 2).Value = item.MachineId;
                        worksheet.Cell(row, 3).Value = item.Value;
                        worksheet.Cell(row, 4).Value = item.CreatedAt;

                        worksheet.Cell(row, 4).Style.DateFormat.Format = "dd/MM/yyyy HH:mm:ss";

                        row++;
                    }

                    worksheet.Columns().AdjustToContents();

                    using (var stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);
                        var content = stream.ToArray();

                        return File(
                            content,
                            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                            $"BaoCao_Can_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Lỗi Export: " + ex.Message);
            }
        }

    }
}