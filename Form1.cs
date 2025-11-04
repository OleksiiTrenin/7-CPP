using System;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    // Стан рейсу / польоту 
    public enum FlightState
    {
        AtGate,     // стоїть біля гейту
        Taxiing,    // руління
        TakingOff,  // зліт
        InAir,      // у повітрі
        Landing,    // посадка
        Parked      // на стоянці
    }

    public partial class Form1 : Form
    {
        public static string newline = "\r";  
        public static string sumText = "";   // журнал виконання (праворуч)
        public static string PlanText = "";   // план (ліворуч)
        public static int j = 1;              // лічильник рядків журналу

        public Form1()
        {
            InitializeComponent();
            
        }

        /* ---------------- ООП-МОДЕЛЬ: Аеропорт і літаки ----------------
         * Демонструємо: інкапсуляцію (поля+властивості), успадкування,
         * поліморфізм (virtual/override), перевантаження методів,
         * виклик методу базового класу (base.*), out-параметр.
         * -------------------------------------------------------------- */

       
        public class Aircraft
        {
            
            string model;
            double mass, fuel, speed; // т, л, км/год

          
            public string Model { get => model; set => model = value; }
            public double Mass { get => mass; set => mass = value; }
            public double Fuel { get => fuel; set => fuel = value; }
            public double Speed { get => speed; set => speed = value; }

            // Віртуальний метод руління
            public virtual double Taxi(double t, double v)
            {
                Form1.sumText += $"{Form1.j}. Виконано метод Taxi(double, double) класу Aircraft{Form1.newline}";
                Form1.j++;
                return t * v;
            }

            // Віртуальний політ без вітру
            public virtual double Fly(double t, double v)
            {
                Form1.sumText += $"{Form1.j}. Виконано метод Fly(double, double) класу Aircraft{Form1.newline}";
                Form1.j++;
                return t * v;
            }

            // Заправка 
            public virtual double Refuel(
               double tOperate,        // 1) час "операції" для розрахунку ефекту
               out double fuelAdded,   //    скільки ПАЛЬНОГО реально додали (вихідний параметр)
               double rate,            // 2) швидкість заправки (л/год)
               double t1               // 3) тривалість фактичної заправки (год)
                 )
               {
                fuelAdded = rate * t1;
                Fuel += fuelAdded;
                double effect = tOperate * (Speed > 0 ? Speed : 1); 
                Form1.sumText += $"{Form1.j}. Виконано метод Refuel(double, out double, double, double) класу Aircraft (додали {fuelAdded} л){Form1.newline}";
                Form1.j++;
                return effect;
            }
        }

        // Нащадок 1: звичайний літак
        public class Plane : Aircraft
        {
            
            public virtual double Fly(double t, double v, double headwind)
            {
                Form1.sumText += $"{Form1.j}. Виконано метод Fly(double, double, double) класу Plane{Form1.newline}";
                Form1.j++;
                double groundSpeed = v - headwind;
                return t * groundSpeed;
            }

            
            public virtual void Landed(bool success, ref int count)
            {
                if (success) count++;
                Form1.sumText += $"{Form1.j}. Виконано метод Landed(bool, ref int) класу Plane. Кількість успішних посадок = {count}{Form1.newline}";
                Form1.j++;
            }

           
            public double FlyBase(double t, double v)
            {
                return base.Fly(t, v);
            }
        }

        // Нащадок 2: пасажирський літак
        public class Airliner : Plane
        {
            FlightState state;

            public FlightState State { get => state; set => state = value; }
            public bool OutOfService => state == FlightState.Parked;

            public Airliner(FlightState initial)
            {
                Form1.sumText += $"{Form1.j}. Виконано конструктор Airliner(FlightState){Form1.newline}";
                Form1.j++;
                state = initial;
                Mass = 60.0;   // т
                Speed = 800;    // км/год
                Fuel = 5000;   // л
                Model = "Boeing 737";
            }

            
            public void Landed(bool success, ref int flightsA, ref int flightsB)
            {
                if (success)
                {
                    if (state == FlightState.Landing || state == FlightState.AtGate) flightsA++;
                    else flightsB++;
                }
                Form1.sumText += $"{Form1.j}. Виконано метод Landed(bool, ref int, ref int) класу Airliner{Form1.newline}";
                Form1.j++;
            }

            // Перевизначення
            public override void Landed(bool success, ref int count)
            {
                if (success) count++;
                Form1.sumText += $"{Form1.j}. Виконано override Landed(bool, ref int) класу Airliner{Form1.newline}";
                Form1.j++;
            }

            // Перевизначений політ із урахуванням маси
            public override double Fly(double t, double v, double headwind)
            {
                Form1.sumText += $"{Form1.j}. Виконано override Fly(double, double, double) класу Airliner{Form1.newline}";
                Form1.j++;
                double groundSpeed = v - headwind - (Mass * 0.02);
                return t * groundSpeed;
            }

         
            public void ChangeState(FlightState newState)
            {
                state = newState;
                Form1.sumText += $"{Form1.j}. Виконано метод ChangeState(FlightState) класу Airliner. Новий стан: {state}{Form1.newline}";
                Form1.j++;
            }

            public void ServiceCheck()
            {
                Form1.sumText += $"{Form1.j}. Виконано метод ServiceCheck() класу Airliner — технічний огляд виконано{Form1.newline}";
                Form1.j++;
            }
        }

        // ---------------- Обробники кнопок ----------------

        private void button1_Click(object sender, EventArgs e)
        {
          
            PlanText = "Планується зробити:" + newline;
            sumText = "Початок демонстрації ООП (аеропорт/літаки)" + newline;
            j = 1;
            int i = 1;
            label2.Text = sumText + newline;

            // 1) Створюмо пасажирський літак
            PlanText += $"{i}. Створити екземпляр Airliner із початковим станом FlightState.AtGate{newline}"; i++;
            var liner = new Airliner(FlightState.AtGate);

            // Початкові параметри 
            int landA = 0, landB = 0;
            liner.Mass = 62.5;
            liner.Speed = 830;
            liner.State = FlightState.Taxiing;

            // 2) override Landed
            PlanText += $"{i}. Викликати override Landed(true, ref landA) у Airliner{newline}"; i++;
            liner.Landed(true, ref landA);

            // 3) перевантаження Landed
            PlanText += $"{i}. Викликати Landed(true, ref landA, ref landB) у Airliner{newline}"; i++;
            liner.Landed(true, ref landA, ref landB);

            // 4) Refuel
            PlanText += $"{i}. Викликати Refuel(2, out added, 600, 0.2) у базового Aircraft{newline}"; i++;
            double added, tmp;
            tmp = liner.Refuel(2, out added, 600, 0.2);

            // 5) Taxi(0.5, 20)
            PlanText += $"{i}. Викликати Taxi(0.5, 20){newline}"; i++;
            tmp = liner.Taxi(0.5, 20);

            // 6) FlyBase(1, 800) 
            PlanText += $"{i}. Викликати FlyBase(1, 800) у Plane (викличе Aircraft.Fly){newline}"; i++;
            tmp = liner.FlyBase(1, 800);

            // 7) override
            PlanText += $"{i}. Викликати override Fly(2, 820, 30) у Airliner{newline}"; i++;
            tmp = liner.Fly(2, 820, 30);

            // 8) Зміна стану рейсу
            PlanText += $"{i}. Викликати ChangeState(FlightState.Landing) у Airliner{newline}"; i++;
            liner.ChangeState(FlightState.Landing);

            // 9) Сервісна перевірка
            PlanText += $"{i}. Викликати ServiceCheck() у Airliner{newline}"; i++;
            liner.ServiceCheck();

            // Вивід
            label1.Text = PlanText;
            label2.Text = sumText;
        }

        private void button2_Click(object sender, EventArgs e) => this.Close();

       
        private void label1_Click(object sender, EventArgs e) { }
    }
}
