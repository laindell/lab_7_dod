using System;
using System.Windows.Forms;

namespace Lab_7_dod
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string output = "---------------------------------------додаткове---------------------------------------\n\n";

            // Абстракція + Успадкування
            Vehicle myCar = new Car("BMW", 120, 80);
            Vehicle myTesla = new ElectricCar("Tesla", 150, 95);

            // Поліморфізм: виклик різних реалізацій одного методу
            output += myCar.Move() + "\n";
            output += myTesla.Move() + "\n\n";

            // Інкапсуляція через властивості
            myCar.Speed = -50; // не спрацює (інкапсуляція обмежує)
            output += myCar.Info() + "\n";
            output += myTesla.Info() + "\n";

            MessageBox.Show(output, "Результат");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }
    }

    // Абстрактний клас описує загальні риси транспортного засобу.
    public abstract class Vehicle
    {
        // Поля приховані, доступ через властивості
        private string brand;
        private double speed;

        public string Brand
        {
            get { return brand; }
            set { brand = value; }
        }

        public double Speed
        {
            get { return speed; }
            set { speed = value < 0 ? 0 : value; } // не допускаємо від’ємної швидкості
        }

        // Конструктор базового класу
        public Vehicle(string brand, double speed)
        {
            this.Brand = brand;
            this.Speed = speed;
        }

        //Поліморфізм (через віртуальний метод) 
        public virtual string Move()
        {
            return $"{Brand} рухається зі швидкістю {Speed} км/год.";
        }

        // Абстрактний метод — реалізація в нащадках
        public abstract string Info();
    }

    // Клас Car наслідує Vehicle
    public class Car : Vehicle
    {
        public int FuelLevel { get; set; }

        public Car(string brand, double speed, int fuel) : base(brand, speed)
        {
            FuelLevel = fuel;
        }

        // Поліморфізм: перевизначення методу Move
        public override string Move()
        {
            return $"{Brand} їде по дорозі зі швидкістю {Speed} км/год, рівень палива {FuelLevel}%.";
        }

        public override string Info()
        {
            return $"Авто {Brand} має швидкість {Speed} км/год і рівень палива {FuelLevel}%.";
        }
    }

    // Клас ElectricCar наслідує Car і перевизначає методи
    public class ElectricCar : Car
    {
        public int Battery { get; set; }

        public ElectricCar(string brand, double speed, int battery)
            : base(brand, speed, 0)
        {
            Battery = battery;
        }

        public override string Move()
        {
            return $"{Brand} (електрокар) рухається безшумно зі швидкістю {Speed} км/год. Заряд батареї: {Battery}%.";
        }

        public override string Info()
        {
            return $"Електрокар {Brand}: швидкість {Speed} км/год, заряд {Battery}%.";
        }
    }

    
}
