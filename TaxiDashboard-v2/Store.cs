using System;
using System.Collections.Generic;

namespace TaxiDashboard
{
    public class Account
    {
        public string Role, Name, Phone, Plate, Password;
    }

    public class Entry
    {
        public string Key;      // phone, name or plate: identifies the person
        public string Name;
        public string Detail;   // plate number or destination
        public string Status;
        public Entry Partner;   // assigned driver or passenger
        public string Stage;    // trip progress

        public bool OnTrip()
        {
            return Partner != null && Stage != "Trip completed";
        }
    }

    // All the data, shared by every screen
    public static class Store
    {
        public static readonly List<Entry> Drivers = new List<Entry>();
        public static readonly List<Entry> Passengers = new List<Entry>();

        // Waiting lines: the first item is first in line (FIFO)
        public static readonly List<Entry> DriverQueue = new List<Entry>();
        public static readonly List<Entry> PassengerQueue = new List<Entry>();

        public static readonly List<string> Activities = new List<string>();
        public static readonly List<string> Notifications = new List<string>();

        private static readonly List<Account> Accounts = new List<Account>();

        public static bool Register(Account account)
        {
            foreach (Account a in Accounts)
            {
                if (a.Phone == account.Phone) return false;
                if (account.Role == "Driver" && a.Plate == account.Plate) return false;
            }
            Accounts.Add(account);
            return true;
        }

        public static Account Login(string phone, string password)
        {
            return Accounts.Find(a => a.Phone == phone && a.Password == password);
        }

        public static bool JoinDriver(string name, string plate)
        {
            plate = plate.Trim().ToUpper();
            Entry driver = Drivers.Find(d => d.Key == plate);

            if (driver == null)
            {
                driver = new Entry { Key = plate, Detail = plate };
                Drivers.Add(driver);
            }
            else if (DriverQueue.Contains(driver) || driver.OnTrip())
            {
                return false;
            }

            driver.Partner = null;
            driver.Name = name;
            driver.Status = "Waiting";
            DriverQueue.Add(driver);
            Log(name + " (" + plate + ") joined the queue");
            AssignTaxis();
            return true;
        }

        public static bool RequestTaxi(string key, string name, string destination)
        {
            Entry passenger = Passengers.Find(p => p.Key == key);

            if (passenger == null)
            {
                passenger = new Entry { Key = key };
                Passengers.Add(passenger);
            }
            else if (PassengerQueue.Contains(passenger) || passenger.OnTrip())
            {
                return false;
            }

            passenger.Partner = null;
            passenger.Name = name;
            passenger.Detail = destination;
            passenger.Status = "Waiting";
            PassengerQueue.Add(passenger);
            Log(name + " requested a taxi to " + destination);
            AssignTaxis();
            return true;
        }

        public static void LeaveDriver(Entry driver)
        {
            if (!DriverQueue.Remove(driver)) return;
            driver.Status = "Left queue";
            Log(driver.Name + " left the queue");
        }

        public static void CancelRequest(Entry passenger)
        {
            if (!PassengerQueue.Remove(passenger)) return;
            passenger.Status = "Cancelled";
            Log(passenger.Name + " cancelled the request");
        }

        // Match the first waiting passenger with the first available driver
        private static void AssignTaxis()
        {
            while (DriverQueue.Count > 0 && PassengerQueue.Count > 0)
            {
                Entry driver = DriverQueue[0];
                Entry passenger = PassengerQueue[0];
                DriverQueue.RemoveAt(0);
                PassengerQueue.RemoveAt(0);

                driver.Status = "Assigned to " + passenger.Name + " (going to " + passenger.Detail + ")";
                passenger.Status = "Assigned to " + driver.Name + " (" + driver.Detail + ")";
                driver.Partner = passenger;
                passenger.Partner = driver;
                driver.Stage = passenger.Stage = "Taxi on the way";
                Log("Taxi " + driver.Detail + " assigned to " + passenger.Name);
                Notifications.Insert(0, passenger.Name + ": your driver is " + driver.Name);
            }
        }

        private static void Log(string message)
        {
            Activities.Insert(0, DateTime.Now.ToString("HH:mm") + "  " + message);
        }
    }
}
