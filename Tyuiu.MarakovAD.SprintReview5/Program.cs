using System;
using System.Collections.Generic;

namespace Tyuiu.MarakovAD.SprintReview5
{
    public enum OrderStatus
    {
        Created,
        InProgress,
        Completed
    }

    public delegate void OrderStatusChangedHandler(Order order, OrderStatus oldStatus, OrderStatus newStatus);

    public abstract class Person
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public Person(string firstName, string lastName)
        {
            FirstName = firstName;
            LastName = lastName;
        }

        public string GetFullName()
        {
            return $"{FirstName} {LastName}";
        }

        public virtual string GetInfo()
        {
            return $"Человек: {GetFullName()}";
        }

        public bool MatchesName(string search)
        {
            return GetFullName().Contains(search, StringComparison.OrdinalIgnoreCase);
        }
    }

    public class Employee : Person
    {
        public string Position { get; set; }
        public int OrdersProcessed { get; private set; }

        public Employee(string firstName, string lastName, string position) 
            : base(firstName, lastName)
        {
            Position = position;
            OrdersProcessed = 0;
        }

        public override string GetInfo()
        {
            return $"Сотрудник: {GetFullName()} | Должность: {Position} | Обработано заказов: {OrdersProcessed}";
        }

        public void IncrementProcessedOrders()
        {
            OrdersProcessed++;
        }

        public void ReceiveNotification(Order order, OrderStatus oldStatus, OrderStatus newStatus)
        {
            if (order.AssignedEmployee == this)
            {
                Console.WriteLine($"[УВЕДОМЛЕНИЕ для {GetFullName()}]: Заказ №{order.OrderId} ({order.Description}) изменил статус с '{oldStatus}' на '{newStatus}'.");
            }
        }
    }

    public class Customer : Person
    {
        public string PhoneNumber { get; set; }

        public Customer(string firstName, string lastName, string phoneNumber) 
            : base(firstName, lastName)
        {
            PhoneNumber = phoneNumber;
        }

        public override string GetInfo()
        {
            return $"Заказчик: {GetFullName()} | Телефон: {PhoneNumber}";
        }

        public void UpdatePhone(string newPhone)
        {
            PhoneNumber = newPhone;
        }

        public string GetContactCard()
        {
            return $"{GetFullName()} (тел. {PhoneNumber})";
        }
    }

    public class Order
    {
        private static int _nextId = 1;

        public int OrderId { get; private set; }
        public string Description { get; set; }
        public Customer OrderCustomer { get; set; }
        public Employee AssignedEmployee { get; private set; }
        public OrderStatus Status { get; private set; }
        public DateTime CreatedAt { get; private set; }

        public event OrderStatusChangedHandler StatusChanged;

        public Order(string description, Customer customer)
        {
            OrderId = _nextId++;
            Description = description;
            OrderCustomer = customer;
            Status = OrderStatus.Created;
            CreatedAt = DateTime.Now;
        }

        public void AssignEmployee(Employee employee)
        {
            AssignedEmployee = employee;
            StatusChanged += employee.ReceiveNotification;
        }

        public void ChangeStatus(OrderStatus newStatus)
        {
            if (Status == newStatus) return;

            OrderStatus oldStatus = Status;
            Status = newStatus;

            if (newStatus == OrderStatus.Completed && AssignedEmployee != null)
            {
                AssignedEmployee.IncrementProcessedOrders();
            }

            StatusChanged?.Invoke(this, oldStatus, newStatus);
        }

        public string GetOrderDetails()
        {
            string empName = AssignedEmployee != null ? AssignedEmployee.GetFullName() : "Не назначен";
            return $"Заказ №{OrderId} | Описание: {Description} | Заказчик: {OrderCustomer.GetFullName()} | " +
                   $"Статус: {Status} | Ответственный: {empName} | Дата: {CreatedAt:dd.MM.yyyy HH:mm}";
        }
    }

    public class Company
    {
        public string Name { get; set; }
        public List<Employee> Employees { get; private set; }
        public List<Customer> Customers { get; private set; }
        public List<Order> Orders { get; private set; }

        public Company(string name)
        {
            Name = name;
            Employees = new List<Employee>();
            Customers = new List<Customer>();
            Orders = new List<Order>();
        }

        public void AddEmployee(Employee employee)
        {
            Employees.Add(employee);
        }

        public void AddCustomer(Customer customer)
        {
            Customers.Add(customer);
        }

        public Order CreateOrder(string description, Customer customer)
        {
            if (!Customers.Contains(customer))
            {
                AddCustomer(customer);
            }
            Order newOrder = new Order(description, customer);
            Orders.Add(newOrder);
            return newOrder;
        }

        public void AssignEmployeeToOrder(int orderId, Employee employee)
        {
            Order order = Orders.Find(o => o.OrderId == orderId);
            if (order != null && Employees.Contains(employee))
            {
                order.AssignEmployee(employee);
                Console.WriteLine($"-> Сотрудник {employee.GetFullName()} назначен на заказ №{orderId}.");
            }
            else
            {
                Console.WriteLine("Ошибка: заказ или сотрудник не найдены.");
            }
        }

        public void PrintOrdersByStatus(OrderStatus status)
        {
            Console.WriteLine($"--- Заказы со статусом '{status}' ---");
            bool found = false;
            foreach (var order in Orders)
            {
                if (order.Status == status)
                {
                    Console.WriteLine(order.GetOrderDetails());
                    found = true;
                }
            }
            if (!found) Console.WriteLine("Заказов с таким статусом нет.");
        }

        public void PrintOrdersByCustomer(Customer customer)
        {
            Console.WriteLine($"--- Заказы клиента: {customer.GetFullName()} ---");
            bool found = false;
            foreach (var order in Orders)
            {
                if (order.OrderCustomer == customer)
                {
                    Console.WriteLine(order.GetOrderDetails());
                    found = true;
                }
            }
            if (!found) Console.WriteLine("У этого заказчика пока нет заказов.");
        }

        public void PrintEmployeesReport()
        {
            Console.WriteLine($"=== ОТЧЕТ ПО СОТРУДНИКАМ КОМПАНИИ «{Name}» ===");
            foreach (var emp in Employees)
            {
                Console.WriteLine(emp.GetInfo());
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Company myCompany = new Company("ТехноСервис");

            Employee emp1 = new Employee("Иван", "Петров", "Менеджер");
            Employee emp2 = new Employee("Анна", "Смирнова", "Инженер");
            myCompany.AddEmployee(emp1);
            myCompany.AddEmployee(emp2);

            Customer cust1 = new Customer("Алексей", "Иванов", "+7-900-111-22-33");
            Customer cust2 = new Customer("Мария", "Козлова", "+7-900-444-55-66");
            myCompany.AddCustomer(cust1);
            myCompany.AddCustomer(cust2);

            Order order1 = myCompany.CreateOrder("Ремонт ноутбука", cust1);
            Order order2 = myCompany.CreateOrder("Настройка сети Wi-Fi", cust2);
            Order order3 = myCompany.CreateOrder("Замена экрана смартфона", cust1);

            Console.WriteLine("=== НАЗНАЧЕНИЕ ОТВЕТСТВЕННЫХ ===");
            myCompany.AssignEmployeeToOrder(order1.OrderId, emp1);
            myCompany.AssignEmployeeToOrder(order2.OrderId, emp2);
            myCompany.AssignEmployeeToOrder(order3.OrderId, emp1);

            Console.WriteLine("=== ИЗМЕНЕНИЕ СТАТУСОВ (РАБОТА СОБЫТИЙ И ДЕЛЕГАТОВ) ===");
            order1.ChangeStatus(OrderStatus.InProgress);
            order1.ChangeStatus(OrderStatus.Completed);

            order2.ChangeStatus(OrderStatus.InProgress);

            order3.ChangeStatus(OrderStatus.InProgress);
            order3.ChangeStatus(OrderStatus.Completed);

            myCompany.PrintOrdersByStatus(OrderStatus.InProgress);
            myCompany.PrintOrdersByStatus(OrderStatus.Completed);
            myCompany.PrintOrdersByCustomer(cust1);

            myCompany.PrintEmployeesReport();

            Console.WriteLine("=== ВСЕ УЧАСТНИКИ СИСТЕМЫ (Полиморфизм) ===");
            List<Person> people = new List<Person> { emp1, emp2, cust1, cust2 };
            foreach (Person person in people)
            {
                Console.WriteLine(person.GetInfo());
            }
        }
    }
}
