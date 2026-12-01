# TLEE JEWELRY (Tailstore) — Tài liệu Kỹ thuật Dự án

> **Ngày cập nhật tài liệu:** `2026-12-01`  
> **Trạng thái hiện tại:** Đang phát triển (MVP/Prototype — Backend API và giao diện Frontend đã hình thành, mới kết nối một phần API, chưa triển khai Hosting, chưa có bộ test tự động).

Tài liệu này tổng hợp toàn bộ kiến trúc, cấu trúc mã nguồn, trạng thái thực tế, các lỗi đã ghi nhận và hướng dẫn vận hành dự án **TLEE JEWELRY (Tailstore)** dựa trên kiểm tra trực tiếp source code tại workspace.

---

## 1. Tổng quan dự án

- **Tên dự án:** `TLEE JEWELRY` (mã dự án/template: `tailstore-v1.0.0`, backend project: `Tailstore.API`).
- **Mục đích và chức năng chính:** Website thương mại điện tử kinh doanh trang sức (nhẫn, dây chuyền, bông tai, vòng tay nam/nữ/đôi), phát triển từ đồ án học phần *Nguyên Lý Thiết Kế Website II* và mở rộng thành mô hình Frontend tĩnh đa trang kết hợp Backend REST API + PostgreSQL. Hệ thống hiện hỗ trợ trưng bày sản phẩm/bộ sưu tập, quản lý giỏ hàng phía trình duyệt (`localStorage`), đặt hàng COD/chuyển khoản qua API, đăng ký/đăng nhập JWT và bộ API quản trị danh mục, sản phẩm, đơn hàng, người dùng ở Backend.
- **Công nghệ Frontend:**
  - HTML5, CSS3 (inline `<style>` theo từng trang kết hợp `assets/css/custom.css` và `assets/css/styles.css`)
  - Tailwind CSS v4 (build CSS từ `assets/css/tailwind.css` sang `assets/css/styles.css`)
  - Vanilla JavaScript (`assets/js/script.js` và inline `<script>`)
  - Swiper Slider, Alpine.js (CDN), Font Awesome (CDN), Google Fonts (`Be Vietnam Pro`, `Manrope`, `Playfair Display`)
- **Công nghệ Backend:**
  - ASP.NET Core Web API (`.NET 9.0`, C# với `Nullable` và `ImplicitUsings` bật)
- **Công nghệ Database:**
  - PostgreSQL + Entity Framework Core (`Npgsql.EntityFrameworkCore.PostgreSQL`)

### Phiên bản công nghệ, framework và thư viện đang sử dụng

| Thành phần | Công nghệ / Thư viện | Phiên bản khai báo / cấu hình | Phiên bản thực tế / môi trường |
| :--- | :--- | :--- | :--- |
| **Runtime Backend** | .NET SDK (`net9.0`) | `net9.0` (`Tailstore.API.csproj`) | `9.0.109` (máy local) |
| **ORM** | `Npgsql.EntityFrameworkCore.PostgreSQL` | `9.0.4` | `9.0.4` |
| **EF Core Design** | `Microsoft.EntityFrameworkCore.Design` | `9.0.4` | `9.0.4` (`dotnet-ef` global CLI: `10.0.9`) |
| **Xác thực JWT** | `Microsoft.AspNetCore.Authentication.JwtBearer` | `9.0.2` | `9.0.2` |
| **Băm mật khẩu** | `BCrypt.Net-Next` | `4.2.0` | `4.2.0` |
| **OpenAPI** | `Microsoft.AspNetCore.OpenApi` | `9.0.8` | `9.0.8` |
| **Database** | PostgreSQL | PostgreSQL (via Npgsql) | `17.12` (Homebrew local) |
| **Node.js / npm** | Node.js & npm | — | Node `v24.22.3` / npm `11.19.1` |
| **CSS Framework** | `tailwindcss` & `@tailwindcss/cli` | `^4.1.6` (`package.json`) | `4.3.2` (`node_modules` & header `styles.css`) |
| **Slider UI** | `swiper` | `^11.2.6` (`package.json`) | `11.2.10` (`node_modules` & `assets/vendor/swiper/`) |
| **JS Reactive (CDN)** | Alpine.js | `3.x.x` (jsDelivr CDN) | `3.x.x` (tải qua CDN khi online) |
| **Icons (CDN)** | Font Awesome | `6.5.2` (cdnjs CDN) | `6.5.2` (tải qua CDN khi online) |

---

## 2. Cấu trúc thư mục

*(Ghi chú: Cây thư mục dưới đây lược bỏ chi tiết bên trong `node_modules/`, `backend/Tailstore.API/bin/`, `backend/Tailstore.API/obj/` và `.git/`.)*

```text
tailstore-v1.0.0/
├── .gitignore
├── README.md
├── package.json
├── package-lock.json
├── index.html                          # Trang chủ TLEE JEWELRY
├── shop.html                           # Trang cửa hàng & lưới sản phẩm/bộ lọc
├── single-product-page.html            # Trang chi tiết sản phẩm
├── cart.html                           # Trang giỏ hàng
├── checkout.html                       # Trang thanh toán & đặt hàng
├── register.html                       # Trang đăng nhập & đăng ký tài khoản
├── 404.html                            # Hiện đang chứa trang "Giới thiệu nhóm"
├── assets/
│   ├── css/
│   │   ├── tailwind.css                # File nguồn Tailwind CSS v4 (@import + @theme)
│   │   ├── styles.css                  # File CSS đã build từ Tailwind CLI
│   │   └── custom.css                  # CSS tùy chỉnh toàn cục, animations, tabs, checkbox
│   ├── js/
│   │   └── script.js                   # JS xử lý global cart, auth API, checkout API, UI helpers
│   ├── vendor/
│   │   └── swiper/
│   │       ├── swiper-bundle.min.css   # CSS của Swiper 11.2.10
│   │       └── swiper-bundle.min.js    # JS của Swiper 11.2.10
│   └── images/                         # Ảnh sản phẩm, banner, logo thương hiệu TLEE & template gốc
│       ├── brands/                     # Icon SVG công nghệ từ template gốc
│       ├── main-slider/                # Ảnh slider mẫu từ template gốc
│       ├── products/                   # Ảnh sản phẩm mẫu từ template gốc
│       ├── single-product/             # Ảnh chi tiết sản phẩm mẫu từ template gốc
│       ├── social_icons/               # Icon mạng xã hội SVG từ template gốc
│       ├── images/                     # Thư mục ảnh bị lồng/trùng lặp từ giải nén
│       └── images.rar                  # File nén backup ảnh (37 MB)
├── node_modules/                       # Gói npm đã cài (ignored trong .gitignore)
└── backend/
    └── Tailstore.API/
        ├── Tailstore.API.csproj        # Khai báo project .NET 9 & NuGet packages
        ├── Tailstore.API.http          # Tập HTTP requests mẫu kiểm tra API trong IDE
        ├── Program.cs                  # Cấu hình DI, DB, JWT, CORS, Static Files, Pipeline, Minimal APIs
        ├── appsettings.json            # Cấu hình chung (Logging, AllowedHosts, JwtSettings)
        ├── appsettings.Development.json
        ├── Properties/
        │   └── launchSettings.json     # Profile chạy http (:5221) và https (:7042; :5221)
        ├── Controllers/
        │   ├── AuthController.cs       # API xác thực, hồ sơ, đổi mật khẩu, quản lý user/role
        │   ├── CategoriesController.cs # API CRUD danh mục sản phẩm
        │   ├── ProductsController.cs   # API tìm kiếm, lọc, phân trang & CRUD sản phẩm
        │   └── OrdersController.cs     # API đặt hàng, xem đơn, lịch sử & cập nhật trạng thái
        ├── Data/
        │   ├── TailstoreDbContext.cs   # EF Core DbContext, Fluent API quan hệ & ràng buộc DB
        │   └── Migrations/
        │       ├── 20261128173551_InitialCreate.cs
        │       ├── 20261128173551_InitialCreate.Designer.cs
        │       └── TailstoreDbContextModelSnapshot.cs
        ├── DTOs/
        │   ├── AssignRoleRequestDto.cs # Chứa AssignRoleRequestDto & UpdateRoleRequestDto
        │   ├── AuthResponseDto.cs      # Chứa AuthResponseDto & UserInfoDto
        │   ├── CategoryDto.cs          # Chứa CategoryDto, CreateCategoryRequestDto, UpdateCategoryRequestDto
        │   ├── ChangePasswordRequestDto.cs
        │   ├── CreateOrderRequestDto.cs# Chứa CreateOrderRequestDto, OrderItemDto, OrderResponseDto, UpdateOrderStatusRequestDto
        │   ├── LoginRequestDto.cs
        │   ├── ProductDto.cs           # Chứa ProductDto, CreateProductRequestDto, UpdateProductRequestDto, PagedResultDto<T>
        │   ├── RegisterRequestDto.cs
        │   └── UpdateProfileRequestDto.cs
        ├── Helpers/
        │   └── SlugHelper.cs           # Chuyển chuỗi tiếng Việt thành slug URL-friendly
        ├── Models/
        │   ├── Enums.cs                # Enum OrderStatus và UserRole
        │   ├── User.cs
        │   ├── Category.cs
        │   ├── Product.cs
        │   ├── CartItem.cs
        │   ├── Address.cs
        │   ├── Order.cs
        │   └── OrderDetail.cs
        └── Services/
            ├── IAuthService.cs         # Interface dịch vụ xác thực & phân quyền
            └── AuthService.cs          # Triển khai BCrypt, JWT, quản lý user & role
```

> **Lưu ý:** Không có file `.sln` ở thư mục gốc hay trong `backend/`. Các thao tác `dotnet` chạy trực tiếp với `backend/Tailstore.API/Tailstore.API.csproj`.

---

## 3. Frontend

### Các trang HTML hiện có và chức năng từng trang

1. **`index.html`** (*TLEE JEWELRY | Trang sức tinh tế vượt thời gian*)
   - Header điều hướng, thanh tìm kiếm (submit `GET` tới `shop.html?search=...`), menu mobile.
   - 3 banner dọc (`#tlee-vertical-banners`), 3 banner bộ sưu tập (`#product-banners`: Trang sức nam, Trang sức nữ, Bộ sưu tập).
   - Lưới 6 sản phẩm nổi bật tĩnh (`#featured-products` / `#home-products-grid`, ID `1`–`6`).
   - Slider thương hiệu đồng hành dùng Swiper (`#tlee-brand-section`), banner quảng bá (`#banner`), form đăng ký nhận tin (`#subscribe`, `action="#"`), Footer.
2. **`shop.html`** (*TLEE JEWELRY | Cửa hàng*)
   - Thanh toolbar (`#tlee-shop-page`): nút Đang giảm giá, Dạng danh sách, Dạng lưới, dropdown sắp xếp (`#tlee-sort`).
   - Nút bật/tắt bộ lọc mobile (`#products-toggle-filters`) và sidebar bộ lọc (`#filters`: Danh mục, Chất liệu, Đối tượng, Màu sắc, Thương hiệu, Đánh giá).
   - Lưới 6 sản phẩm tĩnh (`#shop-products-grid`, `data-product-id="1..6"` kèm `data-category`, `data-material`, `data-gender`, `data-color`, `data-price`, `data-sale`) và phần mô tả bộ sưu tập (`#shop-category-description`).
3. **`single-product-page.html`** (*TLEE JEWELRY | Chi tiết sản phẩm*)
   - Breadcrumbs (`Trang chủ / Cửa hàng / Nhẫn / Nhẫn Vàng Đính Đá Aurora`).
   - Thông tin tĩnh cố định cho sản phẩm *"Nhẫn Vàng Đính Đá Aurora"* (`TLEE001`, giá `1.290.000₫`), bộ chọn số lượng (`tleeChangeQuantity()`), nút `THÊM VÀO GIỎ HÀNG` (`.tlee-add-cart`).
   - 4 tab chi tiết (`#tlee-product-tabs`: Mô tả sản phẩm, Thông tin bổ sung, Kích thước & kiểu dáng, Đánh giá kèm `#review-form`).
   - Mục `Sản phẩm mới nhất` (`#latest-products`) gồm 3 card tĩnh.
4. **`cart.html`** (*TLEE JEWELRY | Giỏ hàng*)
   - Đọc/lưu dữ liệu giỏ hàng từ `localStorage['tlee_cart']` (tự khởi tạo 2 sản phẩm mẫu nếu `tlee_cart` chưa tồn tại trong trình duyệt).
   - Tăng/giảm số lượng, tự xóa sản phẩm khi giảm xuống dưới `1`, xóa toàn bộ giỏ hàng, nút cập nhật giỏ hàng, áp dụng mã giảm giá (`TLEE10`, `GIAM10`, `FREESHIP`, `WELCOME`), tự động tính tạm tính, phí vận chuyển (`0₫` nếu tạm tính `>= 2.000.000₫` hoặc giỏ trống, ngược lại `30.000₫`) và tổng thanh toán.
5. **`checkout.html`** (*TLEE JEWELRY | Thanh toán*)
   - Render danh sách sản phẩm và tính tiền từ `localStorage['tlee_cart']` + `localStorage['tlee_coupon']`.
   - Tự điền Họ tên và Email từ `localStorage['tlee_user']` nếu người dùng đã đăng nhập trước đó.
   - Hỗ trợ áp dụng voucher và chọn phương thức thanh toán `cod` hoặc `bank` (hiển thị thông tin chuyển khoản mẫu Vietcombank khi chọn `bank`).
   - Validate các trường bắt buộc và gửi `POST /api/orders`, sau đó xóa giỏ hàng và mở modal đặt hàng thành công hiển thị mã đơn (`#TLEE000001`, ...).
6. **`register.html`** (*TLEE JEWELRY | Đăng nhập & Đăng ký*)
   - Gồm 2 form song song: `#tlee-login-form` (email, mật khẩu, checkbox "Ghi nhớ đăng nhập" lưu `tlee_saved_email`) và `#tlee-register-form` (họ tên, email, mật khẩu, xác nhận mật khẩu).
7. **`404.html`** (*TLEE JEWELRY | Không tìm thấy trang*)
   - `<title>` là trang 404 nhưng nội dung `<section id="tlee-group-intro">` thực tế là trang **Giới thiệu nhóm** (học phần *Nguyên Lý Thiết Kế Website II*, GVHD Bùi Nguyễn Tuấn Anh, 5 thành viên). Liên kết `"Giới thiệu"` trong menu mobile của tất cả các trang đang trỏ tới `404.html`.

### Các file JavaScript và cách kết nối API

- **`assets/js/script.js`** (1.060 dòng):
  - Khai báo `const API_BASE_URL = 'http://localhost:5221/api';`.
  - Tiện ích dùng chung: `showToast()`, `formatMoney()`, `getCart()`, `saveCart()`, `updateCartBadge()`.
  - Tương tác trang: `.tlee-add-cart` trên `single-product-page.html`; full giỏ hàng trên `cart.html`; summary + voucher + submit `POST /api/orders` trên `checkout.html`; submit `POST /api/auth/register` và `POST /api/auth/login` trên `register.html`.
- **Inline `<script>` trong HTML:**
  - Header search/mobile menu/mobile dropdown trên cả 7 trang HTML.
  - `index.html`: khởi tạo `Swiper` cho `#tlee-brand-section .tlee-brands-slider`.
  - `shop.html`: toggle `#filters` trên mobile (đoạn script này hiện bị lặp 2 lần).
  - `single-product-page.html`: `tleeChangeQuantity()` và chuyển tab `#tlee-product-tabs`.
- **Vendor / CDN:** `assets/vendor/swiper/swiper-bundle.min.js` (`11.2.10`), Alpine.js `3.x.x` (chỉ có directive `x-data`/`x-show`/`@click.prevent` ở khối `#mobile-menu-placeholder` ẩn trong `shop.html`).
- **Tình trạng kết nối API thực tế:**
  - Frontend **chỉ mới gọi 3 API** bằng `fetch()` tới `http://localhost:5221/api`:
    1. `POST /api/auth/register` (`register.html`)
    2. `POST /api/auth/login` (`register.html`)
    3. `POST /api/orders` (`checkout.html`)
  - **Không gửi JWT token** trong request nào (vì hàm login chưa lưu `data.token`).
  - **Không gọi API đọc dữ liệu động**: `index.html`, `shop.html`, `single-product-page.html` đang dùng dữ liệu sản phẩm và danh mục hardcoded trong HTML; chưa gọi `GET /api/products` hay `GET /api/categories`.

### Chức năng Frontend đã hoàn thành

- Giao diện 7 trang HTML responsive với theme TLEE JEWELRY.
- Header navigation, thanh tìm kiếm (chuyển hướng sang `shop.html?search=...`), menu mobile.
- Slider thương hiệu trên `index.html`; chuyển tab mô tả/thông số/kích thước/đánh giá và tăng giảm số lượng trên `single-product-page.html`.
- Giỏ hàng `localStorage` (`tlee_cart`) đồng bộ badge số lượng trên icon giỏ hàng, thêm từ trang chi tiết sản phẩm, chỉnh sửa/xóa/tính tiền/áp voucher trên `cart.html`.
- Trang `checkout.html` render giỏ hàng, chọn COD/Bank transfer, gửi đơn lên `POST /api/orders` và hiển thị modal xác nhận.
- Trang `register.html` kết nối `POST /api/auth/register` và `POST /api/auth/login`, hiển thị thông báo toast và lưu `tlee_user`.

### Chức năng Frontend chưa hoàn thành

- Tải sản phẩm và danh mục động từ `GET /api/products`, `GET /api/products/{id}`, `GET /api/categories` (hiện `single-product-page.html?id=2..6` vẫn chỉ hiển thị thông tin tĩnh của sản phẩm #1).
- Gắn sự kiện thêm giỏ hàng cho nút `.tlee-home-add-btn` (`index.html`) và `.tlee-product-add-btn` (`shop.html`).
- Lọc sản phẩm theo checkbox sidebar, tìm kiếm query `?search=` / `?category=`, sắp xếp `#tlee-sort`, chuyển chế độ lưới/danh sách, nút yêu thích (`.tlee-product-wishlist`) trên `shop.html`.
- Lưu JWT token sau đăng nhập, hiển thị trạng thái đã đăng nhập trên Header, chức năng Đăng xuất, trang Hồ sơ cá nhân / Đổi mật khẩu / Lịch sử đơn hàng của tôi.
- Gửi form nhận tin (`#subscribe` ở `index.html`), gửi form đánh giá (`#review-form` ở `single-product-page.html`), luồng Quên mật khẩu (`register.html`).
- Toàn bộ giao diện Admin Dashboard (quản lý sản phẩm, danh mục, đơn hàng, người dùng, phân quyền).
- Trang 404 thật (hiện `404.html` đang là trang Giới thiệu nhóm).

### Các lỗi đang tồn tại ở Frontend

1. **Lỗi JavaScript `TypeError` trên mọi trang (`assets/js/script.js` dòng 3–26):** Code template cũ tìm `.cart-wrapper` và gọi `cartIcon.querySelector(...)` + `addEventListener(...)` không kiểm tra `null`, trong khi không có trang HTML nào còn class `.cart-wrapper`.
2. **Lỗi JavaScript `TypeError` khi bấm hamburger (`assets/js/script.js` dòng 29–36):** Bắt sự kiện `#hamburger` nhưng tìm `.mobile-menu` (chỉ tồn tại ở `#mobile-menu-placeholder` trong `shop.html`), gây lỗi `null` trên 6 trang còn lại.
3. **Xung đột toggle thanh tìm kiếm (`assets/js/script.js` dòng 71–80 vs inline `<script>`):** Inline script bật/tắt class `.active` trên `#search-field`, còn `script.js` bật/tắt `.hidden` + `.search-slide-down` làm hai trạng thái lệch nhau (lần bấm đầu `script.js` chèn `.hidden` vì `#search-field` ban đầu không có `.hidden`).
4. **Nút "Thêm vào giỏ" trên `index.html` và `shop.html` không hoạt động:** Có đầy đủ `data-id`, `data-name`, `data-price`, `data-image` trên `.tlee-home-add-btn` và `.tlee-product-add-btn`, nhưng `script.js` chỉ lắng nghe `.tlee-add-cart` (trang chi tiết).
5. **Login không lưu JWT Token (`assets/js/script.js` dòng 1025–1034):** Sau khi `POST /api/auth/login` trả về `data.token`, frontend chỉ lưu `localStorage.setItem('tlee_user', ...)` và bỏ qua `data.token`.
6. **Form đăng ký bỏ qua Họ và tên (`assets/js/script.js` dòng 944–948):** `register.html` có input `#register-fullname` nhưng payload gửi lên `/api/auth/register` chỉ gồm `email`, `password`, `confirmPassword` (thiếu `firstName`, `lastName`).
7. **Dòng hiển thị số tiền giảm giá bị ẩn vĩnh viễn (`cart.html` dòng 696, `checkout.html` dòng 1813):** `.tlee-discount-line` và `.tlee-checkout-discount-row` đặt `style="display:none"` và `script.js` không cập nhật/hiển thị lại khi áp dụng mã giảm giá (tổng tiền vẫn bị trừ nhưng dòng giảm giá không hiện).
8. **ID sản phẩm thêm từ trang chi tiết luôn gửi `productId: null` khi checkout (`assets/js/script.js` dòng 364 & 811):** Thêm từ `single-product-page.html` tạo `id: Date.now()`, khi checkout có điều kiện `item.id > 10000 ? null : item.id`, dẫn đến Backend không map theo `ProductId` sẵn có mà tìm theo tên hoặc tự sinh product mới.
9. **Lỗi cú pháp HTML/CSS trong các trang:**
   - `checkout.html` dòng 505: dư đoạn `transition: all 0.3s ease;\n}` ngoài selector CSS.
   - `404.html` dòng 943: thừa thẻ đóng `</style></style>`.
   - `index.html` dòng 3346 & 3352 và `register.html` dòng 1214 & 1217: thừa thẻ đóng `</style>`.
   - `index.html` dòng 3358: chèn lại `<link rel="stylesheet" ... font-awesome ...>` giữa `<body>`.
   - `single-product-page.html` dòng 1800–1885: 3 thẻ `<article class="tlee-product-card">` ở mục `Sản phẩm mới nhất` bị đóng bằng `</div>` thay vì `</article>`, và các nút `"Xem sản phẩm"` trỏ `href="#"`.
   - `shop.html` dòng 2317–2378: lặp 2 lần khối `<script>` xử lý mobile filter toggle.
10. **Liên kết hỏng / khác biệt hoa-thường tên file ảnh:**
    - `single-product-page.html` dòng 839 trỏ tới `category.html` (file không tồn tại).
    - `index.html` dòng 2404 dùng `assets/images/Thương Hiệu 2.png` trong khi file thực tế là `thương Hiệu 2.png`; dòng 2420 dùng `assets/images/thương Hiệu 5.png` trong khi file thực tế là `Thương Hiệu 5.png` (trên macOS không lỗi do filesystem case-insensitive, nhưng sẽ lỗi 404 khi deploy trên Linux).
    - Khối `#featured-products` và `#tlee-vertical-banners` trên `index.html`, `#tlee-register-login-page` trên `register.html`, `#tlee-group-intro` trên `404.html` chưa được bọc trong thẻ `<main>`.

---

## 4. Backend

### Kiến trúc Backend

Backend được tổ chức trong một project **ASP.NET Core 9.0 Web API** (`backend/Tailstore.API`) theo cấu trúc phân lớp cơ bản:
- **Controllers (`Controllers/`):** Tiếp nhận HTTP request, kiểm tra `ModelState`, lấy `ClaimTypes.NameIdentifier` từ JWT, áp dụng `[Authorize]` / `[Authorize(Roles = "Admin")]`.
- **Services (`Services/`):** Hiện chỉ có `IAuthService` / `AuthService` đóng gói logic đăng ký, đăng nhập, BCrypt, phát hành JWT và quản lý user/role. Các controller `CategoriesController`, `ProductsController`, `OrdersController` làm việc trực tiếp với `TailstoreDbContext` (chưa tách service/repository riêng).
- **Data Access (`Data/`):** `TailstoreDbContext` sử dụng EF Core 9 + Npgsql PostgreSQL (`EnableRetryOnFailure(maxRetryCount: 5, maxRetryDelay: 10s)`, `CommandTimeout(30)`).
- **Models & DTOs (`Models/`, `DTOs/`):** Tách riêng Entity CSDL và DTO giao tiếp API kèm DataAnnotations validation.
- **Helpers (`Helpers/`):** `SlugHelper` chuẩn hóa chuỗi tiếng Việt sang slug.

### Các Controller

| Controller | Route gốc | Vai trò |
| :--- | :--- | :--- |
| `AuthController` | `api/auth` | Đăng ký, đăng nhập, làm mới token, xem/sửa profile, đổi mật khẩu, quản lý danh sách user và gán quyền `Admin`/`Customer`. |
| `CategoriesController` | `api/categories` | Tra cứu danh mục (public) và thêm/sửa/xóa danh mục (`Admin`). |
| `ProductsController` | `api/products` | Tìm kiếm, lọc theo danh mục/giá, sắp xếp, phân trang, xem theo ID/slug (public) và thêm/sửa/xóa sản phẩm (`Admin`). |
| `OrdersController` | `api/orders` | Tạo đơn hàng (guest hoặc user đăng nhập), xem chi tiết đơn, lịch sử đơn cá nhân (`[Authorize]`), danh sách tất cả đơn & cập nhật trạng thái (`Admin`). |

### Các Model và DTO

#### Models (`backend/Tailstore.API/Models/`)

- **`Enums.cs`:**
  - `OrderStatus`: `Pending (0)`, `Confirmed (1)`, `Processing (2)`, `Shipped (3)`, `Delivered (4)`, `Cancelled (5)`, `Refunded (6)` (serialize dạng string qua `JsonStringEnumConverter`).
  - `UserRole`: `Customer (0)`, `Admin (1)`.
- **`User`:** `Id`, `Email`, `PasswordHash`, `FirstName`, `LastName`, `Phone`, `Role`, `CreatedAt`, `UpdatedAt`; navigation: `CartItems`, `Orders`, `Addresses`.
- **`Category`:** `Id`, `Name`, `Slug`, `Description`, `ImageUrl`, `CreatedAt`, `UpdatedAt`; navigation: `Products`.
- **`Product`:** `Id`, `Name`, `Slug`, `Description`, `Price`, `CompareAtPrice`, `Stock`, `ImageUrl`, `CategoryId`, `CreatedAt`, `UpdatedAt`; navigation: `Category`, `CartItems`, `OrderDetails`.
- **`CartItem`:** `Id`, `UserId`, `ProductId`, `Quantity`, `CreatedAt`, `UpdatedAt`; navigation: `User`, `Product`. *(Model và bảng đã tồn tại nhưng chưa có Controller sử dụng.)*
- **`Address`:** `Id`, `UserId`, `FullName`, `Phone`, `Street`, `Ward`, `District`, `City`, `IsDefault`, `CreatedAt`, `UpdatedAt`; navigation: `User`, `Orders`.
- **`Order`:** `Id`, `UserId`, `Status`, `TotalAmount`, `ShippingAddressId`, `Notes`, `CreatedAt`, `UpdatedAt`; navigation: `User`, `ShippingAddress`, `OrderDetails`.
- **`OrderDetail`:** `Id`, `OrderId`, `ProductId`, `Quantity`, `UnitPrice`; navigation: `Order`, `Product`.

#### DTOs (`backend/Tailstore.API/DTOs/`)

- **Auth & User (`AuthResponseDto.cs`, `RegisterRequestDto.cs`, `LoginRequestDto.cs`, `UpdateProfileRequestDto.cs`, `ChangePasswordRequestDto.cs`, `AssignRoleRequestDto.cs`):**
  - `RegisterRequestDto`: `Email` (Required, EmailAddress), `Password` (Required, MinLength 6), `ConfirmPassword` (Compare), `FirstName`, `LastName`, `Phone`.
  - `LoginRequestDto`: `Email`, `Password`.
  - `UpdateProfileRequestDto`: `FirstName`, `LastName`, `Phone`.
  - `ChangePasswordRequestDto`: `CurrentPassword`, `NewPassword` (MinLength 6), `ConfirmNewPassword` (Compare).
  - `AssignRoleRequestDto` (`UserId`, `Role`), `UpdateRoleRequestDto` (`Role`).
  - `AuthResponseDto`: `Success`, `Message`, `Token`, `TokenType` (`"Bearer"`), `ExpiresAt`, `User` (`UserInfoDto`), `Errors`.
  - `UserInfoDto`: `Id`, `Email`, `FirstName`, `LastName`, `FullName` (computed), `Phone`, `Role`, `CreatedAt`.
- **Category (`CategoryDto.cs`):** `CategoryDto` (`Id`, `Name`, `Slug`, `Description`, `ImageUrl`, `ProductCount`), `CreateCategoryRequestDto`, `UpdateCategoryRequestDto`.
- **Product (`ProductDto.cs`):** `ProductDto`, `CreateProductRequestDto`, `UpdateProductRequestDto`, `PagedResultDto<T>` (`Items`, `TotalCount`, `Page`, `PageSize`, `TotalPages`).
- **Order (`CreateOrderRequestDto.cs`):** `CreateOrderRequestDto` (`FullName`, `Email`, `Phone`, `Address`, `City`, `District`, `Ward`, `Notes`, `PaymentMethod`, `ShippingFee`, `DiscountAmount`, `CouponCode`, `Items`), `OrderItemDto` (`ProductId`, `Name`, `Price`, `Quantity`, `Image`), `OrderResponseDto` (`Success`, `Message`, `OrderId`, `OrderCode`, `TotalAmount`), `UpdateOrderStatusRequestDto` (`Status`, `Notes`).

### Các Service

- `IAuthService` & `AuthService` (đăng ký `Scoped` trong `Program.cs`):
  - `RegisterAsync`: Kiểm tra email trùng; cho phép nâng cấp bản ghi guest (đánh dấu qua `GuestPasswordSentinel` trong `AuthService.cs`); gán quyền `Admin` cho người dùng đăng ký thật đầu tiên, các user sau là `Customer`; băm mật khẩu BCrypt (`workFactor: 11`) và phát hành JWT.
  - `LoginAsync`: Kiểm tra email + xác thực `BCrypt.Verify`, phát hành JWT.
  - `GetUserProfileAsync`, `UpdateProfileAsync`, `ChangePasswordAsync`, `RefreshTokenAsync`, `AssignRoleAsync`, `GetAllUsersAsync`.
  - `GenerateJwtToken`, `HashPassword`, `VerifyPassword`.

### Middleware

Thứ tự middleware pipeline trong `backend/Tailstore.API/Program.cs`:
1. `app.MapOpenApi()` (chỉ bật trong môi trường `Development`, đường dẫn mặc định `/openapi/v1.json`; không cài Swagger UI).
2. `app.UseCors("FrontendPolicy")` — cho phép các origin `localhost`/`127.0.0.1` cổng `5500`, `8000`, `3000`, `8080` và `"null"` (`file://`), cho phép mọi header và method.
3. `app.UseAuthentication()` — xác thực JWT Bearer.
4. `app.UseAuthorization()` — kiểm tra `[Authorize]` và role/policy.
5. `app.UseDefaultFiles()` + `app.UseStaticFiles()` — trỏ tới `frontendPath` (`../..` tức thư mục gốc dự án), mặc định mở `index.html` và bổ sung MIME `.svg`, `.webp`.
6. `app.UseHttpsRedirection()`.
7. `app.MapControllers()` và các minimal endpoint (`/health`, `/checkout`, `/cart`).
*(Chưa có Global Exception Handler middleware, Rate Limiting hay Security Headers middleware.)*

### Authentication và Authorization

- **Cơ chế Authentication:** JWT Bearer (`SymmetricSecurityKey` với thuật toán `HMAC-SHA256`), thời hạn mặc định `1440` phút (24 giờ), `ClockSkew = TimeSpan.Zero`, `ValidateIssuer = true`, `ValidateAudience = true`, `ValidateLifetime = true`, `ValidateIssuerSigningKey = true`, `RequireHttpsMetadata = false`.
- **Claims trong Token:** `ClaimTypes.NameIdentifier` (`user.Id`), `ClaimTypes.Email`, `ClaimTypes.Name`, `ClaimTypes.Role` (`Admin` / `Customer`), `JwtRegisteredClaimNames.Jti`.
- **Cơ chế Authorization:**
  - Role-based: `[Authorize(Roles = "Admin")]` trên các endpoint quản trị.
  - Policies khai báo trong `Program.cs`: `"RequireAdminRole"` và `"RequireCustomerRole"`.
  - Quy tắc đặc biệt: User đăng ký thật đầu tiên trong DB tự động nhận quyền `Admin`; Admin không thể tự hạ quyền của chính mình (`ExecuteAssignRoleAsync`).

### Danh sách API Endpoint

| STT | Nhóm | Method | Endpoint | Quyền truy cập | Chức năng & Trạng thái |
| :---: | :--- | :--- | :--- | :--- | :--- |
| 1 | Infra | `GET` | `/health` | Public | Kiểm tra API sống (`status`, `timestamp`, `environment`, `version`). **Đã hoàn thành & kiểm thử.** |
| 2 | Infra | `GET` | `/checkout` | Public | Trả về file tĩnh `checkout.html`. **Đã hoàn thành & kiểm thử.** |
| 3 | Infra | `GET` | `/cart` | Public | Trả về file tĩnh `cart.html`. **Đã hoàn thành & kiểm thử.** |
| 4 | Docs | `GET` | `/openapi/v1.json` | Public (Dev) | Tài liệu OpenAPI v1 do ASP.NET Core sinh tự động. **Đã hoàn thành & kiểm thử.** |
| 5 | Auth | `POST` | `/api/auth/register` | Public | Đăng ký tài khoản mới (trả `200` + JWT hoặc `409` nếu trùng email). **Đã code, chưa kiểm thử lại.** |
| 6 | Auth | `POST` | `/api/auth/login` | Public | Đăng nhập, trả về JWT + `UserInfoDto` (`200` hoặc `401`). **Đã code, chưa kiểm thử lại.** |
| 7 | Auth | `GET` | `/api/auth/me` | `[Authorize]` | Lấy hồ sơ tài khoản hiện tại. **Đã code (401 khi unauth OK, chưa test với JWT).** |
| 8 | Auth | `POST` | `/api/auth/refresh` | `[Authorize]` | Cấp lại JWT token mới cho user đang đăng nhập. **Đã code, chưa kiểm thử.** |
| 9 | Auth | `PUT` | `/api/auth/profile` | `[Authorize]` | Cập nhật `FirstName`, `LastName`, `Phone`. **Đã code, chưa kiểm thử.** |
| 10 | Auth | `POST` | `/api/auth/change-password` | `[Authorize]` | Đổi mật khẩu sau khi xác thực mật khẩu cũ. **Đã code, chưa kiểm thử.** |
| 11 | Auth | `POST` | `/api/auth/assign-role` | `Admin` | Gán quyền `Admin`/`Customer` theo `userId` trong body. **Đã code, chưa kiểm thử.** |
| 12 | Auth | `PUT` | `/api/auth/users/{id}/role` | `Admin` | Gán quyền `Admin`/`Customer` theo `{id}` trên route. **Đã code, chưa kiểm thử.** |
| 13 | Auth | `GET` | `/api/auth/users` | `Admin` | Danh sách toàn bộ user. **Đã code (401 khi unauth OK, chưa test Admin JWT).** |
| 14 | Auth | `GET` | `/api/auth/users/{id}` | `Admin` | Chi tiết user theo ID. **Đã code, chưa kiểm thử.** |
| 15 | Category | `GET` | `/api/categories` | Public | Lấy danh sách danh mục kèm `ProductCount`. **Đã hoàn thành & kiểm thử.** |
| 16 | Category | `GET` | `/api/categories/{id}` | Public | Lấy chi tiết danh mục theo ID. **Đã code, chưa kiểm thử.** |
| 17 | Category | `POST` | `/api/categories` | `Admin` | Tạo danh mục mới, tự sinh slug duy nhất. **Đã code, chưa kiểm thử.** |
| 18 | Category | `PUT` | `/api/categories/{id}` | `Admin` | Cập nhật danh mục và kiểm tra trùng slug. **Đã code, chưa kiểm thử.** |
| 19 | Category | `DELETE` | `/api/categories/{id}` | `Admin` | Xóa danh mục (trả `409` nếu còn sản phẩm). **Đã code, chưa kiểm thử.** |
| 20 | Product | `GET` | `/api/products` | Public | Lấy danh sách sản phẩm hỗ trợ `search`, `categoryId`, `categorySlug`, `minPrice`, `maxPrice`, `sort` (`price_asc`, `price_desc`, `name_asc`, mặc định newest), `page`, `pageSize`. **Đã hoàn thành & kiểm thử.** |
| 21 | Product | `GET` | `/api/products/{id}` | Public | Lấy chi tiết sản phẩm theo ID. **Đã code, chưa kiểm thử.** |
| 22 | Product | `GET` | `/api/products/slug/{slug}` | Public | Lấy chi tiết sản phẩm theo slug. **Đã code, chưa kiểm thử.** |
| 23 | Product | `POST` | `/api/products` | `Admin` | Thêm sản phẩm mới. **Đã code, chưa kiểm thử.** |
| 24 | Product | `PUT` | `/api/products/{id}` | `Admin` | Cập nhật sản phẩm. **Đã code, chưa kiểm thử.** |
| 25 | Product | `DELETE` | `/api/products/{id}` | `Admin` | Xóa sản phẩm (trả `409` nếu đã có trong `OrderDetails`). **Đã code, chưa kiểm thử.** |
| 26 | Order | `POST` | `/api/orders` | Public / Optional JWT | Tạo đơn hàng mới (guest hoặc user đăng nhập), tạo địa chỉ giao hàng và chi tiết đơn. **Đã code, chưa kiểm thử lại E2E (cần sửa bảo mật).** |
| 27 | Order | `GET` | `/api/orders/my-orders` | `[Authorize]` | Xem lịch sử đơn hàng của user đang đăng nhập. **Đã code (401 khi unauth OK, chưa test với JWT).** |
| 28 | Order | `GET` | `/api/orders` | `Admin` | Danh sách toàn bộ đơn hàng (lọc theo `status`, phân trang). **Đã code (401 khi unauth OK, chưa test Admin JWT).** |
| 29 | Order | `PATCH` | `/api/orders/{id}/status` | `Admin` | Cập nhật trạng thái đơn hàng (`OrderStatus`) và ghi chú Admin. **Đã code, chưa kiểm thử.** |
| 30 | Order | `GET` | `/api/orders/{id}` | Public *(thiếu auth)* | Xem chi tiết một đơn hàng theo ID. **Đã code, chưa kiểm thử (có lỗ hổng IDOR).** |

### Các API chưa có / chưa hoàn thành ở Backend

- `POST /api/auth/logout` và cơ chế thu hồi token / Refresh Token lưu DB.
- Quên mật khẩu / đặt lại mật khẩu (`forgot-password`, `reset-password`).
- **Cart API (`CartController`):** Chưa có endpoint đồng bộ giỏ hàng với bảng `CartItems` trong PostgreSQL.
- **Reviews API:** Chưa có model/controller cho đánh giá sản phẩm (form ở `single-product-page.html` chưa có backend).
- **Newsletter / Subscribe API:** Chưa có endpoint lưu email nhận tin từ `index.html`.
- **Coupon / Voucher API:** Mã giảm giá (`TLEE10`, `GIAM10`, `FREESHIP`, `WELCOME`) đang hardcode trên Frontend `script.js`, chưa có bảng và validation phía Backend.
- **Admin Dashboard Analytics API:** Chưa có endpoint thống kê doanh thu/đơn hàng/tồn kho.
- **Hủy đơn hàng phía khách hàng:** Chưa có endpoint cho khách hàng tự hủy đơn ở trạng thái `Pending`.

---

## 5. Database

- **Loại Database:** PostgreSQL (local chạy phiên bản `17.12` via Homebrew, EF Core `9.0.4` + Npgsql `9.0.4`).
- **Danh sách bảng:** `Users`, `Categories`, `Products`, `Addresses`, `CartItems`, `Orders`, `OrderDetails` và bảng hệ thống `__EFMigrationsHistory`.

### Bảng, Trường quan trọng, Khóa chính & Khóa ngoại

| Bảng | Primary Key | Các trường quan trọng & Ràng buộc | Foreign Key & Quan hệ |
| :--- | :--- | :--- | :--- |
| **`Users`** | `Id` (`int`, identity) | `Email` (varchar 256, **Unique Index** `IX_Users_Email`), `PasswordHash` (`text`), `FirstName` (varchar 100), `LastName` (varchar 100), `Phone` (varchar 20, nullable), `Role` (`int`: 0/1), `CreatedAt`, `UpdatedAt` | — (1-N tới `Addresses`, `CartItems`, `Orders`) |
| **`Categories`** | `Id` (`int`, identity) | `Name` (varchar 200), `Slug` (varchar 200, **Unique Index** `IX_Categories_Slug`), `Description`, `ImageUrl`, `CreatedAt`, `UpdatedAt` | — (1-N tới `Products`) |
| **`Products`** | `Id` (`int`, identity) | `Name` (varchar 300), `Slug` (varchar 300, **Unique Index** `IX_Products_Slug`), `Description`, `Price` (`numeric(18,2)`), `CompareAtPrice` (`numeric(18,2)`, nullable), `Stock` (`int`), `ImageUrl`, `CategoryId`, `CreatedAt`, `UpdatedAt` | `CategoryId` → `Categories.Id` (`OnDelete: Restrict`) |
| **`Addresses`** | `Id` (`int`, identity) | `UserId`, `FullName` (200), `Phone` (20), `Street` (500), `Ward` (200), `District` (200), `City` (200), `IsDefault` (`bool`), `CreatedAt`, `UpdatedAt` | `UserId` → `Users.Id` (`OnDelete: Cascade`) |
| **`CartItems`** | `Id` (`int`, identity) | `UserId`, `ProductId`, `Quantity` (`int`), `CreatedAt`, `UpdatedAt` | `UserId` → `Users.Id` (`Cascade`); `ProductId` → `Products.Id` (`Cascade`) |
| **`Orders`** | `Id` (`int`, identity) | `UserId`, `Status` (`int` enum `OrderStatus`), `TotalAmount` (`numeric(18,2)`), `ShippingAddressId` (nullable), `Notes`, `CreatedAt`, `UpdatedAt` | `UserId` → `Users.Id` (`Restrict`); `ShippingAddressId` → `Addresses.Id` (`SetNull`) |
| **`OrderDetails`** | `Id` (`int`, identity) | `OrderId`, `ProductId`, `Quantity` (`int`), `UnitPrice` (`numeric(18,2)`) | `OrderId` → `Orders.Id` (`Cascade`); `ProductId` → `Products.Id` (`Restrict`) |

### Quan hệ giữa các bảng

- `Users (1) ── (N) Addresses` (Xóa User thì xóa Address)
- `Users (1) ── (N) Orders` (Không cho xóa User nếu đã có Order — `Restrict`)
- `Addresses (1) ── (N) Orders` (Nếu Address bị xóa, `ShippingAddressId` set `NULL`)
- `Categories (1) ── (N) Products` (Không cho xóa Category khi còn Product — `Restrict`)
- `Orders (1) ── (N) OrderDetails` (Xóa Order thì xóa OrderDetail — `Cascade`)
- `Products (1) ── (N) OrderDetails` (Không cho xóa Product đã nằm trong đơn — `Restrict`)
- `Users (N) ── (N) Products` thông qua bảng trung gian `CartItems`

### Migration hiện có & Trạng thái kết nối Database

- **Migration hiện có:** `20261128173551_InitialCreate` (EF Core `9.0.4`), đã áp dụng đầy đủ vào database `tailstore` (không có pending migration).
- **Trạng thái kết nối Database hiện tại:** Đã kết nối và hoạt động bình thường trên máy phát triển (`localhost:5432`, tên database `tailstore`).
  - Cấu hình đọc connection string theo thứ tự: biến môi trường `TAILSTORE_DB_CONNECTION` → `ConnectionStrings:DefaultConnection` (hiện đang cấu hình trong `dotnet user-secrets` của project `Tailstore.API`) → fallback trong `Program.cs`.
  - Lưu ý thực tế trên máy local macOS Homebrew PostgreSQL: role mặc định `postgres` chưa tồn tại, DB chạy dưới quyền user hệ thống hiện tại thông qua `dotnet user-secrets`.
  - **Dữ liệu hiện có trong DB (tại thời điểm kiểm tra):** `Users`: 3 bản ghi, `Categories`: 1 bản ghi (*"Trang sức TLEE"*), `Products`: 3 bản ghi (được tự tạo qua luồng đặt hàng trước đó; hiện chưa có Data Seeder cho catalog), `Orders`: 3 bản ghi, `OrderDetails`: 4 bản ghi, `Addresses`: 3 bản ghi, `CartItems`: 0 bản ghi.

---

## 6. Chức năng hệ thống

| Chức năng | Trạng thái | Chi tiết thực tế |
| :--- | :--- | :--- |
| **Đăng ký** | Đang phát triển | Backend `POST /api/auth/register` đã code đầy đủ (BCrypt + JWT, user đầu là Admin); Frontend `register.html` đã nối API nhưng bỏ qua field Họ tên (`register-fullname`). Chưa kiểm thử E2E trong phiên này. |
| **Đăng nhập** | Đang phát triển | Backend `POST /api/auth/login` đã code và phát hành JWT; Frontend `register.html` đã gọi API nhưng chỉ lưu `tlee_user`, **không lưu `data.token`**, nên chưa gửi được JWT cho các request cần xác thực. Chưa kiểm thử E2E trong phiên này. |
| **Đăng xuất** | Chưa thực hiện | Chưa có nút đăng xuất / xóa phiên `localStorage` trên giao diện và chưa có endpoint `/api/auth/logout` hay thu hồi token ở Backend. |
| **Quản lý sản phẩm** | Đang phát triển | Backend đã code đầy đủ CRUD `/api/products`; `GET /api/products` đã kiểm thử HTTP 200. Các endpoint Admin (`POST`/`PUT`/`DELETE`) chưa kiểm thử; Frontend chưa lấy sản phẩm từ API và chưa có giao diện quản trị sản phẩm. |
| **Danh mục** | Đang phát triển | Backend đã code đầy đủ CRUD `/api/categories`; `GET /api/categories` đã kiểm thử HTTP 200. Các endpoint Admin chưa kiểm thử; danh mục trên Frontend mới là HTML tĩnh. |
| **Giỏ hàng** | Đang phát triển | Frontend `cart.html` + `script.js` đã xử lý giỏ hàng qua `localStorage` (`tlee_cart`) và badge header. Bảng `CartItems` trong DB chưa có `CartController`; nút thêm giỏ ở `index.html` và `shop.html` chưa gắn JS. |
| **Đặt hàng** | Đang phát triển | Frontend `checkout.html` đã gửi `POST /api/orders`; Backend `OrdersController.CreateOrder` đã code (DB đã từng lưu 3 đơn hàng). Còn lỗi tin tưởng giá/giảm giá từ client, chưa trừ tồn kho và chưa kiểm thử E2E lại. |
| **Thanh toán COD** | Đang phát triển | UI `checkout.html` mặc định chọn `paymentMethod: "cod"` và Backend lưu thông tin phương thức vào `Order.Notes`; chưa tách bảng/cột trạng thái thanh toán riêng và chưa kiểm thử E2E lại. |
| **Lịch sử đơn hàng** | Đang phát triển | Backend đã code `GET /api/orders/my-orders` (trả `401` khi chưa đăng nhập); chưa kiểm thử với JWT và chưa có trang giao diện lịch sử đơn hàng trên Frontend. |
| **Admin Dashboard** | Chưa thực hiện | Chưa có trang quản trị (`admin.html`) và chưa có API thống kê tổng quan cho Admin. |
| **Quản lý người dùng** | Đã code nhưng chưa kiểm thử | Backend đã code `GET /api/auth/users`, `GET /api/auth/users/{id}`, `GET /api/auth/me`, `PUT /api/auth/profile`, `POST /api/auth/change-password`; kiểm tra không token trả `401`, chưa kiểm thử với JWT và chưa có UI Frontend. |
| **Phân quyền** | Đã code nhưng chưa kiểm thử | Backend đã cấu hình JWT Role claims (`Admin`, `Customer`), policies `RequireAdminRole` / `RequireCustomerRole`, các API `POST /api/auth/assign-role`, `PUT /api/auth/users/{id}/role` và chặn tự hạ quyền Admin; chưa kiểm thử với JWT và chưa có UI. |

---

## 7. Hướng dẫn cài đặt và chạy dự án

### Yêu cầu môi trường

- **.NET SDK 9.0** (`dotnet --version`)
- **PostgreSQL** đang chạy (ví dụ cổng `5432`)
- **Node.js & npm** (nếu cần cài lại `node_modules` hoặc build Tailwind CSS)
- **EF Core CLI** (nếu chạy migration qua CLI): `dotnet tool install --global dotnet-ef`

### 1. Cài đặt thư viện Frontend

Tại thư mục gốc dự án:
```bash
npm install
```

### 2. Cấu hình Database

Tạo database PostgreSQL trống tên `tailstore` (thay `<postgres_user>` bằng user PostgreSQL trên máy bạn):
```bash
createdb -U <postgres_user> tailstore
```

Cấu hình chuỗi kết nối an toàn bằng **User Secrets** (khuyến nghị cho môi trường phát triển) hoặc **biến môi trường** (thay placeholder bằng thông tin thực tế của bạn):

- **Cách A — Dùng User Secrets:**
  ```bash
  cd backend/Tailstore.API
  dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<YOUR_POSTGRES_CONNECTION_STRING>"
  ```
- **Cách B — Dùng biến môi trường:**
  ```bash
  export TAILSTORE_DB_CONNECTION="<YOUR_POSTGRES_CONNECTION_STRING>"
  ```

*(Tùy chọn khuyến nghị)* Cấu hình khóa ký JWT riêng qua User Secrets hoặc biến môi trường cấu hình:
```bash
dotnet user-secrets set "JwtSettings:SecretKey" "<your_strong_jwt_secret_at_least_32_chars>"
```

### 3. Chạy Migration

Tại thư mục `backend/Tailstore.API`:
```bash
cd backend/Tailstore.API
dotnet ef migrations list
dotnet ef database update
```

### 4. Chạy Backend (kiêm phục vụ Static Files Frontend tại cổng `5221`)

Tại thư mục `backend/Tailstore.API`:
```bash
cd backend/Tailstore.API
dotnet restore
dotnet build
dotnet run --launch-profile http
```
*(Hoặc `dotnet run --launch-profile https` để chạy thêm `https://localhost:7042`.)*

Sau khi chạy, truy cập:
- Trang chủ Frontend: `http://localhost:5221/`
- Health check API: `http://localhost:5221/health`
- OpenAPI spec (Development): `http://localhost:5221/openapi/v1.json`

### 5. Chạy Frontend độc lập (tùy chọn)

Tại thư mục gốc dự án:
```bash
# Chạy Tailwind CSS ở chế độ watch nếu chỉnh sửa CSS
npm run dev

# Mở server tĩnh ở cổng 8000 (CORS Backend đã cấu hình cho phép localhost:8000)
python3 -m http.server 8000
```
Mở trình duyệt tại `http://localhost:8000/index.html` (cần chạy song song Backend tại `http://localhost:5221` nếu kiểm tra đăng ký, đăng nhập, đặt hàng).

### 6. Kiểm tra API

Kiểm tra nhanh bằng `curl`:
```bash
curl -i http://localhost:5221/health
curl -i http://localhost:5221/api/categories
curl -i "http://localhost:5221/api/products?page=1&pageSize=12"
```
Hoặc sử dụng file `backend/Tailstore.API/Tailstore.API.http` trực tiếp trong VS Code / JetBrains Rider.

### 7. Build dự án

- **Build Frontend CSS (minify `assets/css/styles.css`):**
  ```bash
  npm run build
  ```
- **Build Backend (Release):**
  ```bash
  cd backend/Tailstore.API
  dotnet build --configuration Release
  ```
- **Publish Backend (tạo gói triển khai):**
  ```bash
  cd backend/Tailstore.API
  dotnet publish --configuration Release --output ./publish
  ```

---

## 8. Triển khai Hosting

- **Phương án triển khai Frontend:** **Chưa xác định.** Hiện tại Backend ASP.NET Core có thể tự phục vụ file tĩnh từ thư mục gốc (`UseStaticFiles`), hoặc có thể tách Frontend đưa lên Static Hosting (Vercel, Netlify, Cloudflare Pages) nếu cấu hình lại `API_BASE_URL` và CORS.
- **Phương án triển khai Backend:** **Chưa xác định.** Dự án dùng `.NET 9.0` nên phù hợp triển khai trên Linux VPS, Docker container, Azure App Service, Render hoặc Railway (hiện chưa có `Dockerfile` hay script deploy).
- **Phương án triển khai Database:** **Chưa xác định.** Có thể dùng Managed PostgreSQL (Neon, Supabase, Railway, Render, RDS) hoặc PostgreSQL tự cài trên VPS.
- **Domain và API URL hiện có:** **Chưa xác định** (chưa có domain hoặc môi trường production nào được triển khai; hiện chỉ chạy local tại `http://localhost:5221` / `https://localhost:7042` / `http://localhost:8000`).

### Các biến môi trường cần cấu hình khi triển khai (chỉ tên biến)

| Tên biến môi trường | Mục đích | Ghi chú kỹ thuật |
| :--- | :--- | :--- |
| `TAILSTORE_DB_CONNECTION` | Chuỗi kết nối PostgreSQL | Ưu tiên cao nhất trong `Program.cs`. |
| `ConnectionStrings__DefaultConnection` | Chuỗi kết nối PostgreSQL chuẩn ASP.NET Core | Dùng nếu không set `TAILSTORE_DB_CONNECTION`. |
| `JwtSettings__SecretKey` | Khóa bí mật ký JWT | **Lưu ý:** Hiện `Program.cs` và `AuthService.cs` đọc `JwtSettings:SecretKey` (từ `appsettings.json`) *trước* `TAILSTORE_JWT_SECRET`, vì vậy phải override bằng `JwtSettings__SecretKey` hoặc xóa key mặc định trong `appsettings.json`. |
| `TAILSTORE_JWT_SECRET` | Biến môi trường dự phòng cho JWT Secret | Chỉ có hiệu lực nếu `JwtSettings:SecretKey` không có giá trị trong config. |
| `JwtSettings__Issuer` | JWT Issuer | Mặc định `"Tailstore.API"`. |
| `JwtSettings__Audience` | JWT Audience | Mặc định `"Tailstore.Client"`. |
| `JwtSettings__ExpiryMinutes` | Thời gian sống của JWT (phút) | Mặc định `1440`. |
| `ASPNETCORE_ENVIRONMENT` | Môi trường chạy (`Production` / `Development`) | Ở `Production`, `/openapi/v1.json` sẽ tắt. |
| `ASPNETCORE_URLS` | Địa chỉ lắng nghe của Kestrel | Ví dụ `http://0.0.0.0:8080`. |

### Những bước triển khai còn thiếu

1. Loại bỏ secret/connection string mặc định khỏi `appsettings.json`, `Program.cs` và `AuthService.cs`.
2. Tách thư mục public frontend (`wwwroot` hoặc `frontend/`) thay vì trỏ `UseStaticFiles` vào thư mục gốc `../..` chứa mã nguồn `backend/`.
3. Tham số hóa danh sách CORS origins từ `appsettings`/env thay vì hardcode `localhost` và `"null"`.
4. Tham số hóa `API_BASE_URL` trong `assets/js/script.js` theo môi trường production.
5. Bật `RequireHttpsMetadata = true` cho JWT Bearer khi chạy sau HTTPS và chuẩn hóa tên file ảnh trùng khớp hoa-thường cho hệ điều hành Linux.
6. Tạo `Dockerfile` / cấu hình Reverse Proxy (Nginx/Caddy) / CI-CD workflow.

---

## 9. Kiểm thử

### Các chức năng đã kiểm thử và kết quả

*(Ghi nhận dựa trên lần kiểm tra trực tiếp ngày `2026-12-01`. Hiện dự án **chưa có** project Unit Test hay Integration Test tự động.)*

| Hạng mục kiểm tra | Cách kiểm tra | Kết quả thực tế |
| :--- | :--- | :--- |
| **Build Backend** | `dotnet build backend/Tailstore.API/Tailstore.API.csproj --no-restore` | **Đạt:** Build thành công (`0 Warning(s)`, `0 Error(s)`). |
| **Database & Migration** | `psql -d tailstore` & `dotnet ef migrations list --no-build` | **Đạt:** PostgreSQL `17.12` đang chạy, migration `20261128173551_InitialCreate` đã áp dụng, 7 bảng nghiệp vụ tồn tại và có sẵn dữ liệu test cũ (`3 Users`, `1 Category`, `3 Products`, `3 Orders`, `4 OrderDetails`, `3 Addresses`). |
| **Health & Static Endpoints** | `curl` `GET /health`, `/`, `/checkout`, `/cart`, `/openapi/v1.json` | **Đạt:** Tất cả trả về `HTTP 200`; `/health` trả `status: "healthy"`, `version: "1.0.0"`. |
| **Public Read APIs** | `curl` `GET /api/categories`, `GET /api/products?page=1&pageSize=12` | **Đạt:** Trả về `HTTP 200` (1 danh mục, 3 sản phẩm). |
| **Auth Guard (Unauthenticated)** | `curl` không token tới `GET /api/auth/me`, `/api/orders/my-orders`, `/api/auth/users`, `/api/orders` | **Đạt:** Tất cả trả về `HTTP 401`. |
| **Auth/Admin/Order Mutation & UI E2E** | Chưa chạy trong phiên này | **Chưa kiểm thử:** Các flow `POST /api/auth/register`, `login`, `POST /api/orders`, Admin CRUD, đổi mật khẩu, phân quyền và tương tác trình duyệt đầy đủ chưa được test E2E. |

### Những lỗi đã phát hiện

- **Frontend:** Toàn bộ 10 lỗi đã liệt kê ở Mục 3 (crash JS do `.cart-wrapper` và `.mobile-menu` bị `null`, xung đột toggle `#search-icon`, nút thêm giỏ ở `index.html`/`shop.html` chưa hoạt động, login không lưu JWT token, đăng ký bỏ qua `register-fullname`, discount row ẩn vĩnh viễn, thẻ `<article>` đóng bằng `</div>` ở `single-product-page.html`, link `category.html` 404, lệch hoa-thường tên ảnh thương hiệu trên `index.html`, dư thẻ `</style>` và cú pháp CSS thừa ở `checkout.html`).
- **Backend / Dữ liệu:**
  - Trong database hiện tại, 3 bản ghi `Products` được sinh từ đợt test `2026-11-28` có `Slug` vẫn giữ dấu tiếng Việt (ví dụ `nhẫn-vàng-đính-đá-aurora-27d2ff`), dù `SlugHelper.cs` hiện tại đã xử lý bỏ dấu tiếng Việt cho dữ liệu mới.
  - `OrdersController.CreateOrder` không đối chiếu giá sản phẩm từ DB, không kiểm tra tồn kho, không trừ `Stock`, và tự tạo bản ghi `Product` mới khi `ProductId` không khớp hoặc `null`.
  - Thiếu dữ liệu seed ban đầu cho 6 sản phẩm và các danh mục hiển thị trên giao diện tĩnh.

### Những lỗi đã sửa

- Theo lịch sử chỉnh sửa gần nhất trước thời điểm lập tài liệu (trước khi đóng băng code để viết `README.md`): giao diện HTML/CSS đã được bổ sung chuẩn `box-sizing: border-box`, trạng thái `:focus-visible`/`:active`, prefix `-webkit-/-moz-/-ms-`, animation trong `assets/css/custom.css`, một số thẻ ngữ nghĩa `<main>`, `<article>`, `alt`/`title`, và thuộc tính `method="GET"`/`"POST"` cho form.
- Các lỗi Frontend/Backend còn lại liệt kê bên trên và bên dưới **chưa được sửa**.

### Những lỗi chưa sửa

- Toàn bộ các lỗi Frontend ở Mục 3 và các lỗi nghiệp vụ/bảo mật Backend ở Mục 4 & dưới đây đều **chưa được sửa** trong source code hiện tại.

### Các vấn đề bảo mật cần lưu ý

1. **Lộ bí mật mặc định trong source code:** `appsettings.json` lưu sẵn `JwtSettings:SecretKey`; `Program.cs` và `AuthService.cs` chứa fallback `JwtSettings:SecretKey` và fallback PostgreSQL connection string mặc định. Ngoài ra, thứ tự ưu tiên đọc `Configuration["JwtSettings:SecretKey"]` trước `TAILSTORE_JWT_SECRET` khiến biến môi trường `TAILSTORE_JWT_SECRET` sẽ bị ghi đè bởi `appsettings.json` nếu không xóa khỏi file cấu hình.
2. **Nguy cơ lộ mã nguồn & file cấu hình qua Static Files (`Program.cs` dòng 132–151):** `frontendPath` trỏ lên `../..` (thư mục gốc toàn dự án), nên `UseStaticFiles` phục vụ cùng gốc chứa thư mục `backend/`, `appsettings.json`, `package.json`... qua HTTP.
3. **Thao túng giá và giảm giá ở `POST /api/orders` (`OrdersController.cs` dòng 121–163):** Backend tính `subtotal` và `totalAmount` trực tiếp từ `item.Price`, `dto.ShippingFee`, `dto.DiscountAmount` do client gửi lên mà không kiểm tra giá trong DB hay xác thực `CouponCode`.
4. **Lỗ hổng IDOR tại `GET /api/orders/{id}` (`OrdersController.cs` dòng 314):** Không có `[Authorize]` và không kiểm tra người tạo đơn, cho phép bất kỳ ai dò ID để xem họ tên, SĐT, địa chỉ và sản phẩm của người khác.
5. **Gắn đơn hàng vào tài khoản có sẵn không cần đăng nhập (`OrdersController.cs` dòng 64–98):** Nếu khách vãng lai nhập email trùng với tài khoản đã đăng ký, đơn hàng và địa chỉ mới (`IsDefault = true`) sẽ bị gắn vào tài khoản đó.
6. **Chèn HTML không escape (XSS tiềm ẩn) trong `assets/js/script.js`:** Các hàm render giỏ hàng/checkout ghép `item.name`, `item.category`, `item.image` trực tiếp vào `innerHTML`.
7. **CORS và HTTPS dev setting (`Program.cs`):** `FrontendPolicy` cho phép `"null"` origin (`file://`) và `JwtBearer` đặt `RequireHttpsMetadata = false`; cần siết chặt trước khi đưa lên production.

---

## 10. Tình trạng và công việc tiếp theo

- **Tiến độ tổng thể:** Dự án đang ở mức **Prototype / MVP đang phát triển** — giao diện 7 trang HTML và cấu trúc Backend API + PostgreSQL đã có sẵn và build thành công, nhưng việc tích hợp giữa Frontend và Backend còn dang dở (mới nối 3 API), chưa có Admin Dashboard/bộ test tự động và chưa xử lý các lỗ hổng bảo mật/nghiệp vụ cốt lõi.

### Những phần đã hoàn thành

- Bộ giao diện 7 trang HTML responsive cho thương hiệu TLEE JEWELRY kèm Tailwind CSS v4 + Swiper v11.
- Giỏ hàng phía client dùng `localStorage` trên `cart.html`, `checkout.html`, `single-product-page.html`.
- Backend `.NET 9` build sạch (`0 Warning(s), 0 Error(s)`), cấu hình EF Core + PostgreSQL `InitialCreate` migration hoạt động.
- Bộ API Auth (BCrypt + JWT + Role), Categories CRUD, Products CRUD (lọc/tìm/phân trang), Orders CRUD và `/health` check đã được cài đặt ở Backend.

### Những phần còn thiếu

- Lưu và đính kèm JWT token trên Frontend, chức năng Đăng xuất, trang Hồ sơ & Lịch sử đơn hàng.
- Tích hợp API sản phẩm & danh mục vào `index.html`, `shop.html`, `single-product-page.html`; xử lý filter/sort/wishlist/thêm giỏ ở trang chủ & cửa hàng.
- Giao diện Admin Dashboard và API thống kê.
- Bảng/API Voucher phía server, API giỏ hàng DB (`CartController`), API đánh giá sản phẩm và đăng ký nhận tin.
- Bộ kiểm thử tự động (Unit/Integration/E2E tests) và cấu hình triển khai Production (Docker, env config tách bạch, reverse proxy).

### Danh sách công việc ưu tiên tiếp theo

1. **[Ưu tiên cao — Bảo mật Backend]** Xóa secret/connection string hardcoded khỏi `appsettings.json`, `Program.cs`, `AuthService.cs`; giới hạn `UseStaticFiles` chỉ phục vụ thư mục public frontend (không lộ `backend/`); thêm `[Authorize]` + kiểm tra quyền sở hữu cho `GET /api/orders/{id}`.
2. **[Ưu tiên cao — Nghiệp vụ Đặt hàng]** Sửa `OrdersController.CreateOrder` để lấy giá sản phẩm từ PostgreSQL, kiểm tra & trừ `Stock`, xác thực `CouponCode` và phí vận chuyển phía server.
3. **[Ưu tiên cao — Tích hợp Auth & Cart Frontend]** Sửa lỗi `null` crash trong `assets/js/script.js` (`.cart-wrapper`, `.mobile-menu`, `#search-icon`), lưu `data.token` khi đăng nhập, gửi `firstName`/`lastName` khi đăng ký, gắn sự kiện thêm giỏ cho `index.html`/`shop.html`, hiển thị dòng giảm giá ở `cart.html`/`checkout.html`, và bổ sung nút Đăng xuất.
4. **[Ưu tiên trung bình — Dữ liệu động & HTML/CSS]** Tạo Data Seeder cho danh mục & 6 sản phẩm TLEE JEWELRY trong DB; nối `GET /api/products` & `GET /api/categories` cho `index.html`, `shop.html`, `single-product-page.html`; dọn các lỗi thẻ HTML/CSS (`checkout.html`, `404.html`, `single-product-page.html`, tên ảnh hoa-thường trên `index.html`, trang `404.html` thực).
5. **[Ưu tiên trung bình — Tính năng mở rộng]** Xây dựng trang Lịch sử đơn hàng (`my-orders`), trang Admin Dashboard (quản lý sản phẩm, danh mục, đơn hàng, người dùng, phân quyền), và API đánh giá sản phẩm / nhận tin.
6. **[Ưu tiên triển khai & Kiểm thử]** Viết bộ kiểm thử tự động (xUnit/WebApplicationFactory cho Backend, test luồng E2E cho Frontend) và chuẩn bị `Dockerfile` + cấu hình Hosting/Domain chính thức.

### Các quyết định kỹ thuật quan trọng đã được đưa ra

- **Stack độc lập giữa tĩnh & API:** Sử dụng HTML/CSS/Vanilla JS + Tailwind CSS v4 (không dùng React/SPA) kết hợp ASP.NET Core 9.0 Web API và PostgreSQL.
- **Phân phối chung qua Kestrel trong phát triển:** `Program.cs` cấu hình `UseStaticFiles` để chạy cả giao diện và API trên cùng origin `http://localhost:5221`, đồng thời mở CORS cho các cổng dev frontend (`5500`, `8000`, `3000`, `8080`).
- **Xác thực Stateless JWT + BCrypt:** Băm mật khẩu với `BCrypt.Net-Next` (`workFactor: 11`), phát hành JWT Bearer token hết hạn sau 24 giờ, tự động gán quyền `Admin` cho tài khoản đăng ký thật đầu tiên trong hệ thống.
- **Guest Checkout + Lưu giỏ hàng tạm ở `localStorage`:** Cho phép khách vãng lai đặt hàng COD/chuyển khoản từ giỏ hàng `localStorage` mà chưa bắt buộc đăng nhập trước.
