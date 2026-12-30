using SmartWarehouse;
using SmartWarehouse.Models;
using SmartWarehouse.Repositories;
using SmartWarehouse.Services;

var users = new Repository<User>();
var products = new Repository<Product>();
var categories = new Repository<Category>();
var suppliers = new Repository<Supplier>();
var movements = new Repository<StockMovement>();

var authService = new AuthService(users);
var inventoryService = new InventoryService(products, categories, suppliers, movements);
var searchService = new SearchService(products);
var reportService = new ReportService(inventoryService);

var menu = new ConsoleMenu(authService, inventoryService, searchService, reportService);
menu.Setup();
// menu.Run();   // ana menüyü yazınca aç