# 📅 BookingApi (Full-Stack Challenge)

* [ ] 

## 🚀 Key Implementation

* **Overlap Prevention** : อัลกอริทึมตรวจสอบเวลาจองทับซ้อน ป้องกันการจองคิวในเวลาเดียวกัน
* **Time Consistency** : ใช้ PostgreSQL Check Constraint (`chk_time_order`) การันตีว่าเวลาเริ่มต้นต้องมาก่อนเวลาสิ้นสุดเสมอ
* **Asynchronous Flow** : การสื่อสารระหว่างหน้าบ้านและหลังบ้านผ่าน REST API และจัดการ State ด้วย React Query

## 📂 โครงสร้างโปรเจกต์ (Project Structure)

### 🖥️ Backend (C# / .NET 8)

* **`Controllers/`** : จัดการ Request-Response และ Logic ธุรกิจ (Business Logic)
* **`Data/`** : `ApiDbContext` สำหรับการจัดการฐานข้อมูลผ่าน Entity Framework Core
* **`Models/`** : พิมพ์เขียวของข้อมูล (Schema) ที่เชื่อมโยงกับ PostgreSQL
* **`DTOs/`** : โครงสร้างข้อมูลสำหรับการรับส่ง (Data Transfer Objects)

### 🎨 Frontend (Next.js / React)

* **`app/book/page.tsx`** : หน้า UI การจองคิวที่รองรับสภาวะ Pending และ Error Handling
* **`hooks/useBookingMutation.ts`** : จัดการส่งข้อมูลจองและทำ Refresh Data อัตโนมัติ
* **`service/useGetServices.ts`** : ดึงข้อมูลรายการบริการพร้อมระบบ Cache

## 🗄️ Database Schema (PostgreSQL)

**SQL**

```

CREATE EXTENSION IF NOT EXISTS btree_gist;

CREATE TABLE users (
    id SERIAL PRIMARY KEY,
    username VARCHAR(100) NOT NULL UNIQUE,
    password VARCHAR(255) NOT NULL,
    email VARCHAR(150) UNIQUE,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE services (
    id SERIAL PRIMARY KEY,
    name VARCHAR(150) NOT NULL,
    description TEXT
);

CREATE TABLE bookings (
    id SERIAL PRIMARY KEY,
    user_id INTEGER REFERENCES users(id) ON DELETE CASCADE,
    service_id INTEGER REFERENCES services(id) ON DELETE CASCADE,
    start_time TIMESTAMP WITH TIME ZONE NOT NULL,
    end_time TIMESTAMP WITH TIME ZONE NOT NULL,
    status VARCHAR(20) NOT NULL CHECK (status IN ('PENDING', 'CONFIRMED', 'CANCELLED')),
  
    CONSTRAINT chk_time_order CHECK (start_time < end_time),

  
    EXCLUDE USING gist (
        user_id WITH =,
        tstzrange(start_time, end_time) WITH &&
    ) WHERE (status IN ('PENDING', 'CONFIRMED'))
);

INSERT INTO services (name, description) VALUES  
('Room Booking', 'Standard meeting room booking'),
('Consulting', 'One-on-one professional consulting'),
('Mentoring', 'Software architecture mentoring session');
```

---

### 🧠 Reflections & Learning Journey (บันทึกการเรียนรู้)

**"สารภาพตรงๆ "**
โปรเจกต์นี้ถือเป็นความท้าทายใหม่สำหรับผม เนื่องจาก **ผมไม่เคยมีพื้นฐานการเขียน Backend ด้วยภาษา C# และ .NET Ecosystem มาก่อน** การเริ่มต้นทำสิ่งใหม่ในเวลาที่จำกัดจึงเป็นบทพิสูจน์ที่สำคัญ

**สิ่งที่เรียนรู้ผ่านการทำงาน:**

1. **Architecture Paradigm** : เรียนรู้ความแตกต่างระหว่าง Node.js และ .NET โดยเฉพาะระบบ Dependency Injection และโครงสร้าง MVC
2. **Logic-First Approach** : แม้จะใช้ AI ช่วยในการวางโครงสร้าง Code (Scaffolding) แต่ผมให้ความสำคัญกับการทำความเข้าใจ Logic เบื้องหลัง เช่น สูตรการหาเวลา Overlap และการแก้ Error จนเข้าใจลึกถึงเรื่อง Database Constraints
3. **Prioritization** : ผมเลือกสละเวลาในส่วนการตกแต่ง UI เพื่อมาโฟกัสที่ความถูกต้องของ Backend Logic ตามโจทย์ เพราะเชื่อว่า **"ข้อมูลที่ถูกต้องคือหัวใจของระบบจอง"**
