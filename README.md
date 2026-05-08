# نظام إدارة الصيدليات الموحد (Pharma Synode) - نظام ذكاء اصطناعي دوائي

نظام متكامل لإدارة الصيدليات وشركات الأدوية، يعتمد على بنية برمجية متطورة (Clean Architecture) ويوفر أدوات ذكية لمراقبة الأدوية المحظورة وتسهيل التواصل والربط بين المنشآت الطبية.

## 🚀 المميزات الرئيسية
*   **إدارة الصيدليات والشركات:** لوحة تحكم متكاملة لكل منشأة لإدارة بياناتها ومنتجاتها.
*   **نظام مراقبة الأدوية (AI):** محرك ذكاء اصطناعي يمنع إضافة الأدوية المحرمة دولياً أو المحظورة محلياً.
*   **نظام الاشتراكات (SaaS):** باقات اشتراك متنوعة (شهري/سنوي) مع نظام دفع وتجديد آلي.
*   **المراسلة الآمنة:** نظام دردشة داخلي مشفر للتواصل بين الصيادلة والشركات.
*   **إدارة الوصفات الطبية:** أرشفة وإدارة الوصفات الطبية وتتبع صرفها.
*   **التقارير والتحليلات:** تقارير شاملة عن المبيعات، المخزون، والتقييمات.

## 🛠 التكنولوجيات المستخدمة
*   **Backend:** ASP.NET Core 6.0 (C#)
*   **Database:** Microsoft SQL Server
*   **Architecture:** Clean Architecture (Domain, Application, Infrastructure, Web)
*   **Security:** ASP.NET Core Identity & JWT
*   **UI/UX:** Bootstrap 5, Razor Views, Premium CSS Design
*   **Real-time:** SignalR (للاشعارات والدردشة)

## 📂 هيكل المشروع
*   `PharmacySystem.Domain`: يحتوي على الكيانات (Entities) والواجهات الأساسية (Interfaces).
*   `PharmacySystem.Application`: يحتوي على منطق العمل (Business Logic) والـ DTOs.
*   `PharmacySystem.Infrastructure`: يحتوي على قاعدة البيانات (EF Core) وتطبيقات الخدمات الخارجية.
*   `PharmacySystem.Web`: واجهة المستخدم الرسومية ولوحات التحكم.
*   `PharmacySystem.API`: واجهة برمجية للربط مع تطبيقات الموبايل.

## ⚙️ طريقة التشغيل
1.  تأكد من وجود **SQL Server** مثبت على جهازك.
2.  قم بتحديث سلسلة الاتصال (Connection String) في ملف `appsettings.json` في مشروع الويب.
3.  قم بتشغيل الأمر `dotnet ef database update` لإنشاء قاعدة البيانات.
4.  قم بتشغيل المشروع باستخدام `dotnet run --project PharmacySystem.Web`.

## 🔐 بيانات الدخول الافتراضية (بعد الـ Seeding)
*   **المسؤول الأعلى (Super Admin):**
    *   البريد: `admin@pharmacy.com`
    *   الباسورد: `Admin@Pass123`
*   **الأدوار المتوفرة:** `Admin`, `PharmacyManager`, `CompanyManager`, `User`.

---
تم التطوير بواسطة فريق Advanced Agentic Coding.
