# Tổng hợp công nghệ — Lập trình Front End (IN4529)

Tài liệu tổng hợp các công nghệ, thư viện và công cụ xuất hiện trong 5 chương PDF
(Chương 02 → Chương 06). Nội dung được rút ra từ chính các slide bài giảng.

---

## 1. Nền tảng Web

| Công nghệ | Vai trò | Xuất hiện ở |
|---|---|---|
| **HTML5** | Cấu trúc trang, semantic, accessibility (`nav`, `main`, `aria-*`) | Ch02 |
| **CSS hiện đại** | Trình bày giao diện | Ch02 |
| **JavaScript (ES2023+)** | Hành vi, thao tác DOM, gọi API | Ch03 |
| **DOM (Document Object Model)** | Cây đối tượng để JS thao tác trang | Ch03 |
| **Web APIs** | `fetch`, `setTimeout`, `localStorage`, `FormData`, `AbortController`, `URLSearchParams` | Ch03 |

---

## 2. CSS hiện đại & Responsive (Chương 02)

- **Selector / Specificity / Cascade / Kế thừa**
- **`@layer`** — xếp CSS thành tầng (`tokens`, `base`, `layout`, `components`)
- **Box model** và **`box-sizing: border-box`**
- **Đơn vị**: `px`, `rem`, `%`, `vw`, `vh`, `ch`, `clamp()`
- **Màu**: hex, `rgb()`, `color-mix()`, `oklch()`
- **Font**: system font stack, `@font-face`, `font-display: swap`, Google Fonts
- **Flexbox** — bố cục một chiều (`justify-content`, `align-items`, `gap`, `flex-wrap`)
- **Grid** — bố cục hai chiều (`grid-template-areas`, `fr`, `auto-fit`, `minmax()`, `subgrid`)
- **Responsive mobile-first** — `@media (width >= …)`, ảnh `srcset`/`sizes`, viewport meta
- **Container queries** (mở rộng)
- **CSS Nesting**, **`:has()`**, **`:where()`**, `:focus-visible`
- **Design tokens** (biến CSS `var(--…)`)
- **BEM** — quy ước đặt tên class
- **Tailwind CSS v4**

---

## 3. JavaScript hiện đại & DOM (Chương 03)

- **JavaScript** chạy trên trình duyệt (V8 / SpiderMonkey / JavaScriptCore) và **Node.js 24**
- **Biến**: `const` / `let` (không dùng `var`)
- **Kiểu dữ liệu**, so sánh `===` / `!==`, template literal, `?.`, `??`
- **Hàm**: khai báo, arrow function, callback, **closure**, scope
- **Object / Array**: destructuring, spread/rest, `map`, `filter`, `reduce`, `find`, `some`, `every`, `toSorted`, `Object.groupBy` — lập trình **bất biến (immutable)**
- **ES Modules**: `import` / `export`, `<script type="module">`
- **DOM**: `querySelector`, `createElement`, `textContent` (chống **XSS**) vs `innerHTML`, `replaceChildren`
- **Sự kiện**: `addEventListener`, **event delegation**, `preventDefault`
- **Form**: `FormData`
- **Bất đồng bộ**: event loop, **Promise**, `async/await`, `fetch`, 4 trạng thái (loading/empty/error/success), **`AbortController`**
- **Lưu trữ trình duyệt**: `localStorage`, URL search params, JSON
- **Công cụ**: **npm**, `package.json`, **Vite 8**, **ESLint**, `tsc`
- **Nhập môn TypeScript**: kiểu, `interface`, union, generic

---

## 4. React (Chương 04)

**Phiên bản chính:** React 19 · TypeScript · React Router 8 · Tailwind 4

- **React 19** + **TypeScript**, tạo dự án bằng **Vite** (`npm create vite@latest … --template react-ts`)
- **JSX**, component, props, children, composition
- **Hooks**:
  - `useState`, `useEffect`, `useRef`
  - `useActionState`, `useFormStatus`
  - `useOptimistic` (mở rộng)
  - `useEffectEvent` (mở rộng)
  - `use()` (đọc Context)
- **State**: bất biến, `map` + `key`, render có điều kiện, nâng state, dữ liệu suy ra, controlled input
- **Form Actions** (`<form action={fn}>`)
- **React Router 8**: route, layout, params, `Outlet`, `useSearchParams`, 404
- **Context API** (`createContext`, `useTheme`)
- **Tailwind CSS v4** (dùng `@theme`, không cần `tailwind.config.js`)
- **React Compiler** (tự memo, ít cần `useMemo`)
- **React DevTools**
- **Vitest** (kiểm thử)

---

## 5. Ráp API chuẩn clean (Chương 05)

**Phiên bản chính:** axios · TanStack Query 5 · Zod 4 · JWT · MSW 3

- **REST**: method, status code (2xx/4xx/5xx), JSON, phân trang, **CORS**, đọc API contract
- **axios**: một instance (`baseURL`, `timeout`, `withCredentials`), **interceptor** (request gắn token, response chuẩn hoá lỗi), huỷ request bằng `signal`
- **Kiến trúc lớp**: `UI → hook → api → shared/api` (feature-first), **DTO + Zod + mapper → model → hook → UI**
- **Zod 4** — validate schema ở ranh giới dữ liệu, suy ra kiểu TS
- **Chuẩn hoá lỗi**: `ApiError`, `ProblemDetails` (ASP.NET Core)
- **TanStack Query v5** — server state: query, mutation, key factory, `invalidateQueries`, optimistic update
- **Form nâng cao**: **React Hook Form** + **Zod** (`zodResolver`), lỗi server
- **Xác thực JWT**: access token trong bộ nhớ, **cookie refresh `httpOnly`**, route bảo vệ theo role
- **Zustand** — quản lý state đăng nhập
- **Kiểm thử**: **Vitest** + **React Testing Library** + **MSW 3** (giả lập API ở tầng network)

---

## 6. Next.js & triển khai (Chương 06)

**Phiên bản chính:** Next.js 16.4 · React 19 · Playwright · Vercel

- **Next.js 16.4** (App Router), tạo bằng `create-next-app` (`--ts --eslint --tailwind --react-compiler --src-dir --app --cache-components`)
- **Turbopack** — bundler mặc định của Next
- **Các mô hình render**: CSR, **SSR**, **SSG**, **Streaming**, **PPR** (Partial Prerendering)
- **App Router**: thư mục = đường dẫn, `layout.tsx`, `page.tsx`, `loading.tsx`, `error.tsx`, `not-found.tsx`, `route.ts`, route nhóm `(…)`, route động `[id]`, `[...path]`
- **Server Component** vs **Client Component** (`'use client'`, `import 'server-only'`)
- **Lấy dữ liệu trên server**: `serverFetch`, **`'use cache'`**, `cacheTag`, `cacheLife`, `revalidateTag`, `connection()`
- **Server Actions** và **Route Handler** làm **BFF**
- **Xác thực bằng cookie `httpOnly`**, `proxy.ts` (Middleware), `getSession`/`decodeSession`
- **Metadata** (`generateMetadata`), **`next/image`**, **`next/font`**, biến môi trường (Zod kiểm tra `API_URL`)
- **Kiểm thử & CI**:
  - **Playwright** — e2e test
  - **Vitest** + **React Testing Library** + **MSW**
  - **GitHub Actions** — CI (checkout → npm ci → Lint → Typecheck → Vitest → Build → Playwright)
  - **ESLint 9**, **Lighthouse**
- **Triển khai**: **Vercel**, **Docker standalone** (mở rộng)

---

## 7. Bảng công cụ / thư viện then chốt

| Nhóm | Công cụ / Thư viện |
|---|---|
| Ngôn ngữ | HTML5, CSS3, JavaScript (ES2023+), TypeScript |
| Build & Dev server | **Vite 8**, **Turbopack**, npm |
| UI Framework | **React 19**, **Next.js 16.4** |
| Điều hướng | **React Router 8**, Next.js App Router |
| Styling | CSS thuần, **Tailwind CSS v4**, BEM, design tokens |
| Gọi API | `fetch`, **axios**, **TanStack Query v5**, **Zod 4** |
| State | `useState`, Context, **Zustand** |
| Form | Form Actions (React 19), **React Hook Form** + Zod |
| Xác thực | **JWT**, cookie `httpOnly` |
| Kiểm thử | **Vitest**, **React Testing Library**, **MSW 3**, **Playwright** |
| Chất lượng code | **ESLint 9**, `tsc`, **Lighthouse**, **GitHub Actions** |
| Triển khai | **Vercel**, **Docker** |

---

## 8. Lộ trình công nghệ qua các chương

```
Ch02  HTML + CSS hiện đại (Flexbox, Grid, Responsive, Tailwind v4)
  │
Ch03  JavaScript + DOM + fetch + ES Modules + TypeScript + Vite + ESLint
  │
Ch04  React 19 + JSX + Hooks + React Router 8 + Tailwind + React Compiler
  │
Ch05  axios + TanStack Query + Zod + JWT + Zustand + React Hook Form + Vitest/MSW
  │
Ch06  Next.js 16.4 (App Router, RSC, Server Actions, Cache) + Playwright + Vercel
```

> Ghi chú: một số mục đánh dấu **mở rộng (★)** trong slide là nội dung không bắt buộc
> (ví dụ: `useOptimistic`, refresh token, cacheLife tùy biến, Docker standalone).
