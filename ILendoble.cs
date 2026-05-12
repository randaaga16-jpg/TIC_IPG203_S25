namespace TIC_IPG203_Project
{
    // 1. التجريد: واجهة تحدد العمليات الأساسية لأي عنصر قابل للاستعارة
    public interface ILendable
    {
        void CheckOut();    // دالة الاستعارة
        void ReturnItem();  // دالة الإرجاع
        bool IsAvailable { get; } // خاصية لمعرفة حالة التوفر
    }
}
