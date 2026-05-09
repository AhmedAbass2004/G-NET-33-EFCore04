using Microsoft.EntityFrameworkCore;

using var context = new BankContext();
context.Database.Migrate();

var menu = new MenuService(context);
menu.Run();
