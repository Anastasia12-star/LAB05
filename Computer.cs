using System;
using System.Collections.Generic;
using System.Text;

namespace LAB05
{
    internal class Computer
    {
        private double ram;
        private double hardDrive;
        private double price;
        public string Processor {  get; set; }
        public double Ram
        {
            get { return ram; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("ОЗУ должно быть больше 0");
                ram = value;
            }
        }
        public double HardDrive
        {
            get { return hardDrive; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("ОБъем диска должен быть больше 0");
                hardDrive = value;
            }
        }
        public double Price
        {
            get { return price; }
            set
            {
                if (value <= 0)                 
                    throw new ArgumentException("Цена должна быть больше 0");
                price = value;
            }
        }
        public Computer(string processor, double ram, double hardDrive, double price)
        {
            if (string.IsNullOrWhiteSpace(processor))
                throw new ArgumentNullException("Название процессора не может быть пустым");
            Processor = processor;
            Ram = ram;
            HardDrive = hardDrive;
            Price = price;
        }
        public bool IsGamingReady()
        {
            return Ram >= 8;
        }
        public double GetPricePerGB()
        {
            return Price / Ram;
        }
        public void PrintComputerInfo()
        {
            Console.WriteLine("Компьютер: ");
            Console.WriteLine("Процессор: " + Processor);
            Console.WriteLine("ОЗУ: " + Ram + " ГБ");
            Console.WriteLine("Жесткий диск: " + HardDrive + " ГБ");
            if (IsGamingReady())
                Console.WriteLine("Игровой: Да");
            else
                Console.WriteLine("Игровой: Нет");
            Console.WriteLine("Цена: " + Price);
            Console.WriteLine("Цена за 1 ГБ ОЗУ: " + GetPricePerGB().ToString("F2"));
            Console.WriteLine();
        }
    }
}
