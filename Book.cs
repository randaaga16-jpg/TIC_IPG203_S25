using System;

namespace TIC_IPG203_Project
{
    // 2. الوراثة: فئة الكتاب ترث جميع خصائص LibraryItem
    public class Book : LibraryItem
    {
        // خاصية إضافية تميز الكتاب عن غيره
        public string Author { get; set; }

        // المشيد (Constructor) يقوم بتمرير البيانات للفئة الأم (base)
        public Book(string id, string title, string author) : base(id, title)
        {
            Author = author;
        }

        // 4. تعدد الأشكال (Polymorphism): إعادة صياغة الدالة لعرض تفاصيل الكتاب
        public override void DisplayDetails()
        {
            Console.WriteLine($"[كتاب] الرقم: {ID} | العنوان: {Title} | المؤلف: {Author} | الحالة: {(IsAvailable ? "متوفر" : "مستعار")}");
        }
    }
}
