# Order Management API – Layered Monolith

[Türkçe](#türkçe) | [English](#english)

---

## Türkçe
### Genel Bakış

Bu proje, ASP.NET Core kullanılarak geliştirilmiş Layered Monolithic bir Web API uygulamasıdır.
<br> Amaç, Controller–Service–Repository katman yapısını uygulamalı olarak göstermektir.

### Mimari

- Tek proje yapısı (Monolitik mimari)
- Klasör bazlı katman ayrımı
- Controller → Service → Repository katman akışı
- Domain modeli ile veritabanı modeli aynıdır

### Özellikler

- Sipariş oluşturma
- Sipariş listeleme
- Sipariş güncelleme
- Sipariş iptal etme
- Durum yönetimi (Pending, Completed, Canceled)

---
## English

### Overview

This project is a **Layered Monolithic** ASP.NET Core Web API.  
It demonstrates the **Controller–Service–Repository** architecture in a single-project structure.

### Architecture

- Single-project (Monolith)
- Folder-based layer separation
- Controller → Service → Repository flow
- Domain model equals database model

### Features

- Create Order
- List Orders
- Update Order
- Cancel Order
- Status management (Pending, Completed, Canceled)
