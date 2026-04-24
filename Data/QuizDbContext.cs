using Microsoft.EntityFrameworkCore;
using OOPAlgoQuizGame.Models;

namespace OOPAlgoQuizGame.Data
{
    public class QuizDbContext : DbContext
    {
        public QuizDbContext(DbContextOptions<QuizDbContext> options) : base(options) { }

        public DbSet<Question> Questions { get; set; }
        public DbSet<Winner> Winners { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var questions = GetSeedQuestions();
            modelBuilder.Entity<Question>().HasData(questions);
        }

        private static List<Question> GetSeedQuestions()
        {
            var questions = new List<Question>();
            int id = 1;

            // The questions are converted to Egyptian Arabic (colloquial).
            // No category property anymore — questions are mixed in one pool.

            // Example: IQ / general knowledge / history / programming mixed questions.

            questions.Add(new Question
            {
                Id = id++,
                QuestionText = "أيه الحاجة اللي بنقيسها علشان نعرف سرعة تنفيذ خوارزمية؟",
                OptionA = "عدد الأسطر في الكود",
                OptionB = "التعقيد الزمني (Time complexity)",
                OptionC = "حجم الملف",
                OptionD = "عدد المتغيرات",
                CorrectAnswer = "B",
                Explanation = "التعقيد الزمني (مثلاً O(n), O(log n)) بيورينا ازاي زمن التنفيذ بيتغير مع حجم المدخلات."
            });

            questions.Add(new Question
            {
                Id = id++,
                QuestionText = "أكتر حاجة بتميز الStack هي إيه؟",
                OptionA = "FIFO — الأول يدخل يكون الأول يخرج",
                OptionB = "LIFO — الأخير يدخل هو الأول يخرج",
                OptionC = "بيخزن بيانات بشكل مرتب حسب القيمة",
                OptionD = "بيستخدم في قواعد البيانات بس",
                CorrectAnswer = "B",
                Explanation = "الStack بيشتغل بنظام LIFO، يعني آخر حاجة دخلت هي الأولى اللي بتطلع."
            });

            questions.Add(new Question
            {
                Id = id++,
                QuestionText = "اللي اكتشف قانون الجاذبية العامة كان مين؟",
                OptionA = "ألبرت أينشتاين",
                OptionB = "نيوتن",
                OptionC = "جاليليو",
                OptionD = "أرخميدس",
                CorrectAnswer = "B",
                Explanation = "إسحاق نيوتن هو اللي وصف قانون الجذب العام في القرن السابع عشر."
            });

            questions.Add(new Question
            {
                Id = id++,
                QuestionText = "في الحياة اليومية، إيه معنى كلمة 'تحليل'؟",
                OptionA = "تفكيك الحاجة لأجزاء بسيطة علشان نفهمها",
                OptionB = "دمج حاجتين في حاجة واحدة",
                OptionC = "نسخ حاجة من مكان لمكان",
                OptionD = "تخزين البيانات",
                CorrectAnswer = "A",
                Explanation = "التحليل يعني نفصل المشكلة لأجزاء أصغر عشان نقدر نفهمها ونحلها."
            });

            questions.Add(new Question
            {
                Id = id++,
                QuestionText = "أشهَر نهر في مصر اسمه إيه؟",
                OptionA = "النيل",
                OptionB = "الفرات",
                OptionC = "التيغر",
                OptionD = "الأمازون",
                CorrectAnswer = "A",
                Explanation = "نهر النيل بيمر عبر مصر وهو أهم نهر في تاريخ البلد."
            });

            questions.Add(new Question
            {
                Id = id++,
                QuestionText = "لو عايز ترفع أداء صفحة ويب بسيطة، أهم حاجة تعملها إيه؟",
                OptionA = "تزود الصور الكبيرة على الصفحة",
                OptionB = "تقلل حجم الموارد وتحسن التحميل (minify, compress, lazy load)",
                OptionC = "تكتب كل الكود في ملف واحد كبير",
                OptionD = "تضيف تأثيرات متحركة كتير",
                CorrectAnswer = "B",
                Explanation = "تحسين تحميل الموارد وتقليل حجمها وتأجيل تحميل الصور الغير ضرورية بيساعد كتير على سرعة الصفحة."
            });

            questions.Add(new Question
            {
                Id = id++,
                QuestionText = "لو عايز تحفظ ترتيب العناصر وتقدر تطلعها بأسرع وقت، تستخدم إيه؟",
                OptionA = "Array عادي",
                OptionB = "HashSet",
                OptionC = "HashMap / Dictionary",
                OptionD = "Stack",
                CorrectAnswer = "C",
                Explanation = "Dictionary بيوفر وصول سريع حسب المفتاح (O(1) تقريباً) وبيحفظ علاقة مفتاح-قيمة."
            });

            questions.Add(new Question
            {
                Id = id++,
                QuestionText = "ما معنى كلمة 'عام' في مصطلح 'معلومات عامة'؟",
                OptionA = "حاجات متخصصة جدا",
                OptionB = "حاجات معروفة للناس بشكل عام",
                OptionC = "مواضيع تقنية بحتة",
                OptionD = "مواضيع ألفاظ فقط",
                CorrectAnswer = "B",
                Explanation = "المعلومات العامة بتشمل حقائق أو أحداث أو معارف اللي الناس بتتعرض ليها عادة."
            });

            questions.Add(new Question
            {
                Id = id++,
                QuestionText = "كام دقيقة في نص ساعة؟",
                OptionA = "15",
                OptionB = "30",
                OptionC = "45",
                OptionD = "60",
                CorrectAnswer = "B",
                Explanation = "نص ساعة = 30 دقيقة."
            });

            questions.Add(new Question
            {
                Id = id++,
                QuestionText = "إيه اسم الجهاز اللي بنستخدمه لقياس درجة الحرارة؟",
                OptionA = "بارومتر",
                OptionB = "ترمومتر",
                OptionC = "مقياس ضغط",
                OptionD = "جهاز قياس سرعة الرياح",
                CorrectAnswer = "B",
                Explanation = "الترمومتر بيقيس درجة الحرارة."
            });

            // Add a few more seeded questions to have a decently sized pool
            questions.Add(new Question
            {
                Id = id++,
                QuestionText = "مين كتب مسرحية 'هاملت'؟",
                OptionA = "شكسبير",
                OptionB = "تولستوي",
                OptionC = "نيتشه",
                OptionD = "سوفوكليس",
                CorrectAnswer = "A",
                Explanation = "ويليام شكسبير هو مؤلف 'هاملت'."
            });

            questions.Add(new Question
            {
                Id = id++,
                QuestionText = "إيه أسرع حاجة معروفة لحد دلوقتي في الكون؟",
                OptionA = "الضوء",
                OptionB = "الصوت",
                OptionC = "الماء",
                OptionD = "المواد الصلبة",
                CorrectAnswer = "A",
                Explanation = "الضوء في الفراغ هو أسرع حاجة وثابت سرعته c."
            });

            questions.Add(new Question
            {
                Id = id++,
                QuestionText = "إزاي بنوصف المعلومات في الكمبيوتر؟",
                OptionA = "بأرقام عشرية بس",
                OptionB = "بـ 0 و 1 (ثنائي)",
                OptionC = "بحروف بس",
                OptionD = "بلغة طبيعية",
                CorrectAnswer = "B",
                Explanation = "الكمبيوتر بيتعامل بالثنائي (bits) اللي هي 0 و 1."
            });

            questions.Add(new Question
            {
                Id = id++,
                QuestionText = "أهم حاجة في تجربة المستخدم (UX) بتبقى إيه؟",
                OptionA = "شكل الألوان وبس",
                OptionB = "سهولة استخدام المنتج ووضوحه",
                OptionC = "وجود لوجو كبير",
                OptionD = "حجم الصفحة الكبيرة",
                CorrectAnswer = "B",
                Explanation = "تجربة المستخدم بتهتم بسهولة الاستخدام وفهم الواجهة وتلبية احتياجات المستخدم."
            });

            // Return the constructed list
            return questions;
        }
    }
}