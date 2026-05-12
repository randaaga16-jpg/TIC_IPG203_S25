using System;

namespace TIC_IPG203_Project
{
    // 2. الوراثة: فئة المجلة ترث أيضاً من LibraryItem
    public class Magazine : LibraryItem
    {
        public int IssueNumber { get; set; }

        public Magazine(string id, string title, int issueNumber) : base(id, title)
        {
            IssueNumber = issueNumber;
        }

        // 4. تعدد الأشكال: عرض تفاصيل المجلة بشكل مختلف عن الكتاب
        public override void DisplayDetails()
        {
            Console.WriteLine($"[مجلة] الرقم: {ID} | العنوان: {Title} | رقم العدد: {IssueNumber} | الحالة: {(IsAvailable ? "متوفرة" : "مستعارة")}");
        }
    }
}
