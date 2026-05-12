using System;
using System.Collections.Generic;

namespace TIC_IPG203_Project
{
    class Program
    {
        static void Main(string[] args)
        {
            // إنشاء قائمة تحتوي على أنواع مختلفة (تعدد الأشكال)
            List<LibraryItem> libraryInventory = new List<LibraryItem>();

            // إضافة كتاب ومجلة (وراثة)
            libraryInventory.Add(new Book("B001", "مقدمة في البرمجة", "أحمد علي"));
            libraryInventory.Add(new Magazine("M001", "مجلة التقنية", 45));

            Console.WriteLine("--- نظام إدارة المكتبة الذكي ---");

            // عرض التفاصيل لكل عنصر (Polymorphism)
            foreach (var item in libraryInventory)
            {
                item.DisplayDetails();
            }

            // تجربة الاستعارة
            Console.WriteLine("\nتنبيه: تم استعارة الكتاب الأول...");
            libraryInventory[0].CheckOut();

            // عرض الحالة بعد التعديل
            libraryInventory[0].DisplayDetails();

            Console.WriteLine("\nاضغط أي مفتاح للخروج...");
            Console.ReadKey();
        }
    }
}
