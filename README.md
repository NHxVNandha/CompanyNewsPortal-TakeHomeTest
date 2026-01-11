# Company News Portal - Take Home Test

## Deskripsi
Project ini adalah Take Home Test untuk posisi Junior .NET Umbraco Developer.
Terdiri dari dua project:

1. **Backend**: .NET 8 + Umbraco 13.10.1
   - Menyediakan REST API untuk berita
   - Menyediakan Razor View untuk daftar berita & detail
2. **Frontend**: React + Vite
   - Menampilkan daftar berita dari API
   - Responsif dan modern

---

## Struktur Repository
```
CompanyNewsPortal/
├─ react-news/     ← Project React
├─ README.md       ← File ini
```

> Catatan: project backend (.NET + Umbraco) langsung di root folder `CompanyNewsPortal/`.

---

## Cara Menjalankan

### 1. Backend (.NET / Umbraco)
1. Masuk folder root project (sudah di `CompanyNewsPortal/`)  
2. Restore NuGet packages:
```bash
dotnet restore
```
3. Jalankan project:
```bash
dotnet run
```
4. Backend berjalan di: `https://localhost:44357`  
   - Umbraco Backoffice: `https://localhost:44357/umbraco`

---

### 2. Frontend (React)
1. Masuk folder frontend:
```bash
cd react-news
```
2. Install dependencies:
```bash
npm install
```
3. Jalankan dev server:
```bash
npm run dev
```
4. Buka browser:
```
http://localhost:5173
```

---

## API Endpoints
- `GET /api/news` → menampilkan semua news (JSON: id, title, summary, publishDate)  
- `GET /api/news/{id}` → menampilkan detail news per id

---

## Umbraco Version
- 13.10.1

---

## Catatan / Kendala
- Pastikan backend sudah jalan sebelum frontend fetch API  
- Jika muncul error **CORS**, pastikan `Program.cs` sudah menambahkan:
```csharp
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});
```
- Minimal isi **3 berita** di Umbraco Backoffice  
- Styling modern dan responsif sudah diterapkan via `index.css` di frontend

