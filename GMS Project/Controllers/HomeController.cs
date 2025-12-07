using GMS_Project.Data;
using GMS_Project.Models;
using GMS_Project.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Diagnostics;
using System.Text.Json;

namespace GMS_Project.Controllers
{
    public class HomeController : BaseController
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
           
            return View();

            
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Login");
        }

    }
    [Route("customers")]
    public class CustomersController : Controller
    {
        private readonly GMSDbContext _context;

        public CustomersController(GMSDbContext context)
        {
            _context = context;
        }

        [HttpGet("")]
        public IActionResult List()
        {
            var customers = _context.Customers
                .Select(c => new CustomerListVM
                {
                    Id = c.ID,
                    Name = c.Name,
                    Phone = c.Phone,
                    Email = c.Email,
                    Address = c.Address,
                    TotalVehicles = _context.Vehicles.Count(v => v.CustomerId == c.ID)
                })
                .ToList();

            return View("List", customers);
        }

        [HttpGet("add")]
        public IActionResult Add()
        {
            return View("Add");
        }
        // POST: /customers/add
        [HttpPost("add")]
        [ValidateAntiForgeryToken]
        public IActionResult Add(Customer model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            model.CreatedAt = DateTime.Now; // set current timestamp
            _context.Customers.Add(model);
            _context.SaveChanges();

            return RedirectToAction("List"); // Redirect to customers list
        }

        [HttpGet("details/{id}")]
        public IActionResult Details(int id)
        {
            var customer = _context.Customers
                .Include(c => c.Vehicles)
                .Include(c => c.Bookings)
                .FirstOrDefault(c => c.ID == id);

            if (customer == null) return NotFound();

            return View(customer); 
        }

        // GET: /customers/edit/{id}
        [HttpGet("edit/{id}")]
        public IActionResult Edit(int id)
        {
            var customer = _context.Customers.FirstOrDefault(c => c.ID == id);
            if (customer == null) return NotFound();

            return View(customer); // pass customer to view
        }

        // POST: /customers/edit/{id}
        [HttpPost("edit/{id}")]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Customer model)
        {
            if (!ModelState.IsValid) return View(model);

            var customer = _context.Customers.FirstOrDefault(c => c.ID == id);
            if (customer == null) return NotFound();

            // update fields
            customer.Name = model.Name;
            customer.Phone = model.Phone;
            customer.Email = model.Email;
            customer.Address = model.Address;

            _context.SaveChanges();

            return RedirectToAction("Details", new { id = customer.ID });
        }

        // GET: /customers/delete/{id}
        [HttpGet("delete/{id}")]
        public IActionResult Delete(int id)
        {
            var customer = _context.Customers
                .Include(c => c.Vehicles)
                .Include(c => c.Bookings)
                .FirstOrDefault(c => c.ID == id);

            if (customer == null) return NotFound();

            // Check for dependencies
            if (customer.Vehicles.Any() || customer.Bookings.Any())
            {
                ViewBag.CannotDelete = true;
                return View(customer);
            }

            ViewBag.CannotDelete = false;
            return View(customer);
        }

        // POST: /customers/delete/{id}
        [HttpPost("delete/{id}")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var customer = _context.Customers
                .Include(c => c.Vehicles)
                .Include(c => c.Bookings)
                .FirstOrDefault(c => c.ID == id);

            if (customer == null) return NotFound();

            if (customer.Vehicles.Any() || customer.Bookings.Any())
            {
                TempData["Error"] = "Cannot delete this customer. Check vehicles or bookings.";
                return RedirectToAction("List");
            }

            _context.Customers.Remove(customer);
            _context.SaveChanges();

            TempData["Success"] = "Customer deleted successfully.";
            return RedirectToAction("List");
        }

    }

    [Route("vehicles")]
    public class VehiclesController : Controller
    {
        private readonly GMSDbContext _context;

        public VehiclesController(GMSDbContext context)
        {
            _context = context;
        }

        // GET: /vehicles
        [HttpGet]
        public IActionResult List()
        {
            var vehicles = _context.Vehicles
                .Include(v => v.Customer) // Include Customer navigation
                .Select(v => new VehicleListVM
                {
                    ID = v.ID,
                    CustomerName = v.Customer != null ? v.Customer.Name : "N/A",
                    Make = v.Make,
                    Model = v.Model,
                    Year = v.Year,
                    PlateNo = v.PlateNo,
                    Color = v.Color,
                    ChassisNo = v.ChassisNo,
                    CreatedAt = v.CreatedAt
                })
                .ToList();

            return View(vehicles);
        }
        [HttpGet("add")]
        public async Task<IActionResult> Add()
        {
            var customers = await _context.Customers.ToListAsync();
            ViewBag.Customers = customers; // send to view for dropdown
            return View();
        }

        // POST: Vehicles/Add
        [HttpPost("add")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(VehicleListVM modelVehicle)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Customers = await _context.Customers.ToListAsync();
                return View(modelVehicle);
            }

            var vehicle = new Vehicle
            {
                CustomerId = modelVehicle.CustomerId,
                Make = modelVehicle.Make,
                Model = modelVehicle.Model,
                Year = modelVehicle.Year,
                PlateNo = modelVehicle.PlateNo,
                Color = modelVehicle.Color,
                ChassisNo = modelVehicle.ChassisNo,
                CreatedAt = DateTime.Now
            };

            _context.Vehicles.Add(vehicle);
            await _context.SaveChangesAsync();
            return RedirectToAction("List"); // redirect to vehicle list page
        }

        // GET: Vehicles/Edit/5
        [HttpGet("edit/{id}")]
        public async Task<IActionResult> Edit(int id)
        {
            var vehicle = await _context.Vehicles
                .Include(v => v.Customer)
                .FirstOrDefaultAsync(v => v.ID == id);

            if (vehicle == null) return NotFound();

            var modelV = new VehicleListVM
            {
                ID = vehicle.ID,
                CustomerId = vehicle.CustomerId,
                Make = vehicle.Make,
                Model = vehicle.Model,
                Year = vehicle.Year,
                PlateNo = vehicle.PlateNo,
                Color = vehicle.Color,
                ChassisNo = vehicle.ChassisNo
            };

            ViewBag.Customers = await _context.Customers.ToListAsync();
            return View(modelV);
        }

        // POST: Vehicles/Edit/5
        [HttpPost("edit/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, VehicleListVM modelV)
        {
            if (id != modelV.ID) return BadRequest();

            if (!ModelState.IsValid)
            {
                ViewBag.Customers = await _context.Customers.ToListAsync();
                return View(modelV);
            }

            var vehicle = await _context.Vehicles.FindAsync(id);
            if (vehicle == null) return NotFound();

            vehicle.CustomerId = modelV.CustomerId;
            vehicle.Make = modelV.Make;
            vehicle.Model = modelV.Model;
            vehicle.Year = modelV.Year;
            vehicle.PlateNo = modelV.PlateNo;
            vehicle.Color = modelV.Color;
            vehicle.ChassisNo = modelV.ChassisNo;

            await _context.SaveChangesAsync();

            return RedirectToAction("List");
        }
        // GET: details/{id}
        [HttpGet("details/{id}")]
        public async Task<IActionResult> Details(int id)
        {
            var vehicle = await _context.Vehicles
                .Include(v => v.Customer)
                .Include(v => v.Bookings) // assuming Vehicle has ICollection<Booking>
                 
                .FirstOrDefaultAsync(v => v.ID == id);

            if (vehicle == null) return NotFound();

            var model = new VehicleDetailsVM
            {
                ID = vehicle.ID,
                Make = vehicle.Make,
                Model = vehicle.Model,
                Year = vehicle.Year,
                PlateNo = vehicle.PlateNo,
                Color = vehicle.Color,
                ChassisNo = vehicle.ChassisNo,
                CreatedAt = vehicle.CreatedAt,

                CustomerID = vehicle.CustomerId,
                CustomerName = vehicle.Customer?.Name,
                CustomerEmail = vehicle.Customer?.Email,
                CustomerPhone = vehicle.Customer?.Phone,
                CustomerAddress = vehicle.Customer?.Address,

                Bookings = vehicle.Bookings.Select(b => new BookingVM
                {
                    ID = b.ID,
                    BookingDate = b.BookingDate,
                    
                    Status = b.Status,
                    Remarks = b.Remarks,
                    CreatedAt = (DateTime)b.CreatedAt
                }).ToList()
            };

            return View(model);
        }
        [HttpGet("delete/{id}")]
        public IActionResult Delete(int id)
        {
            var vehicle = _context.Vehicles
                .Include(v => v.Customer)
                .Include(v => v.Bookings)
                .FirstOrDefault(v => v.ID == id);

            if (vehicle == null) return NotFound();

            // Check if vehicle has any bookings
            ViewBag.CannotDelete = vehicle.Bookings.Any();

            return View(vehicle);
        }

        // POST: Vehicles/Delete/5
        [HttpPost("delete/{id}")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var vehicle = _context.Vehicles
                .Include(v => v.Bookings)
                .FirstOrDefault(v => v.ID == id);

            if (vehicle == null) return NotFound();

            if (vehicle.Bookings.Any())
            {
                TempData["Error"] = "Cannot delete this vehicle. There are existing bookings.";
                return RedirectToAction("List");
            }

            _context.Vehicles.Remove(vehicle);
            _context.SaveChanges();

            TempData["Success"] = "Vehicle deleted successfully.";
            return RedirectToAction("List");
        }



    }

    [Route("bookings")]
    public class BookingsController : Controller
    {
        private readonly GMSDbContext _context;

        public BookingsController(GMSDbContext context)
        {
            _context = context;
        }

        [HttpGet("")]
        public IActionResult List()
        {
            var bookingList = (from b in _context.Bookings
                               join c in _context.Customers on b.CustomerId equals c.ID 
                               join v in _context.Vehicles on b.VehicleId equals v.ID
                               select new BookingListVM
                               {
                                   ID = b.ID,
                                   CustomerName = c.Name,
                                   VehicleMake = v.Make,
                                   VehicleModel = v.Model,
                                   VehicleYear = v.Year,
                                   VehiclePlateNo = v.PlateNo,
                                   BookingDate = b.BookingDate,
                                   Status = b.Status
                                   
                               }).ToList();


            return View("List", bookingList);
        }

        // GET: Add Booking Page
        [HttpGet("add")]
        public async Task<IActionResult> Add()
        {
            ViewBag.Customers = await _context.Customers.ToListAsync();
            ViewBag.Vehicles = await _context.Vehicles.ToListAsync();
            ViewBag.Employees = await _context.Employees.ToListAsync();
            ViewBag.Services = await _context.Services.ToListAsync();

            //  Pass initialized model
            var model = new BookingListVM
            {
                BookingDate = DateTime.Now,
                DeliveryDate = DateTime.Now.AddDays(1),
                Services = new List<BookingServiceVM>() // start empty list
            };

            return View("Add", model);
        }

        // POST: Add Booking
        [HttpPost("add")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddBooking(BookingListVM model)
        {
            
            if (ModelState.IsValid)
            {
                var booking = new Booking
                {
                    CustomerId = model.CustomerID,
                    VehicleId = model.VehicleID,
                    EmployeeId = model.EmployeeID,
                    BookingDate = model.BookingDate,
                    DeliveryDate = model.DeliveryDate,
                    Remarks = model.Remarks,
                    Status = "Pending"
                };

                _context.Bookings.Add(booking);
                await _context.SaveChangesAsync();

                if (model.Services != null && model.Services.Any())
                {
                    foreach (var s in model.Services)
                    {
                        var bookingService = new BookingService
                        {
                            BookingID = booking.ID, 
                            ServiceName = s.ServiceName,
                            Description = s.Description,
                            ServicePrice = s.Price,
                            Quantity = s.Quantity,
                            CreatedAt = DateTime.Now
                        };
                        _context.BookingServices.Add(bookingService);
                    }
                    await _context.SaveChangesAsync();
                }

                return RedirectToAction("List");
            }

            // reload dropdowns if validation fails
            ViewBag.Customers = await _context.Customers.ToListAsync();
            ViewBag.Vehicles = await _context.Vehicles.ToListAsync();
            ViewBag.Employees = await _context.Employees.ToListAsync();
            ViewBag.Services = await _context.Services.ToListAsync();
            return View("Add", model);
        }

        // Booking List page
        public async Task<IActionResult> ListBooking()
        {
            var bookings = await _context.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Vehicle)
                .Include(b => b.Employee)
                .ToListAsync();

            return View(bookings);
        }

        [HttpGet("details/{id}")]
        public async Task<IActionResult> Details(int id)
        {
            var booking = await _context.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Vehicle)
                .Include(b => b.Employee)
                .Include(b => b.BookingServices)
                .FirstOrDefaultAsync(b => b.ID == id);

            if (booking == null)
                return NotFound();

            var invoice = await _context.Invoices
                .FirstOrDefaultAsync(i => i.BookingID == id);

            ViewBag.InvoiceExists = invoice != null;
            ViewBag.InvoiceId = invoice?.ID;

            return View(booking);
        }

        // POST: /Bookings/Details/{id}
        [HttpPost("details/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Details(int id, Booking model)
        {
            if (id != model.ID)
                return BadRequest();

            if (ModelState.IsValid)
            {
                try
                {
                    var booking = await _context.Bookings
                        .Include(b => b.BookingServices)
                        .FirstOrDefaultAsync(b => b.ID == id);

                    if (booking == null)
                        return NotFound();

                    // Update editable fields
                    booking.Status = model.Status;
                    booking.DeliveryDate = model.DeliveryDate;
                    booking.Remarks = model.Remarks;
                    booking.EmployeeId = model.EmployeeId;
                    booking.VehicleId = model.VehicleId;

                    await _context.SaveChangesAsync();

                    TempData["Success"] = "Booking updated successfully!";
                    return RedirectToAction(nameof(Details), new { id });
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error updating booking: " + ex.Message);
                }
            }

            var invoice = await _context.Invoices
                .FirstOrDefaultAsync(i => i.BookingID == id);
            ViewBag.InvoiceExists = invoice != null;
            ViewBag.InvoiceId = invoice?.ID;

            return View(model);
        }

        // Optional: Generate/View Invoice
        public async Task<IActionResult> GenerateInvoice(int bookingId)
        {
            var existingInvoice = await _context.Invoices
                .FirstOrDefaultAsync(i => i.BookingID == bookingId);

            if (existingInvoice != null)
                return RedirectToAction("Details", "Invoices", new { id = existingInvoice.ID });

            // Create new invoice
            var booking = await _context.Bookings
                .Include(b => b.BookingServices)
                .FirstOrDefaultAsync(b => b.ID == bookingId);

            if (booking == null)
                return NotFound();

            var invoice = new Invoice
            {
                BookingID = booking.ID,
                InvoiceDate = DateTime.Now,
                ServiceTotal = booking.BookingServices.Sum(s => s.ServicePrice * s.Quantity ?? 0),
                GrandTotal = booking.BookingServices.Sum(s => s.ServicePrice * s.Quantity ?? 0), // adjust for discount, VAT
                PaymentStatus = "Pending",
                PaymentMethod = "Not Specified"
            };

            _context.Invoices.Add(invoice);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", "Invoices", new { id = invoice.ID });
        }

        [HttpGet("edit/{id}")]
        public async Task<IActionResult> Edit(int id)
        {
            var booking = await _context.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Vehicle)
                .Include(b => b.Employee)
                .Include(b => b.BookingServices)
                .FirstOrDefaultAsync(b => b.ID == id);

            if (booking == null) return NotFound();

            var invoice = await _context.Invoices.FirstOrDefaultAsync(i => i.BookingID == id);

            var vm = new EditBookingVM
            {
                ID = booking.ID,
                CustomerID = (int)booking.CustomerId,
                VehicleID = (int)booking.VehicleId,
                VehicleCustomerID = booking.Vehicle?.CustomerId,
                EmployeeID = booking.EmployeeId,
                BookingDate = booking.BookingDate,
                DeliveryDate = (DateTime)booking.DeliveryDate,
                Status = booking.Status,
                Remarks = booking.Remarks,
                CustomerName = booking.Customer?.Name,
                CustomerPhone = booking.Customer?.Phone,
                CustomerAddress = booking.Customer?.Address,
                VehicleMake = booking.Vehicle?.Make,
                VehicleModel = booking.Vehicle?.Model,
                VehiclePlateNo = booking.Vehicle?.PlateNo,
                VehicleYear = booking.Vehicle?.Year,
                EmployeeName = booking.Employee?.Name,
                Services = booking.BookingServices.Select(s => new EditBookingServiceVM
                {
                    ServiceName = s.ServiceName,
                    Description = s.Description,
                    Price = (decimal)s.ServicePrice,
                    Quantity = (int)s.Quantity
                }).ToList(),
                InvoiceExists = invoice != null,
                InvoiceId = invoice?.ID
            };

            ViewBag.Customers = await _context.Customers.ToListAsync();
            ViewBag.Vehicles = await _context.Vehicles.ToListAsync();
            ViewBag.Employees = await _context.Employees.ToListAsync();
            ViewBag.Services = await _context.Services.ToListAsync();

            return View("Edit", vm);
        }

        [HttpPost("edit/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EditBookingVM model)
        {
            if (!ModelState.IsValid)
                return View("Edit", model);

            var booking = await _context.Bookings
                .Include(b => b.BookingServices)
                .FirstOrDefaultAsync(b => b.ID == id);

            if (booking == null) return NotFound();

            booking.Status = model.Status;
            booking.DeliveryDate = model.DeliveryDate;
            booking.EmployeeId = model.EmployeeID;
            booking.Remarks = model.Remarks;

            if (!model.InvoiceExists)
            {
                _context.BookingServices.RemoveRange(booking.BookingServices);

                foreach (var s in model.Services)
                {
                    booking.BookingServices.Add(new BookingService
                    {
                        ServiceName = s.ServiceName,
                        Description = s.Description,
                        ServicePrice = s.Price,
                        Quantity = s.Quantity
                    });
                }
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Details", new { id = booking.ID });
        }


    }


}



[Route("services")]
public class ServicesController : Controller
{
    private readonly GMSDbContext _context;

    public ServicesController(GMSDbContext context)
    {
        _context = context;
    }

    // GET: /services
    [HttpGet("")]
    public async Task<IActionResult> List()
    {
        var services = await _context.Services.ToListAsync();
        return View(services); // Pass the list to the view
    }

    // GET: /services/add
    [HttpGet("add")]
    public IActionResult Add()
    {
        return View(new Service());
    }

    // POST: /services/add
    [HttpPost("add")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(Service model)
    {
        if (!ModelState.IsValid)
            return View(model);

        _context.Services.Add(model);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(List)); // Fixed redirect
    }

    // GET: /services/edit/{id}
    [HttpGet("edit/{id}")]
    public async Task<IActionResult> Edit(int id)
    {
        var service = await _context.Services.FirstOrDefaultAsync(s => s.ID == id);
        if (service == null) return NotFound();

        return View(service);
    }

    // POST: /services/edit/{id}
    [HttpPost("edit/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Service model)
    {
        if (id != model.ID) return BadRequest();

        if (!ModelState.IsValid)
            return View(model);

        var service = await _context.Services.FirstOrDefaultAsync(s => s.ID == id);
        if (service == null) return NotFound();

        service.Name = model.Name;
        service.Description = model.Description;
        service.Price = model.Price;

        _context.Services.Update(service);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(List)); // Fixed redirect
    }

    // GET: /services/delete/{id}
    [HttpGet("delete/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var service = await _context.Services.FirstOrDefaultAsync(s => s.ID == id);
        if (service == null) return NotFound();

        _context.Services.Remove(service);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(List)); // Fixed redirect
    }
}


[Route("employees")]
    public class EmployeesController : Controller
    {
        [HttpGet("")]
        public IActionResult List()
        {
            return View("List");
        }

        [HttpGet("add")]
        public IActionResult Add()
        {
            return View("Add");
        }
    }



