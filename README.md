# Geometry Guru

Geometry Guru — bu C# tilida yozilgan konsol ilova bo‘lib, turli geometrik shakllarning
yuzasi, perimetri va uzunligini hisoblash uchun mo‘ljallangan.

Loyiha menyu asosida ishlaydi va foydalanuvchi kiritgan ma’lumotlar hamda
hisoblangan natijalarni xotirada saqlaydi.

---

## Loyihaning imkoniyatlari

- Foydalanuvchi bilan interaktiv ishlash
- Asosiy menyu va ichki menyular
- Hisoblangan ma’lumotlarni tarix sifatida ko‘rish

### Qo‘llab-quvvatlanadigan shakllar

**Doira**
- Yuza
- Uzunlik

**Uchburchak**
- Yuza (Geron formulasi)
- Perimetri
- Tomonlar mavjudlik sharti bilan tekshiriladi

**To‘rtburchak**
- Yuza
- Perimetri

**Kvadrat**
- Yuza
- Perimetri

**Trapetsiya**
- Yuza
- Perimetri
- Yon tomonlar uchun geometrik oraliqlar ko‘rsatiladi

**Parallelogram**
- Yuza
- Perimetri

---

## Texnologiyalar

- C#
- .NET (Console Application)
- OOP (Object Oriented Programming)

---

## Loyihaning tuzilishi
GeometryGuru
│
├── GeometryGuru.Client
│ └── Program.cs
│
├── GeometryGuru.Domain
│ └── Models
│ └── Geometry.cs
│
├── GeometryGuru.Aplication
│ └── Servises
│ └── GeometryServise.cs
│
└── GeometryGuru.Infrastructure
└── Data
└── DbContext.cs


---

## Ma’lumotlarni saqlash

- Foydalanuvchi kiritgan qiymatlar
- Hisoblangan natijalar
- Shakl nomi va bajarilgan amal

Ma’lumotlar vaqtinchalik xotirada (`DbContext`) saqlanadi.

---

## Ishga tushirish

1. Loyihani yuklab oling
2. Visual Studio orqali oching
3. `GeometryGuru.Client` ni ishga tushiring
4. Konsol orqali menyudan foydalaning

---

## Muallif

Muallif: **Eldor Ro‘ziyev**  
Til: **C#**

---

## Eslatma

Loyiha o‘quv va amaliy mashg‘ulotlar uchun mo‘ljallangan.
Keyingi bosqichda ma’lumotlar bazasi (SQL Server / MySQL) bilan bog‘lash mumkin.


