using System;
using System.Globalization;

namespace ParkingAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");

            const decimal MotorcycleRate = 10m;
            const decimal CarRate = 20m;
            const decimal MediumDiscount = 0.10m;
            const decimal HighDiscount = 0.20m;

            int menuChoice;

            do
            {
                // TODO 1: แสดงเมนู
                Console.WriteLine("=== Parking Fee ===");
                Console.WriteLine("1. Calculate parking fees");
                Console.WriteLine("0. Exit");
                Console.Write("Choice: ");

                // TODO 2: ตรวจสอบตัวเลือก
                if (!int.TryParse(Console.ReadLine(), out menuChoice))
                {
                    menuChoice = -1;
                }

                switch (menuChoice)
                {
                    case 1:
                    {
                        // TODO 2 (ต่อ): รับและตรวจสอบจำนวนรถ 1–20
                        int vehicleCount;
                        Console.Write("Vehicle count: ");
                        bool validCount = int.TryParse(Console.ReadLine(), out vehicleCount)
                                          && vehicleCount >= 1 && vehicleCount <= 20;
                        while (!validCount)
                        {
                            Console.WriteLine("Invalid input.");
                            Console.Write("Vehicle count: ");
                            validCount = int.TryParse(Console.ReadLine(), out vehicleCount)
                                         && vehicleCount >= 1 && vehicleCount <= 20;
                        }

                        // รีเซ็ตค่าสะสมทุกครั้งที่เริ่มรอบใหม่
                        decimal totalRevenue = 0m;
                        int motorcycleCount = 0;
                        int carCount = 0;

                        // TODO 3: วนรับประเภทรถและชั่วโมง
                        for (int vehicleNo = 1; vehicleNo <= vehicleCount; vehicleNo++)
                        {
                            int vehicleType;
                            Console.Write($"Vehicle {vehicleNo} type (1/2): ");
                            bool validType = int.TryParse(Console.ReadLine(), out vehicleType)
                                             && (vehicleType == 1 || vehicleType == 2);
                            while (!validType)
                            {
                                Console.WriteLine("Invalid input.");
                                Console.Write($"Vehicle {vehicleNo} type (1/2): ");
                                validType = int.TryParse(Console.ReadLine(), out vehicleType)
                                            && (vehicleType == 1 || vehicleType == 2);
                            }

                            int hours;
                            Console.Write("Hours: ");
                            bool validHours = int.TryParse(Console.ReadLine(), out hours)
                                              && hours >= 1 && hours <= 24;
                            while (!validHours)
                            {
                                Console.WriteLine("Invalid input.");
                                Console.Write("Hours: ");
                                validHours = int.TryParse(Console.ReadLine(), out hours)
                                             && hours >= 1 && hours <= 24;
                            }

                            // TODO 4: เลือกอัตราและนับจำนวนรถแต่ละประเภท
                            decimal hourlyRate = 0m;
                            switch (vehicleType)
                            {
                                case 1:
                                    hourlyRate = MotorcycleRate;
                                    motorcycleCount++;
                                    break;
                                case 2:
                                    hourlyRate = CarRate;
                                    carCount++;
                                    break;
                            }

                            // TODO 4 (ต่อ): เลือกส่วนลดตามชั่วโมง
                            decimal discountRate;
                            if (hours >= 10)
                            {
                                discountRate = HighDiscount;
                            }
                            else if (hours >= 5)
                            {
                                discountRate = MediumDiscount;
                            }
                            else
                            {
                                discountRate = 0m;
                            }

                            // TODO 5: คำนวณและสะสมผลรายคัน
                            decimal feeBeforeDiscount = hours * hourlyRate;
                            decimal discount = feeBeforeDiscount * discountRate;
                            decimal netFee = feeBeforeDiscount - discount;
                            totalRevenue += netFee;

                            Console.WriteLine($"Fee: {netFee:N2} Baht");
                        }

                        // TODO 6: แสดงรายงานสรุป
                        Console.WriteLine("=== Batch Summary ===");
                        Console.WriteLine($"Vehicles: {vehicleCount}");
                        Console.WriteLine($"Motorcycles: {motorcycleCount}");
                        Console.WriteLine($"Cars: {carCount}");
                        Console.WriteLine($"Total revenue: {totalRevenue:N2} Baht");
                        break;
                    }

                    case 0:
                        Console.WriteLine("Goodbye.");
                        break;

                    default:
                        Console.WriteLine("Invalid input.");
                        break;
                }

            } while (menuChoice != 0);
        }
    }
}