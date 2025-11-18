using Microsoft.AspNetCore.Mvc;
using PlcBackendApi.Entities;
using PlcBackendApi.Interfaces;

namespace PlcBackendApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PlcController : ControllerBase
    {
        private readonly IPlcService _plcService;
        public PlcController(IPlcService plcService)
        {
            _plcService = plcService;
        }

        [HttpGet("status")]
        public IActionResult GetStatus()
        {
            var data = _plcService.ReadMachineData();
            return Ok(data);
        }

        [HttpPost("command")]
        public IActionResult SendCommand([FromBody] string command)
        {
            var result = _plcService.WriteCommand(command);
            if (result)
                return Ok(new { Message = "Gửi lệnh thành công" });
            else
                return BadRequest("Gửi lệnh thất bại");
        }
    }
}