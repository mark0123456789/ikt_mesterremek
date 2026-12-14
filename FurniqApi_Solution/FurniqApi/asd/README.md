# furniq backend (valami_01)

ASP.NET Core Web API + EF Core (Pomelo MySQL/MariaDB) + Scalar, built from `furniq.sql`.
Responses are JSON with camelCase property names. Errors look like `{ "message": "..." }`.

## 1. Install

Delete the old warehouse files first (they have no tables in furniq and would clash with the new names):

- `Controllers/`: BacklogController, ProductController, QueriesController, UserController, WorkTaskController
- `Modells/`: AppUser.cs, BacklogEntry.cs, Product.cs, WorkTask.cs and the whole `Modells/DTOs` folder

Then copy `Controllers/`, `Helpers/`, `Modells/` and `Program.cs` into the project. Merge the
`ConnectionStrings` part of `appsettings.json` into yours (name: `FurniqDb`).

Packages (keep your project's target framework, `net9.0` or `net10.0`):

```
dotnet add package Pomelo.EntityFrameworkCore.MySql --version 9.0.0
dotnet add package Microsoft.EntityFrameworkCore --version 9.0.*
dotnet add package Scalar.AspNetCore
dotnet add package Microsoft.AspNetCore.OpenApi
```

Import `furniq.sql` in phpMyAdmin, start XAMPP MySQL, run the project, open `/scalar`.
Test logins from the seed data: `peter@gmail.com` / `test123`, `admin@furniq.hu` / `admin123`
(the plain text passwords are upgraded to a hash on first login).

## 2. Endpoints

Paged lists return `{ items, page, pageSize, totalCount, totalPages }`.

### User  `api/User`
| | |
|---|---|
| GET `/` | list (`role`, `search`) |
| GET `/{id}` | profile: user + addresses + order/review/cart counters |
| POST `/register` | sign up (role is always `user`) |
| POST `/` | admin creates a user (`role`: user/admin) |
| POST `/login` | `{ email, password }` -> user |
| PUT `/{id}` | partial update (name, email, phone, role) |
| PUT `/{id}/password` | `{ currentPassword, newPassword }` |
| DELETE `/{id}` | 409 if the user has orders |

### Address  `api/Address`
GET `/user/{userId}`, GET `/user/{userId}/default`, GET `/{id}`, POST `/`, PUT `/{id}`,
PUT `/{id}/default`, DELETE `/{id}`

### Category  `api/Category`
GET `/` (`includeInactive`), GET `/featured`, GET `/{id}`, GET `/{id}/products` (same filters as Product),
POST `/`, PUT `/{id}` (a rename also renames it on the products), DELETE `/{id}` (409 if it has products)

### Product  `api/Product`
| | |
|---|---|
| GET `/` | `category, search, minPrice, maxPrice, inStockOnly, includeInactive, sort, page, pageSize`; sort = `name`, `name_desc`, `price_asc`, `price_desc`, `newest`, `rating` |
| GET `/{id}` | `{ product, ratingBreakdown, reviews (latest 10), relatedProducts }` |
| POST `/`, PUT `/{id}` | create / partial update (category must exist in `categories`) |
| PUT `/{id}/stock` | `{ stock }` exact number |
| POST `/{id}/stock/adjust` | `{ delta }` +received / -removed |
| PUT `/{id}/active` | `{ active }` |
| DELETE `/{id}` | deletes; if the product has orders it is only deactivated |

### Cart  `api/Cart`
GET `/user/{userId}` (items, itemCount, total, canCheckout), GET `/user/{userId}/count`,
POST `/` `{ userId, productId, quantity }`, PUT `/{id}` `{ quantity }`, DELETE `/{id}`, DELETE `/user/{userId}`.
Add / update / remove return the updated cart.

### Order  `api/Order`
| | |
|---|---|
| GET `/options` | allowed statuses, payment methods, shipping methods |
| GET `/` | admin list: `userId, status, paymentMethod, shippingMethod, from, to, search, sort, page, pageSize` |
| GET `/{id}`, GET `/user/{userId}` (`status`) | |
| POST `/checkout` | `{ userId, paymentMethod, shippingMethod }` cart -> orders, stock lowered, cart emptied |
| POST `/buy-now` | `{ userId, productId, quantity, paymentMethod, shippingMethod }` |
| PUT `/{id}/status` | `{ status }` Processing / Shipped / Delivered |
| PUT `/{id}/cancel` | only while Processing, restores the stock |
| DELETE `/{id}` | only cancelled orders |

(The `orders` table has one product per row, so a checkout with 3 cart lines creates 3 order rows.)

### Review  `api/Review`
GET `/product/{productId}` (`sort`: newest/highest/lowest), GET `/user/{userId}`, GET `/latest?count=`,
GET `/{id}`, POST `/` `{ userId, productId, rating 1-5, comment }` (one per user+product), PUT `/{id}`, DELETE `/{id}`

### RoomItem  `api/RoomItem` (read-only, the 8 per-room tables)
GET `/rooms`, GET `/` (`search`, `includeInactive`), GET `/{room}` (e.g. `living_room` or `living-room`), GET `/{room}/{id}`

### Queries  `api/Queries`
Storefront
- GET `/products/new-arrivals?count=`
- GET `/products/best-sellers?count=`
- GET `/products/top-rated?count=&minReviews=`
- GET `/products/most-reviewed?count=`
- GET `/products/suggestions?q=&count=` (search box autocomplete)
- GET `/products/price-range?category=`
- GET `/products/by-ids?ids=1&ids=2`
- GET `/products/{id}/related?count=`
- GET `/products/{id}/rating-summary`

Customer area
- GET `/users/{userId}/summary`
- GET `/users/{userId}/purchased-products?notReviewedOnly=`
- GET `/users/{userId}/cart-problems`

Admin
- GET `/dashboard?lowStockThreshold=`
- GET `/orders/by-status`, `/orders/recent?count=`, `/orders/pending`
- GET `/orders/monthly-sales?year=`, `/orders/revenue?from=&to=`, `/orders/revenue-by-category`
- GET `/orders/payment-methods`, `/orders/shipping-methods`
- GET `/users/top-customers?count=`
- GET `/carts/abandoned?olderThanDays=`
- GET `/inventory/summary`, `/inventory/low-stock?threshold=`, `/inventory/out-of-stock`,
  `/inventory/never-ordered`, `/inventory/by-category`
- GET `/addresses/cities`

## 3. Not included (yet)

- No login token (JWT): `login` just returns the user, and the admin endpoints are open.
- No tables for warehouse tasks / backlog (picker, packer, shelf), because furniq.sql has none.
