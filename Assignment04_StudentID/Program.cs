using System;
using System.Collections.Generic;
using System.Globalization;

namespace Assignment04
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture =
                CultureInfo.GetCultureInfo("en-US");

            string line = "====================================";

            Console.WriteLine(line);
            Console.WriteLine("        SALES SUMMARY PROGRAM");
            Console.WriteLine(line);

            // 1. รับข้อมูลและแยกด้วยจุลภาค
            Console.Write("Enter sales: ");
            string input = Console.ReadLine() ?? "";
            string[] items = input.Split(',');

            // 2. ตรวจสอบและเก็บเฉพาะข้อมูลที่ถูกต้อง
            List<decimal> sales = new List<decimal>();
            int invalidCount = 0;

            foreach (string item in items)
            {
                string text = item.Trim();

                if (decimal.TryParse(text, out decimal amount) && amount > 0)
                {
                    sales.Add(amount);
                }
                else
                {
                    Console.WriteLine($"Invalid data: {text}");
                    invalidCount++;
                }
            }

            // 3. ถ้าไม่มีข้อมูลที่ถูกต้อง ให้จบโปรแกรม
            if (sales.Count == 0)
            {
                Console.WriteLine("No valid sales records.");
                Console.WriteLine(line);
                return;
            }

            // 4. หาผลรวม ค่าสูงสุด ค่าต่ำสุด และค่าเฉลี่ย
            decimal total = 0;
            decimal max = sales[0];
            decimal min = sales[0];

            foreach (decimal sale in sales)
            {
                total += sale;

                if (sale > max)
                {
                    max = sale;
                }

                if (sale < min)
                {
                    min = sale;
                }
            }

            decimal average = total / sales.Count;

            // 5. คัดลอกเป็น Array แล้วเรียงจากมากไปน้อย
            decimal[] sortedSales = sales.ToArray();
            Array.Sort(sortedSales);
            Array.Reverse(sortedSales);

            // 6. แสดงผลสรุป
            Console.WriteLine("------------ SALES SUMMARY ---------");
            Console.WriteLine($"Valid records   : {sales.Count}");
            Console.WriteLine($"Invalid records : {invalidCount}");
            Console.WriteLine($"Total sales     : {total:F2}");
            Console.WriteLine($"Average sales   : {average:F2}");
            Console.WriteLine($"Maximum sales   : {max:F2}");
            Console.WriteLine($"Minimum sales   : {min:F2}");

            Console.WriteLine("Original sales:");
            for (int i = 0; i < sales.Count; i++)
            {
                if (i > 0)
                {
                    Console.Write(", ");
                }
                Console.Write($"{sales[i]:F2}");
            }
            Console.WriteLine();

            Console.WriteLine("Sorted sales (Descending):");
            for (int i = 0; i < sortedSales.Length; i++)
            {
                if (i > 0)
                {
                    Console.Write(", ");
                }
                Console.Write($"{sortedSales[i]:F2}");
            }
            Console.WriteLine();

            // 7. ค้นหาและนับรายการที่ตรงกัน
            Console.Write("Enter amount to search: ");
            string searchText = (Console.ReadLine() ?? "").Trim();

            if (decimal.TryParse(searchText, out decimal target))
            {
                int found = 0;

                foreach (decimal sale in sales)
                {
                    if (sale == target)
                    {
                        found++;
                    }
                }

                Console.WriteLine($"Found: {found} record(s)");
            }
            else
            {
                Console.WriteLine("Invalid search amount.");
            }

            Console.WriteLine(line);
        }
    }
}
