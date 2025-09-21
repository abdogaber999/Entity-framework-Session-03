using Assignment_Session03_Solution.DatabaseContexts;
using Assignment_Session03_Solution.Models;

namespace Assignment_Session03_Solution
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q2- Apply CRUD Operations (Insert, Select, Update, Delete) to your database.

            #region a) Insert a new airline named "EgyptAir" with contact person "Ahmed Ali", phone "0123456789" and “0113654789”, and address "Cairo".
            //using (var context = new AirlineDbContext())
            //{
            //    var egyptAir = new Airline()
            //    {
            //        Name = "EgyptAir",
            //        ContactPerson = "Ahmed Ali",
            //        Address = "Cairo",
            //        AirlinePhones = new List<AirlinePhone>()
            //    {
            //        new AirlinePhone() { PhoneNumber = "0123456789" },
            //        new AirlinePhone() { PhoneNumber = "0113654789" }
            //    }
            //    };

            //    context.Airlines.Add(egyptAir);
            //    context.SaveChanges();
            //    Console.WriteLine("EgyptAir inserted successfully!");
            #endregion

            #region b) Add a new aircraft with model "Model01", capacity 180, and airline = "EgyptAir".

            //using (var context = new AirlineDbContext())
            //{

            //    var egyptAir = context.Airlines.FirstOrDefault(a => a.Name == "EgyptAir");

            //    if (egyptAir != null)
            //    {
            //        var aircraft = new AirCraft()
            //        {
            //            Model = "Model01",
            //            Capacity = 180,
            //            AirlineId = egyptAir.Id   // Connect With Airline
            //        };

            //        context.AirCrafts.Add(aircraft);
            //        context.SaveChanges();

            //        Console.WriteLine("Aircraft added successfully for EgyptAir!");
            //    }
            //    else
            //    {
            //        Console.WriteLine("EgyptAir not found. Please insert it first.");
            //    }
            //}

            #endregion

            #region c) Record a new transaction of amount 50000 with description "Tickets" for "EgyptAir".

            //using (var context = new AirlineDbContext())
            //{
            //    var egyptAir = context.Airlines.FirstOrDefault(a => a.Name == "EgyptAir");

            //    if (egyptAir != null)
            //    {
            //        var transaction = new Transaction()
            //        {
            //            Description = "Tickets",
            //            Amount = 50000,
            //            Date = DateTime.Now,
            //            AirlineId = egyptAir.Id
            //        };

            //        context.Transactions.Add(transaction);
            //        context.SaveChanges();

            //        Console.WriteLine("Transaction recorded successfully for EgyptAir!");
            //    }
            //    else
            //    {
            //        Console.WriteLine("EgyptAir not found. Please insert it first.");
            //    }
            //}

            #endregion

            #region d) Select all employees who work in "EgyptAir".

            #region insert real data to select
            //using (var context = new AirlineDbContext())
            //{

            //    var egyptAir = context.Airlines.FirstOrDefault(a => a.Name == "EgyptAir");

            //    if (egyptAir != null)
            //    {
            //        var emp1 = new Employee
            //        {
            //            Name = "Omar Khaled",
            //            Address = "Cairo",
            //            Gender = "Male",
            //            Position = "Pilot",
            //            BD_Year = 1980,
            //            BD_Month = 5,
            //            BD_Day = 10,
            //            Qualifications = "Aviation Engineering",
            //            AirlineId = egyptAir.Id   
            //        };

            //        var emp2 = new Employee
            //        {
            //            Name = "Sara Adel",
            //            Address = "Alexandria",
            //            Gender = "Female",
            //            Position = "Flight Attendant",
            //            BD_Year = 1995,
            //            BD_Month = 8,
            //            BD_Day = 22,
            //            Qualifications = "Hospitality",
            //            AirlineId = egyptAir.Id
            //        };

            //        context.Employees.AddRange(emp1, emp2);
            //        context.SaveChanges();

            //        Console.WriteLine("Employees added to EgyptAir successfully!");
            //    }
            //} 
            #endregion

            //using (var context = new AirlineDbContext())
            //{
            //    var employees = context.Employees
            //                           .Where(e => e.Airline.Name == "EgyptAir")
            //                           .ToList();

            //    foreach (var emp in employees)
            //    {
            //        Console.WriteLine($"{emp.Name} - {emp.Position}");
            //    }
            //}

            #endregion

            #region e) Show all transactions (id, description, amount) recorded by "EgyptAir".
            //using (var context = new AirlineDbContext())
            //{
            //    var transactions = context.Transactions
            //                              .Where(t => t.Airline.Name == "EgyptAir")
            //                              .Select(t => new
            //                              {
            //                                  t.Id,
            //                                  t.Description,
            //                                  t.Amount
            //                              })
            //                              .ToList();

            //    foreach (var tr in transactions)
            //    {
            //        Console.WriteLine($"ID: {tr.Id}, Description: {tr.Description}, Amount: {tr.Amount}");
            //    }
            //}
            #endregion

            #region f) Get the total number of employees working in each airline.
            //// Grouping and Counting
            //using (var context = new AirlineDbContext())
            //{
            //    var result = context.Employees
            //                        .GroupBy(e => e.Airline.Name)
            //                        .Select(g => new
            //                        {
            //                            AirlineName = g.Key,
            //                            EmployeeCount = g.Count()
            //                        })
            //                        .ToList();

            //    foreach (var item in result)
            //    {
            //        Console.WriteLine($"Airline: {item.AirlineName}, Employees: {item.EmployeeCount}");
            //    }
            //}

            #endregion

            #region g) Change the capacity of the “Model01”  aircraft to 200.
            //// update
            //using (var context = new AirlineDbContext())
            //{
            //    var aircraft = context.AirCrafts
            //                          .FirstOrDefault(a => a.Model == "Model01");

            //    if (aircraft != null)
            //    {
            //        aircraft.Capacity = 200;
            //        context.SaveChanges();
            //        Console.WriteLine("Aircraft capacity updated successfully!");
            //    }
            //    else
            //    {
            //        Console.WriteLine("Aircraft not found.");
            //    }
            //}

            #endregion

            #region h) Delete all transactions older than 2020.

            //using (var context = new AirlineDbContext())
            //{
            //    var oldTransactions = context.Transactions
            //                                 .Where(t => t.TransactionDate.Year < 2020)
            //                                 .ToList();

            //    if (oldTransactions.Any())
            //    {
            //        context.Transactions.RemoveRange(oldTransactions);
            //        context.SaveChanges();
            //        Console.WriteLine("Old transactions deleted successfully!");
            //    }
            //    else
            //    {
            //        Console.WriteLine("No old transactions found.");
            //    }
            //}


            #endregion

            #region i) Insert a new route from "Cairo" to "Dubai", classification "International", distance 2400 km.
            //using (var ctx = new AirlineDbContext())
            //{

            //    var aircraft = ctx.AirCrafts.FirstOrDefault(a => a.Model == "Model01");

            //    if (aircraft == null)
            //    {

            //        var egyptAir = ctx.Airlines.FirstOrDefault(a => a.Name == "EgyptAir");
            //        if (egyptAir == null)
            //        {
            //            egyptAir = new Airline
            //            {
            //                Name = "EgyptAir",
            //                ContactPerson = "Ahmed Ali",
            //                Address = "Cairo"
            //            };
            //            ctx.Airlines.Add(egyptAir);
            //            ctx.SaveChanges();
            //        }


            //        aircraft = new AirCraft
            //        {
            //            Model = "Model01",
            //            Capacity = 180,
            //            AirlineId = egyptAir.Id
            //        };
            //        ctx.AirCrafts.Add(aircraft);
            //        ctx.SaveChanges();
            //    }


            //    var newRoute = new Route
            //    {
            //        Origin = "Cairo",
            //        Destination = "Dubai",
            //        Classification = "International",
            //        Distance = 2400,
            //        NumOfPassengers = 0,
            //        Price = 0m,
            //        Departure = DateTime.Now,                
            //        Arrival = DateTime.Now.AddHours(4),     
            //        Duration = 4.0,
            //        AirCraftId = aircraft.Id
            //    };

            //    ctx.Routes.Add(newRoute);
            //    ctx.SaveChanges();

            //    Console.WriteLine($"Route inserted (Id = {newRoute.Id}) from {newRoute.Origin} to {newRoute.Destination}.");
            //}



            #endregion

            #region j) Assign  “Model01”  aircraft to Route From  "Cairo" to "Dubai". With duration 4 hours, price 3000 LE

            using (var context = new AirlineDbContext())
            {
                
                var aircraft = context.AirCrafts.FirstOrDefault(a => a.Model == "Model01");

               
                var route = context.Routes.FirstOrDefault(r => r.Origin == "Cairo" && r.Destination == "Dubai");

                if (aircraft != null && route != null)
                {
                    
                    route.AirCraftId = aircraft.Id;

                    
                    route.Duration = 4; 
                    route.Price = 3000;

                    context.SaveChanges();
                    Console.WriteLine("Route updated and aircraft assigned successfully!");
                }
                else
                {
                    Console.WriteLine("Either aircraft or route not found.");
                }
            }




            #endregion



        }






        #endregion
    }
    
}
