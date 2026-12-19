using System;
using Assignment.Data;
using Assignment.Models;
using Assignment.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Azure.Amqp.Framing;
using Microsoft.EntityFrameworkCore;

namespace Assignment.Controllers
{
    [Authorize(Roles = "ProductAdmin")]
    public class TelemetryController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ITelemetryRepository _telemetryRepository;
        private readonly SimulatedDeviceService _simulatedDeviceService;
        private readonly IHubContext<TelemetryHub> _hubContext; // Injected SignalR hub context

        public TelemetryController(ITelemetryRepository telemetryRepository, SimulatedDeviceService simulatedDeviceService, ApplicationDbContext context, IHubContext<TelemetryHub> hubContext)
        {
            _telemetryRepository = telemetryRepository;
            _simulatedDeviceService = simulatedDeviceService;
            _context = context;
            _hubContext = hubContext; // Set the injected hub context
        }

        public IActionResult Index()
        {
            var telemetryData = _telemetryRepository.GetAll();
            return View(telemetryData);
        }

        [HttpGet]
        public IActionResult AddTelemetryForm()
        {

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddTelemetry()
        {
            var data = _simulatedDeviceService.GenerateTelemetryData();
            data.TimeStamp = DateTime.Now;

            if (data.Temperature > 30)
            {
                data.Resolved = "No";
            }
            Console.WriteLine($"Sending temperature data: {data.Temperature}");

            _telemetryRepository.Add(data);
            _telemetryRepository.Save();

            // Send the new telemetry data to all connected clients
            await _hubContext.Clients.All.SendAsync("ReceiveTemperatureUpdate", data);

            return RedirectToAction("Index");
        }
        // Constants to avoid magic strings
        private const string RESOLVED_STATUS = "Yes";
        private const string UNRESOLVED_STATUS = "No";

        [HttpPost]
        public async Task<IActionResult> UpdateResolve(ResolveTelemetryData model)
        {
            if (model == null || model.DataId <= 0)
            {
                // Handle invalid data here, like returning an error view or a bad request
                return BadRequest();
            }

            var telemetryItem = await _context.TelemetryData.FirstOrDefaultAsync(t => t.Id == model.DataId);

            if (telemetryItem == null)
            {
                // Handle the situation when the telemetry item doesn't exist
                // This could be returning a NotFound view or similar
                return NotFound();
            }

            telemetryItem.Resolved = RESOLVED_STATUS;

            _context.Update(telemetryItem);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }


    }
}
