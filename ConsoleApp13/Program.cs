using System;
using System.Collections;
using System.Collections.Generic;
//
// public static class GenericUtils
// {
//     //1
//     public static T Max3<T>(T a, T b, T c) where T : IComparable<T>
//     {
//         T max = a;
//         if (b.CompareTo(max) > 0) max = b;
//         if (c.CompareTo(max) > 0) max = c;
//         return max;
//     }
//
//     //2
//     public static T Min3<T>(T a, T b, T c) where T : IComparable<T>
//     {
//         T min = a;
//         if (b.CompareTo(min) < 0) min = b;
//         if (c.CompareTo(min) < 0) min = c;
//         return min;
//     }
//
//     //3
//     public static T SumArray<T>(T[] array)
//         where T : System.Numerics.IAdditionOperators<T, T, T>
//     {
//         if (array is null) throw new ArgumentNullException(nameof(array));
//
//         T sum = default!;
//         for (int i = 0; i < array.Length; i++)
//             sum += array[i];
//
//         return sum;
//     }
// }
//
// //4
// public class MyStack<T>
// {
//     private readonly List<T> _items = new();
//
//     public int Count => _items.Count;
//
//     public void Push(T item) => _items.Add(item);
//
//     public T Pop()
//     {
//         if (Count == 0) throw new InvalidOperationException("Стек пуст.");
//         int lastIndex = Count - 1;
//         T value = _items[lastIndex];
//         _items.RemoveAt(lastIndex);
//         return value;
//     }
//
//     public T Peek()
//     {
//         if (Count == 0) throw new InvalidOperationException("Стек пуст.");
//         return _items[Count - 1];
//     }
// }
//
// // 5
// public class MyQueue<T>
// {
//     private readonly LinkedList<T> _items = new();
//
//     public int Count => _items.Count;
//
//     public void Enqueue(T item) => _items.AddLast(item);
//
//     public T Dequeue()
//     {
//         if (Count == 0) throw new InvalidOperationException("Очередь пуста.");
//         T value = _items.First!.Value;
//         _items.RemoveFirst();
//         return value;
//     }
//
//     public T Peek()
//     {
//         if (Count == 0) throw new InvalidOperationException("Очередь пуста.");
//         return _items.First!.Value;
//     }
// }
//
// public class Program
// {
//     public static void Main()
//     {
//         Console.WriteLine("Max3(3, 10, 7) = " + GenericUtils.Max3(3, 10, 7));
//         Console.WriteLine("Min3(3, 10, 7) = " + GenericUtils.Min3(3, 10, 7));
//         Console.WriteLine("Max3(\"a\",\"z\",\"m\") = " + GenericUtils.Max3("a", "z", "m"));
//         Console.WriteLine("Min3(\"a\",\"z\",\"m\") = " + GenericUtils.Min3("a", "z", "m"));
//         int[] a1 = { 1, 2, 3, 4, 5 };
//         double[] a2 = { 1.5, 2.0, 3.25 };
//         Console.WriteLine("SumArray(int) = " + GenericUtils.SumArray(a1));
//         Console.WriteLine("SumArray(double) = " + GenericUtils.SumArray(a2));
//         var st = new MyStack<string>();
//         st.Push("one");
//         st.Push("two");
//         st.Push("three");
//         Console.WriteLine($"\nStack Count = {st.Count}");
//         Console.WriteLine("Stack Peek  = " + st.Peek());
//         Console.WriteLine("Stack Pop   = " + st.Pop());
//         Console.WriteLine("Stack Peek  = " + st.Peek());
//         Console.WriteLine($"Stack Count = {st.Count}");
//         var q = new MyQueue<int>();
//         q.Enqueue(10);
//         q.Enqueue(20);
//         q.Enqueue(30);
//         Console.WriteLine($"\nQueue Count = {q.Count}");
//         Console.WriteLine("Queue Peek  = " + q.Peek());
//         Console.WriteLine("Queue Deq   = " + q.Dequeue());
//         Console.WriteLine("Queue Peek  = " + q.Peek());
//         Console.WriteLine($"Queue Count = {q.Count}");
//     }
// }



// public class Alphabet : IEnumerable
// {
//     private char[] letters;
//
//     public Alphabet()
//     {
//         letters = new char[26];
//         for (int i = 0; i < 26; i++)
//             letters[i] = (char)('A' + i);
//     }
//
//     public IEnumerator GetEnumerator()
//     {
//         return letters.GetEnumerator();
//     }
// }
//
// class Program
// {
//     static void Main(string[] args)
//     {
//         Alphabet alphabet = new Alphabet();
//
//         foreach (char c in alphabet)
//             Console.Write(c + " ");
//     }
// }



// public class Apartment : IEnumerable
// {
//     private string[] residents;
//     private int count;
//
//     public int Number { get; }
//
//     public Apartment(int number, int maxResidents)
//     {
//         Number = number;
//         residents = new string[maxResidents];
//         count = 0;
//     }
//
//     public void AddResident(string name)
//     {
//         residents[count++] = name;
//     }
//
//     public IEnumerator GetEnumerator()
//     {
//         for (int i = 0; i < count; i++)
//             yield return residents[i];
//     }
// }
//
// public class House : IEnumerable
// {
//     private Apartment[] apartments;
//     private int count;
//
//     public House(int maxApartments)
//     {
//         apartments = new Apartment[maxApartments];
//         count = 0;
//     }
//
//     public void AddApartment(Apartment apartment)
//     {
//         apartments[count++] = apartment;
//     }
//
//     public IEnumerator GetEnumerator()
//     {
//         for (int i = 0; i < count; i++)
//             yield return apartments[i];
//     }
// }
//
// class Program
// {
//     static void Main(string[] args)
//     {
//         House house = new House(2);
//
//         Apartment a1 = new Apartment(1, 3);
//         a1.AddResident("Ivan");
//         a1.AddResident("Olga");
//
//         Apartment a2 = new Apartment(2, 2);
//         a2.AddResident("Mike");
//
//         house.AddApartment(a1);
//         house.AddApartment(a2);
//
//         foreach (Apartment apt in house)
//         {
//             Console.WriteLine("Apartment " + apt.Number);
//             foreach (string person in apt)
//                 Console.WriteLine("  Resident: " + person);
//         }
//     }
// }


// public class Car
// {
//     public string Brand;
//     public string Model;
//     public int Year;
//
//     public Car(string brand, string model, int year)
//     {
//         Brand = brand;
//         Model = model;
//         Year = year;
//     }
//
//     public override string ToString()
//     {
//         return Brand + " " + Model + " (" + Year + ")";
//     }
// }
//
// public class Garage : IEnumerable
// {
//     private Car[] cars;
//     private int count;
//
//     public Garage(int maxCars)
//     {
//         cars = new Car[maxCars];
//         count = 0;
//     }
//
//     public void AddCar(Car car)
//     {
//         cars[count++] = car;
//     }
//
//     public IEnumerator GetEnumerator()
//     {
//         for (int i = 0; i < count; i++)
//             yield return cars[i];
//     }
// }
//
// class Program
// {
//     static void Main()
//     {
//         Garage garage = new Garage(3);
//
//         garage.AddCar(new Car("BMW", "M5", 2018));
//         garage.AddCar(new Car("Audi", "A6", 2020)); 
//     //не люблю мерс;)
//         foreach (Car car in garage)
//             Console.WriteLine(car);
//     }
// }


// class SeaCreature
// {
//     public string Name;
//     public SeaCreature(string name) => Name = name;
//     public override string ToString() => Name;
// }
//
// class Shark : SeaCreature
// {
//     public Shark(string name) : base(name) { }
// }
//
// class Dolphin : SeaCreature
// {
//     public Dolphin(string name) : base(name) { }
// }
//
// class Oceanarium : IEnumerable
// {
//     private SeaCreature[] creatures = new SeaCreature[10];
//     private int count = 0;
//
//     public void Add(SeaCreature creature)
//     {
//         creatures[count++] = creature;
//     }
//
//     public IEnumerator GetEnumerator()
//     {
//         for (int i = 0; i < count; i++)
//             yield return creatures[i];
//     }
// }
//
// class Program
// {
//     static void Main()
//     {
//         Oceanarium oceanarium = new Oceanarium();
//         oceanarium.Add(new Shark("Shark"));
//         oceanarium.Add(new Dolphin("Dolphin"));
//
//         foreach (SeaCreature c in oceanarium)
//             Console.WriteLine(c);
//     }
// }


// class Player
// {
//     public string Name;
//     public int Number;
//
//     public Player(string name, int number)
//     {
//         Name = name;
//         Number = number;
//     }
//
//     public override string ToString() => $"{Number} {Name}";
// }
//
// class FootballTeam : IEnumerable
// {
//     private Player[] players = new Player[11];
//     private int count = 0;
//
//     public void Add(Player player)
//     {
//         players[count++] = player;
//     }
//
//     public IEnumerator GetEnumerator()
//     {
//         for (int i = 0; i < count; i++)
//             yield return players[i];
//     }
// }
//
// class Program
// {
//     static void Main()
//     {
//         FootballTeam team = new FootballTeam();
//         team.Add(new Player("Alex", 10));
//         team.Add(new Player("Max", 7));
//
//         foreach (Player p in team)
//             Console.WriteLine(p);
//     }
// }



// class Employee
// {
//     public string Name;
//     public string Job;
//
//     public Employee(string name, string job)
//     {
//         Name = name;
//         Job = job;
//     }
//
//     public override string ToString() => $"{Name} — {Job}";
// }
//
// class Cafe : IEnumerable
// {
//     private Employee[] employees = new Employee[20];
//     private int count = 0;
//
//     public void Add(Employee employee)
//     {
//         employees[count++] = employee;
//     }
//
//     public IEnumerator GetEnumerator()
//     {
//         for (int i = 0; i < count; i++)
//             yield return employees[i];
//     }
// }
//
// class Program
// {
//     static void Main()
//     {
//         Cafe cafe = new Cafe();
//         cafe.Add(new Employee("Anna", "Barista"));
//         cafe.Add(new Employee("Oleg", "Cook"));
//
//         foreach (Employee e in cafe)
//             Console.WriteLine(e);
//     }
// }

