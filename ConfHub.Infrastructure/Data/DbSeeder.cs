using ConfHub.Domain.Constants;
using ConfHub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ConfHub.Infrastructure;

/// <summary>
/// [THÀNH VIÊN 1 - TEAM LEAD] Khởi tạo dữ liệu mẫu (Data Seeding) khi ứng dụng chạy lần đầu (Chương 4.1.16).
/// </summary>
public static class DbSeeder
{
    /// <summary>Mật khẩu mặc định cho các tài khoản mẫu trong README.md.</summary>
    public const string DefaultDemoPassword = "Password123";

    /// <summary>
    /// Tự động chạy Migration và tạo dữ liệu mẫu (Idempotent - chạy nhiều lần không nhân đôi dữ liệu).
    /// </summary>
    public static async Task SeedAsync(IServiceProvider services, CancellationToken ct = default)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ConfHubDbContext>();

        if (db.Database.IsRelational())
        {
            await db.Database.MigrateAsync(ct);
        }
        else
        {
            await db.Database.EnsureCreatedAsync(ct);
        }

        // TODO [Thành viên 1 - Team Lead (feature/m1-lead-core-devops)]:
        // 1. Seed 3 vai trò (Roles.Chair, Roles.Author, Roles.Reviewer) vào RoleManager<AppRole>.
        // 2. Seed các tài khoản mẫu ở các đơn vị công tác (Affiliation) khác nhau để demo quy tắc Xung đột lợi ích ĐT19:
        //    - chair@confhub.local (Role: Chair, Affiliation: "Dong Thap University", Claim: permission = review.assign)
        //    - author@dthu.edu.vn (Role: Author, Affiliation: "Dong Thap University")
        //    - reviewer1@ctu.edu.vn (Role: Reviewer, Affiliation: "Can Tho University" -> Hợp lệ chấm bài ĐH Đồng Tháp)
        //    - reviewer2@hcmut.edu.vn (Role: Reviewer, Affiliation: "HCMUT - VNU" -> Hợp lệ chấm bài ĐH Đồng Tháp)
        //    - reviewer.dthu@dthu.edu.vn (Role: Reviewer, Affiliation: "Dong Thap University" -> Trùng đơn vị để demo lỗi 400!)
        // 3. Seed 2 Hội nghị (Conference) và 2 Bài báo mẫu (Paper) nếu bảng Conferences đang trống.
    }
}
