# KENOVA – منصة تعليمية

مشروع ASP.NET Core MVC باستخدام .NET 10 وPostgreSQL وEF Core وASP.NET Core Identity.

## قبل التشغيل
- Visual Studio بإصدار يدعم .NET 10.
- .NET 10 SDK.
- PostgreSQL مثبتة وتعمل، مع إنشاء قاعدة بيانات باسم `kenova_db`.
- استعادة حزم NuGet عند فتح الحل.

## إعداد الاتصال وحساب المدير محليًا
لا تضع كلمات المرور الحقيقية داخل `appsettings.json`. افتح Terminal داخل مجلد المشروع `src/KENOVA.Web` ونفّذ:

```powershell
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=kenova_db;Username=postgres;Password=PUT_YOUR_POSTGRES_PASSWORD"
dotnet user-secrets set "AdminSeed:Email" "ضع_بريد_المدير_هنا"
dotnet user-secrets set "AdminSeed:Password" "ضع_كلمة_مرور_قوية_هنا"
```

استبدل القيم التجريبية ببياناتك الحقيقية. كلمة مرور المدير يجب أن تكون 8 أحرف على الأقل وبها رقم. لا تشاركها مع أحد.

بعد ذلك افتح `KENOVA.sln`، واجعل `KENOVA.Web` مشروع بدء التشغيل، ثم شغّل F5. في وضع Development، إذا لم توجد migrations بعد، ينشئ التطبيق قاعدة البيانات والجداول أول مرة باستخدام `EnsureCreated`. هذا للتشغيل المحلي فقط.

## قاعدة البيانات عند النشر
في بيئة الإنتاج لا يستخدم التطبيق `EnsureCreated`. يجب أن تنشئ Migration وتطبقها على قاعدة PostgreSQL مستضافة:

من Visual Studio افتح Tools > NuGet Package Manager > Package Manager Console ثم نفّذ:

```powershell
Add-Migration InitialCreate -Project KENOVA.Web -StartupProject KENOVA.Web
Update-Database -Project KENOVA.Web -StartupProject KENOVA.Web
```

نفّذ إنشاء الـ Migration على قاعدة تطوير جديدة لم يسبق إنشاؤها بـ EnsureCreated، أو استخدم قاعدة إنتاج جديدة. لا تطبق Migration أولية فوق قاعدة أنشئت مسبقًا بـ EnsureCreated دون خطة ترحيل للبيانات.

على الاستضافة اضبط متغيرات البيئة:
- `ConnectionStrings__DefaultConnection`
- `AdminSeed__Email`
- `AdminSeed__Password`

وتأكد أن خدمة الاستضافة توفر PostgreSQL وأن بيانات الاتصال صحيحة. رفع ملفات الموقع وحده لا ينشئ قاعدة PostgreSQL.

## تعديلات هذه النسخة
- إزالة كلمات المرور الافتراضية من `appsettings.json`، وإلزام ضبط اتصال قاعدة البيانات وبيانات المدير.
- حصر إنشاء الحسابات العامة في Student أو Teacher، ومنع تمرير أي دور آخر من النموذج.
- نقل إثباتات الدفع إلى `App_Data/private-uploads` خارج `wwwroot`، بحيث لا يمكن فتحها برابط عام.
- إضافة مسار عرض إثبات الدفع للمدير فقط.
- منع تكرار طلب دفع قيد المراجعة لنفس الطالب والكورس، والتحقق من طريقة الدفع ورقم الهاتف.
- التحقق من قرار المدير عند مراجعة الكورس أو الدفع.
- اعتماد EF Core Migrations في الإنتاج، مع إبقاء `EnsureCreated` للتشغيل المحلي الأول فقط.

## ما يزال يحتاج استكمالًا قبل اعتبار المنصة مكتملة
هذه النسخة ليست إطلاقًا إنتاجيًا نهائيًا، ولم يتم تشغيل Build أو اختبارات تكامل في بيئة إنشاء الملف لعدم توفر .NET SDK هنا.
- واجهات إدارة أقسام الكورس والدروس والفيديو وملفات PDF والأسئلة.
- صفحة مشاهدة الكورس التي تتحقق من الاشتراك قبل عرض الدروس والملفات.
- اختبار شامل لتسجيل الحسابات والصلاحيات والاشتراكات والدفع والدعم.
- التحقق من محتوى الملفات المرفوعة باستخدام فحص فعلي للملف، وسياسة تخزين ونسخ احتياطي مناسبة.
- إعداد البريد والتحقق من البريد واستعادة كلمة المرور.
- إعدادات إنتاج كاملة مثل HTTPS والدومين ومراقبة الأخطاء والنسخ الاحتياطي.

## ملاحظة عن الملفات القديمة
إثباتات الدفع المرفوعة في النسخة السابقة داخل `wwwroot/uploads` لن تظهر من المسار الجديد تلقائيًا. احتفظ بنسخة احتياطية منها، وانقلها يدويًا إلى التخزين الخاص عند الحاجة قبل حذف المجلد القديم.
