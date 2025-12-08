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
using System.Linq;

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


[Route("invoice")]
public class InvoiceController : Controller
{
    private readonly GMSDbContext _context;

    public InvoiceController(GMSDbContext context)
    {
        _context = context;
    }
    // GET: invoice/ (or invoice/index) - List all invoices
    [HttpGet("")]
    [HttpGet("index")]
    public async Task<IActionResult> Index(string search = "", string status = "", string paymentMethod = "",
                                          DateTime? fromDate = null, DateTime? toDate = null,
                                          string sortBy = "newest")
    {
        // Start with base query
        var query = _context.Invoices
            .Include(i => i.Booking)
                .ThenInclude(b => b.Customer)
            .Include(i => i.Booking)
                .ThenInclude(b => b.Vehicle)
            .AsQueryable();

        // Apply search filter
        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(i =>
                i.ID.ToString().Contains(search) ||
                i.BookingID.ToString().Contains(search) ||
                i.Booking.Customer.Name.Contains(search) ||
                i.Booking.Customer.Phone.Contains(search) ||
                i.Booking.Vehicle.PlateNo.Contains(search) ||
                i.PaymentMethod.Contains(search));
        }

        // Apply status filter
        if (!string.IsNullOrEmpty(status) && status != "all")
        {
            query = query.Where(i => i.PaymentStatus == status);
        }

        // Apply payment method filter
        if (!string.IsNullOrEmpty(paymentMethod) && paymentMethod != "all")
        {
            query = query.Where(i => i.PaymentMethod == paymentMethod);
        }

        // Apply date range filter
        if (fromDate.HasValue)
        {
            query = query.Where(i => i.InvoiceDate >= fromDate.Value);
        }

        if (toDate.HasValue)
        {
            query = query.Where(i => i.InvoiceDate <= toDate.Value.AddDays(1)); // Include the end date
        }

        // Apply sorting
        switch (sortBy)
        {
            case "oldest":
                query = query.OrderBy(i => i.InvoiceDate);
                break;
            case "amount_asc":
                query = query.OrderBy(i => i.GrandTotal);
                break;
            case "amount_desc":
                query = query.OrderByDescending(i => i.GrandTotal);
                break;
            case "newest":
            default:
                query = query.OrderByDescending(i => i.InvoiceDate);
                break;
        }

        // Execute query
        var invoices = await query.ToListAsync();

        // Create view model list
        var viewModelList = invoices.Select(i => new InvoiceListVM
        {
            ID = i.ID,
            BookingID = i.BookingID,
            InvoiceDate = i.InvoiceDate,
            GrandTotal = i.GrandTotal,
            PaymentMethod = i.PaymentMethod,
            PaymentStatus = i.PaymentStatus,
            CreatedAt = i.CreatedAt ?? DateTime.Now,
            CustomerName = i.Booking?.Customer?.Name,
            CustomerPhone = i.Booking?.Customer?.Phone,
            VehicleMake = i.Booking?.Vehicle?.Make,
            VehicleModel = i.Booking?.Vehicle?.Model,
            VehiclePlateNo = i.Booking?.Vehicle?.PlateNo
        }).ToList();

        // Pass filter options to view
        ViewBag.Search = search;
        ViewBag.Status = status;
        ViewBag.PaymentMethod = paymentMethod;
        ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd");
        ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd");
        ViewBag.SortBy = sortBy;

        // Get filter options for dropdowns
        ViewBag.StatusOptions = await _context.Invoices
            .Select(i => i.PaymentStatus)
            .Distinct()
            .ToListAsync();

        ViewBag.PaymentMethodOptions = await _context.Invoices
            .Select(i => i.PaymentMethod)
            .Distinct()
            .ToListAsync();

        return View(viewModelList);
    }

    // POST: invoice/markaspaid/{id} - Mark invoice as paid
    [HttpPost("markaspaid/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAsPaid(int id)
    {
        var invoice = await _context.Invoices.FindAsync(id);

        if (invoice == null)
        {
            return NotFound();
        }

        invoice.PaymentStatus = "Paid";

        // Also update booking status to Paid
        var booking = await _context.Bookings.FindAsync(invoice.BookingID);
        if (booking != null)
        {
            booking.Status = "Paid";
            _context.Update(booking);
        }

        _context.Update(invoice);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Invoice #{invoice.ID} marked as Paid successfully!";
        return RedirectToAction(nameof(Index));
    }

    // POST: invoice/delete/{id} - Delete invoice
    [HttpPost("delete/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var invoice = await _context.Invoices.FindAsync(id);

        if (invoice == null)
        {
            return NotFound();
        }

        // Check if invoice is paid - optional restriction
        if (invoice.PaymentStatus == "Paid")
        {
            TempData["ErrorMessage"] = "Cannot delete a paid invoice.";
            return RedirectToAction(nameof(Index));
        }

        _context.Invoices.Remove(invoice);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Invoice #{invoice.ID} deleted successfully!";
        return RedirectToAction(nameof(Index));
    }

    // GET: invoice/generate/{id}
    [HttpGet("generate/{id}")]
    public async Task<IActionResult> Generate(int id)
    {
        // Fetch booking with customer, vehicle, and related services
        var booking = await _context.Bookings
            .Include(b => b.Customer)
            .Include(b => b.Vehicle)
            .FirstOrDefaultAsync(b => b.ID == id);

        if (booking == null)
            return NotFound();

        // Check if invoice already exists
        if (await _context.Invoices.AnyAsync(i => i.BookingID == id))
        {
            TempData["ErrorMessage"] = "Invoice already exists for this booking.";
            return RedirectToAction("Details", "Booking", new { id });
        }

        // Get services from BookingServices table
        var services = await _context.BookingServices
            .Where(s => s.BookingID == id)
            .ToListAsync();

        // Prepare view model
        var viewModel = new GenerateInvoiceVM
        {
            BookingID = booking.ID,
            CustomerName = booking.Customer?.Name,
            CustomerPhone = booking.Customer?.Phone,
            CustomerEmail = booking.Customer?.Email,
            CustomerAddress = booking.Customer?.Address,
            VehicleMake = booking.Vehicle?.Make,
            VehicleModel = booking.Vehicle?.Model,
            VehicleYear = booking.Vehicle?.Year,
            VehiclePlateNo = booking.Vehicle?.PlateNo,
            Status = booking.Status,
            BookingDate = booking.BookingDate,
            DeliveryDate = (DateTime)booking.DeliveryDate,
            Services = services.Select(s => new BookingServiceVM
            {
                ServiceName = s.ServiceName,
                Description = s.Description,
                Price = s.ServicePrice ?? 0,
                Quantity = s.Quantity ?? 1
            }).ToList(),
            InvoiceDate = DateTime.Now
        };

        // Calculate totals
        viewModel.ServiceTotal = viewModel.Services.Sum(s => s.Price * s.Quantity);
        viewModel.Discount = 0;
        viewModel.VatAmount = 0;
        viewModel.GrandTotal = viewModel.ServiceTotal - viewModel.Discount + viewModel.VatAmount;

        return View(viewModel);
    }

    // POST: invoice/generate
    [HttpPost("generate/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Generate(GenerateInvoiceVM viewModel)
    {
        
        if (!ModelState.IsValid)
        {
            // Re-populate the view model if validation fails
            // Use a different variable name to avoid conflict
            var bookingData = await _context.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Vehicle)
                .FirstOrDefaultAsync(b => b.ID == viewModel.BookingID);

            if (bookingData != null)
            {
                var services = await _context.BookingServices
                    .Where(s => s.BookingID == viewModel.BookingID)
                    .ToListAsync();

                viewModel.CustomerName = bookingData.Customer?.Name;
                viewModel.CustomerPhone = bookingData.Customer?.Phone;
                viewModel.CustomerEmail = bookingData.Customer?.Email;
                viewModel.CustomerAddress = bookingData.Customer?.Address;
                viewModel.VehicleMake = bookingData.Vehicle?.Make;
                viewModel.VehicleModel = bookingData.Vehicle?.Model;
                viewModel.VehicleYear = bookingData.Vehicle?.Year;
                viewModel.VehiclePlateNo = bookingData.Vehicle?.PlateNo;
                viewModel.Status = bookingData.Status;
                viewModel.BookingDate = bookingData.BookingDate;
                viewModel.DeliveryDate = (DateTime)bookingData.DeliveryDate;
                viewModel.Services = services.Select(s => new BookingServiceVM
                {
                    ServiceName = s.ServiceName,
                    Description = s.Description,
                    Price = s.ServicePrice ?? 0,
                    Quantity = s.Quantity ?? 1
                }).ToList();
            }


        }
        else { return View(viewModel); }

        // Check if invoice already exists
        if (await _context.Invoices.AnyAsync(i => i.BookingID == viewModel.BookingID))
        {
            TempData["ErrorMessage"] = "Invoice already exists for this booking.";
            return RedirectToAction("Details", "Booking", new { id = viewModel.BookingID });
        }

        // Create invoice
        var invoice = new Invoice
        {
            BookingID = viewModel.BookingID,
            InvoiceDate = viewModel.InvoiceDate,
            ServiceTotal = viewModel.ServiceTotal,
            Discount = viewModel.Discount,
            VatAmount = viewModel.VatAmount,
            GrandTotal = viewModel.GrandTotal,
            PaymentMethod = viewModel.PaymentMethod,
            PaymentStatus = viewModel.PaymentStatus,
            CreatedAt = DateTime.Now
        };

        _context.Invoices.Add(invoice);

        // Update booking status if paid
        // Use a different variable name here too
        var bookingToUpdate = await _context.Bookings.FindAsync(viewModel.BookingID);
        if (bookingToUpdate != null && viewModel.PaymentStatus == "Paid")
        {
            bookingToUpdate.Status = "Paid";
            _context.Update(bookingToUpdate);
        }

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Invoice generated successfully!";
        return RedirectToAction("Details", new { id = invoice.ID });
    }

    // GET: invoice/details/{id}
    [HttpGet("details/{id}")]
    public async Task<IActionResult> Details(int id)
    {
        var invoice = await _context.Invoices
            .Include(i => i.Booking)
                .ThenInclude(b => b.Customer)
            .Include(i => i.Booking)
                .ThenInclude(b => b.Vehicle)
            .FirstOrDefaultAsync(i => i.ID == id);

        if (invoice == null)
            return NotFound();

        // Load services for display
        var services = await _context.BookingServices
            .Where(s => s.BookingID == invoice.BookingID)
            .ToListAsync();

        ViewBag.Services = services;

        return View(invoice);
    }

    // GET: invoice/print/{id}
    [HttpGet("print/{id}")]
    public async Task<IActionResult> Print(int id)
    {
        var invoice = await _context.Invoices
            .Include(i => i.Booking)
                .ThenInclude(b => b.Customer)
            .Include(i => i.Booking)
                .ThenInclude(b => b.Vehicle)
            .FirstOrDefaultAsync(i => i.ID == id);

        if (invoice == null)
            return NotFound();

        // Load services for printing
        var services = await _context.BookingServices
            .Where(s => s.BookingID == invoice.BookingID)
            .ToListAsync();

        ViewBag.Services = services;

        return View(invoice);
    }


}
[Route("employees")]
public class EmployeesController : Controller
{
    private readonly GMSDbContext _context;

    public EmployeesController(GMSDbContext context)
    {
        _context = context;
    }

    [HttpGet("")]
    public IActionResult List()
    {
        var employees = _context.Employees
            .Select(e => new EmployeeListVM
            {
                EmployeeId = e.EmployeeId,
                Name = e.Name,
                Role = e.Role,
                SalaryType = (string)e.SalaryType,
                Status = e.Status,
                CreatedAt = e.CreatedAt
            })
            .ToList();

        return View("List", employees);
    }

    [HttpGet("add")]
    public IActionResult Add()
    {
        return View("Add");
    }
    
    // POST: /employees/add
    [HttpPost("add")]
    [ValidateAntiForgeryToken]
    public IActionResult Add(Employee model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        model.CreatedAt = DateTime.Now; // set current timestamp
        _context.Employees.Add(model);
        _context.SaveChanges();

        return RedirectToAction("List"); // Redirect to customers list
    }


}
[Route("attendance")]
public class AttendanceViewController : Controller
{
    private readonly GMSDbContext _context;

    public AttendanceViewController(GMSDbContext context)
    {
        _context = context;
    }

    #region View Attendance Actions

    // GET: attendance/
    [HttpGet("")]
    [HttpGet("view")]
    public IActionResult Index()
    {
        var viewModel = new ViewAttendanceViewModel
        {
            SelectedDate = DateTime.Today.AddDays(-1) // Default to yesterday
        };
        return View(viewModel);
    }

    // POST: attendance/
    [HttpPost("")]
    [HttpPost("view")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(ViewAttendanceViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (model.SelectedDate.Date > DateTime.Today)
        {
            ModelState.AddModelError("SelectedDate", "Please select a previous date.");
            return View(model);
        }

        try
        {
            // Find session by date - FIXED: removed HasValue since Date is DateTime not DateTime?
            var session = await _context.AttendanceSessions
                .FirstOrDefaultAsync(s => s.Date.Date == model.SelectedDate.Date);

            if (session == null)
            {
                // No session found
                var activeEmployees = await _context.Employees
                    .Where(e => e.Status == "Active")
                    .Select(e => new AttendanceRecord
                    {
                        EmployeeId = e.EmployeeId,
                        EmployeeName = e.Name,
                        Role = e.Role,
                        Status = "No Session"
                    })
                    .ToListAsync();

                model.AttendanceRecords = activeEmployees;
                TempData["Message"] = $"No attendance session found for {model.SelectedDate:yyyy-MM-dd}";
                return View(model);
            }

            // Get attendance for this session
            var attendanceRecords = await _context.Attendance
                .Where(a => a.SessionID == session.SessionID)
                .Include(a => a.Employee)
                .Select(a => new AttendanceRecord
                {
                    EmployeeId = a.EmployeeId,
                    EmployeeName = a.Employee != null ? a.Employee.Name : "Unknown",
                    Role = a.Employee != null ? a.Employee.Role : "Unknown",
                    Status = a.Status ?? "No Record"
                })
                .ToListAsync();

            model.AttendanceRecords = attendanceRecords;
            model.SessionId = session.SessionID;
            model.SessionDate = session.Date;

            return View(model);
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", $"Error loading attendance: {ex.Message}");
            return View(model);
        }
    }

    #endregion

    #region Add Attendance Actions

    // GET: attendance/add
    [HttpGet("add")]
    public IActionResult AddAttendance()
    {
        var viewModel = new AddAttendanceViewModel
        {
            AttendanceDate = DateTime.Today
        };

        CheckIfDateHasSession(viewModel);
        return View(viewModel);
    }

    // POST: attendance/add (Date Selection)
    [HttpPost("add")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddAttendance(AddAttendanceViewModel model)
    {
        if (!ModelState.IsValid)
        {
            CheckIfDateHasSession(model);
            return View(model);
        }

        // Check if date is in the future
        if (model.AttendanceDate.Date > DateTime.Today)
        {
            ModelState.AddModelError("AttendanceDate", "Cannot add attendance for future dates.");
            CheckIfDateHasSession(model);
            return View(model);
        }

        // Check if session already exists for this date - FIXED: removed HasValue
        bool sessionExists = await _context.AttendanceSessions
            .AnyAsync(s => s.Date.Date == model.AttendanceDate.Date);

        if (sessionExists)
        {
            ModelState.AddModelError("", $"Attendance session already exists for {model.AttendanceDate:yyyy-MM-dd}");
            model.DateHasSession = true;
            return View(model);
        }

        // Load employees if not loaded
        if (model.Employees == null || !model.Employees.Any())
        {
            await LoadEmployeesForDate(model);
        }

        return View(model);
    }

    // POST: attendance/add/save
    [HttpPost("add/save")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveAttendance(AddAttendanceViewModel model)
    {
        if (!ModelState.IsValid)
        {
            CheckIfDateHasSession(model);
            return View("AddAttendance", model);
        }

        try
        {
            // Double-check if session exists - FIXED: removed HasValue
            bool sessionExists = await _context.AttendanceSessions
                .AnyAsync(s => s.Date.Date == model.AttendanceDate.Date);

            if (sessionExists)
            {
                TempData["Error"] = $"Attendance session already exists for {model.AttendanceDate:yyyy-MM-dd}";
                return RedirectToAction("AddAttendance");
            }

            // Create new attendance session
            var attendanceSession = new AttendanceSession
            {
                Date = model.AttendanceDate,
                Absents = model.Employees?.Count(e => e.Status == "Absent") ?? 0
            };

            _context.AttendanceSessions.Add(attendanceSession);
            await _context.SaveChangesAsync();

            // Create attendance records
            if (model.Employees != null && model.Employees.Any())
            {
                foreach (var employee in model.Employees)
                {
                    var attendance = new Attendance
                    {
                        SessionID = attendanceSession.SessionID,
                        EmployeeId = employee.EmployeeId,
                        
                        Status = employee.Status ?? "Absent"
                    };

                    _context.Attendance.Add(attendance);
                }

                await _context.SaveChangesAsync();
            }

            TempData["Success"] = $"Attendance for {model.AttendanceDate:yyyy-MM-dd} saved successfully! " +
                                 $"Session ID: {attendanceSession.SessionID}";

            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Error saving attendance: {ex.Message}";
            CheckIfDateHasSession(model);
            return View("AddAttendance", model);
        }
    }

    // POST: attendance/add/applybulk
    [HttpPost("add/applybulk")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ApplyBulkStatus(AddAttendanceViewModel model)
    {
        if (!string.IsNullOrEmpty(model.BulkStatus) && model.Employees != null)
        {
            foreach (var employee in model.Employees)
            {
                employee.Status = model.BulkStatus;
            }
        }

        await LoadEmployeesForDate(model);
        return View("AddAttendance", model);
    }

    #endregion

    #region Helper Methods

    private async Task LoadEmployeesForDate(AddAttendanceViewModel model)
    {
        try
        {
            // Get all active employees
            var employees = await _context.Employees
                .Where(e => e.Status == "Active")
                .OrderBy(e => e.Name)
                .Select(e => new EmployeeAttendance
                {
                    EmployeeId = e.EmployeeId,
                    EmployeeName = e.Name,
                    Role = e.Role,
                    Status = model.BulkStatus ?? "Present"
                })
                .ToListAsync();

            model.Employees = employees;
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", $"Error loading employees: {ex.Message}");
            model.Employees = new List<EmployeeAttendance>();
        }

        CheckIfDateHasSession(model);
    }

    private void CheckIfDateHasSession(AddAttendanceViewModel model)
    {
        try
        {
            // FIXED: removed HasValue since Date is DateTime
            var sessionExists = _context.AttendanceSessions
                .Any(s => s.Date.Date == model.AttendanceDate.Date);

            model.DateHasSession = sessionExists;
        }
        catch
        {
            model.DateHasSession = false;
        }
    }

    #endregion
    // Add these methods to your existing AttendanceViewController.cs

    #region Edit Attendance Actions

    // GET: attendance/edit/{date}
    [HttpGet("edit/{date:datetime}")]
    public async Task<IActionResult> Edit(DateTime date)
    {
        try
        {
            // Find session by date
            var session = await _context.AttendanceSessions
                .FirstOrDefaultAsync(s => s.Date.Date == date.Date);


            if (session == null)
            {
                TempData["Error"] = $"No attendance session found for {date:yyyy-MM-dd}";
                return RedirectToAction("Index");
            }

            // Get all attendance records for this session
            var attendanceRecords = await _context.Attendance
                .Where(a => a.SessionID == session.SessionID)
                .Include(a => a.Employee)
                .Select(a => new EmployeeAttendance
                {
                    EmployeeId = a.EmployeeId,
                    EmployeeName = a.Employee != null ? a.Employee.Name : "Unknown",
                    Role = a.Employee != null ? a.Employee.Role : "Unknown",
                    Status = a.Status ?? "Absent"
                })
                .ToListAsync();

            var viewModel = new EditAttendanceViewModel
            {
                AttendanceDate = session.Date,
                SessionId = session.SessionID,
                Employees = attendanceRecords
            };

            return View(viewModel);
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Error loading attendance for editing: {ex.Message}";
            return RedirectToAction("Index");
        }
    }

    // POST: attendance/edit/save
    [HttpPost("edit/save")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveEdit(EditAttendanceViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("Edit", model);
        }

        try
        {
            // Verify session exists
            var session = await _context.AttendanceSessions
                .FindAsync(model.SessionId);

            if (session == null)
            {
                TempData["Error"] = "Attendance session not found.";
                return RedirectToAction("Index");
            }

            // Get existing attendance records
            var existingAttendances = await _context.Attendance
                .Where(a => a.SessionID == model.SessionId)
                .ToListAsync();

            // Update or create attendance records
            if (model.Employees != null && model.Employees.Any())
            {
                foreach (var employee in model.Employees)
                {
                    var existingAttendance = existingAttendances
                        .FirstOrDefault(a => a.EmployeeId == employee.EmployeeId);

                    if (existingAttendance != null)
                    {
                        // Update existing record
                        existingAttendance.Status = employee.Status ?? "Absent";
                    }
                    else
                    {
                        // Create new record (in case new employees were added)
                        var newAttendance = new Attendance
                        {
                            SessionID = model.SessionId,
                            EmployeeId = employee.EmployeeId,
                            Status = employee.Status ?? "Absent"
                        };
                        _context.Attendance.Add(newAttendance);
                    }
                }

                // Remove attendance for employees who are no longer in the list
                var employeeIdsInModel = model.Employees.Select(e => e.EmployeeId).ToList();
                var recordsToRemove = existingAttendances
                    .Where(a => !employeeIdsInModel.Contains(a.EmployeeId))
                    .ToList();

                _context.Attendance.RemoveRange(recordsToRemove);

                // Update absents count in session
                session.Absents = model.Employees.Count(e => e.Status == "Absent");
                session.Date = model.AttendanceDate;
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = $"Attendance for {model.AttendanceDate:yyyy-MM-dd} updated successfully!";
            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Error updating attendance: {ex.Message}";
            return View("Edit", model);
        }
    }

    // POST: attendance/edit/applybulk
    [HttpPost("edit/applybulk")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ApplyBulkStatusEdit(EditAttendanceViewModel model)
    {
        if (!string.IsNullOrEmpty(model.BulkStatus) && model.Employees != null)
        {
            foreach (var employee in model.Employees)
            {
                employee.Status = model.BulkStatus;
            }
        }

        return View("Edit", model);
    }

    #endregion
}





