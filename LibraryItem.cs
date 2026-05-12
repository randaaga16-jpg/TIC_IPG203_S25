namespace TIC_IPG203_Project
{
    // 1. التجريد: فئة مجردة لا يمكن إنشاء كائن منها مباشرة
    public abstract class LibraryItem : ILendable
    {
        // 3. التغليف: الحقول خاصة (private) لحماية البيانات
        private string _id;
        private string _title;
        private bool _isAvailable = true;

        // خصائص للوصول للبيانات (Encapsulation)
        public string ID { get => _id; init => _id = value; }
        public string Title { get => _title; set => _title = value; }
        public bool IsAvailable => _isAvailable;

        public LibraryItem(string id, string title)
        {
            _id = id;
            _title = title;
        }

        // دالة مجردة (Abstract Method) يجب على الفئات الوارثة برمجتها
        public abstract void DisplayDetails();

        // تنفيذ دوال الواجهة
        public virtual void CheckOut() => _isAvailable = false;
        public virtual void ReturnItem() => _isAvailable = true;
    }
}
