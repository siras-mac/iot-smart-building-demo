using Microsoft.AspNetCore.Mvc;
using SmartBuilding.Application.Devices;
using SmartBuilding.Domain.Entities;

namespace SmartBuilding.Api.Controllers;

[ApiController]
[Route("api/devices")]
public class DevicesController : ControllerBase
{
    private readonly DeviceService _devices;

    public DevicesController(DeviceService devices) => _devices = devices;

    /// <summary>List all devices with their latest snapshot.</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Device>>> GetAll()
        => Ok(await _devices.ListAsync());

    /// <summary>Send a control command (on / off / toggle) to a controllable device.</summary>
    [HttpPost("{id}/command")]
    public async Task<ActionResult<Device>> Command(string id, [FromBody] DeviceCommand command)
        => Ok(await _devices.SendCommandAsync(id, command));
}
