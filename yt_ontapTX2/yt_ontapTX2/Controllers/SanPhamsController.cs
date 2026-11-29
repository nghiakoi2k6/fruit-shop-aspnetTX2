using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using yt_ontapTX2.Models;

namespace yt_ontapTX2.Controllers
{
    public class SanPhamsController : Controller
    {
        private TraiCayContext db = new TraiCayContext();

        // GET: SanPhams
        public ActionResult Index(string searchString)
        {
            var sanPhams = db.SanPhams.Include(sp => sp.HangSanXuat).AsQueryable();
            if (!String.IsNullOrWhiteSpace(searchString))
            {
                decimal donGia;
                const NumberStyles numberStyles = NumberStyles.AllowLeadingWhite |
                    NumberStyles.AllowTrailingWhite | NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;
                var giaHopLe =
                    decimal.TryParse(searchString, numberStyles, CultureInfo.CurrentCulture, out donGia) ||
                    decimal.TryParse(searchString, numberStyles, CultureInfo.InvariantCulture, out donGia);

                if (giaHopLe && donGia >= 0)
                {
                    sanPhams = sanPhams.Where(sp => sp.DonGia >= donGia);
                }
                else
                {
                    ModelState.AddModelError("searchString", "Vui lòng nhập giá là số hợp lệ và không âm.");
                }
            }
            return View(sanPhams.ToList());
        }

        // GET: SanPhams/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SanPham sanPham = db.SanPhams.Find(id);
            if (sanPham == null)
            {
                return HttpNotFound();
            }
            return View(sanPham);
        }

        // GET: SanPhams/Create
        public ActionResult Create()
        {
            ViewBag.MaHang = new SelectList(db.HangSanXuats.OrderBy(h => h.TenHang), "MaHang", "TenHang");
            return View();
        }

        // POST: SanPhams/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "MaSP,TenSP,SoLuong,DonGia,HinhAnh,MaHang")] SanPham sanPham, HttpPostedFileBase file)
        {
            SetVietnameseInputError("MaSP", Request.Form["MaSP"],
                value => { int parsed; return int.TryParse(value, out parsed); },
                "Mã sản phẩm phải là số nguyên.");
            SetVietnameseInputError("SoLuong", Request.Form["SoLuong"],
                value => { int parsed; return int.TryParse(value, out parsed); },
                "Số lượng phải là số nguyên.");
            SetVietnameseInputError("DonGia", Request.Form["DonGia"], IsValidPriceInput,
                "Đơn giá phải là số hợp lệ.");
            SetVietnameseInputError("MaHang", Request.Form["MaHang"],
                value => { int parsed; return int.TryParse(value, out parsed); },
                "Vui lòng chọn hãng sản xuất hợp lệ.");

            if (db.SanPhams.Any(sp => sp.MaSP == sanPham.MaSP))
            {
                ModelState.AddModelError("MaSP", "Mã sản phẩm đã tồn tại.");
            }

            if (file == null || file.ContentLength == 0)
            {
                ModelState.AddModelError("HinhAnh", "Vui lòng chọn ảnh sản phẩm.");
            }
            else
            {
                var extension = System.IO.Path.GetExtension(file.FileName);
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp" };
                if (String.IsNullOrEmpty(extension) ||
                    !allowedExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase))
                {
                    ModelState.AddModelError("HinhAnh", "Ảnh phải có định dạng JPG, JPEG, PNG, GIF, BMP hoặc WEBP.");
                }
            }

            if (ModelState.IsValid)
            {
                var extension = System.IO.Path.GetExtension(file.FileName).ToLowerInvariant();
                var fileName = Guid.NewGuid().ToString("N") + extension;
                var imagePath = Server.MapPath("~/Content/images/" + fileName);

                try
                {
                    file.SaveAs(imagePath);
                }
                catch (System.IO.IOException)
                {
                    ModelState.AddModelError("", "Không thể lưu ảnh sản phẩm. Vui lòng thử lại.");
                    ViewBag.MaHang = new SelectList(db.HangSanXuats.OrderBy(h => h.TenHang), "MaHang", "TenHang", sanPham.MaHang);
                    return View(sanPham);
                }
                catch (UnauthorizedAccessException)
                {
                    ModelState.AddModelError("", "Ứng dụng không có quyền lưu ảnh sản phẩm.");
                    ViewBag.MaHang = new SelectList(db.HangSanXuats.OrderBy(h => h.TenHang), "MaHang", "TenHang", sanPham.MaHang);
                    return View(sanPham);
                }

                sanPham.HinhAnh = fileName;
                db.SanPhams.Add(sanPham);
                try
                {
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                catch (DbUpdateException)
                {
                    db.Entry(sanPham).State = EntityState.Detached;
                    try
                    {
                        System.IO.File.Delete(imagePath);
                    }
                    catch (System.IO.IOException)
                    {
                        ModelState.AddModelError("", "Không thể xóa ảnh đã tải lên sau khi lưu sản phẩm thất bại.");
                    }
                    catch (UnauthorizedAccessException)
                    {
                        ModelState.AddModelError("", "Ứng dụng không có quyền xóa ảnh đã tải lên sau khi lưu sản phẩm thất bại.");
                    }
                    ModelState.AddModelError("", "Không thể lưu sản phẩm vào cơ sở dữ liệu. Vui lòng kiểm tra dữ liệu và thử lại.");
                }
            }

            ViewBag.MaHang = new SelectList(db.HangSanXuats.OrderBy(h => h.TenHang), "MaHang", "TenHang", sanPham.MaHang);
            return View(sanPham);
        }

        private void SetVietnameseInputError(string field, string input, Func<string, bool> isValid, string errorMessage)
        {
            if (String.IsNullOrWhiteSpace(input) || isValid(input))
            {
                return;
            }

            var fieldState = ModelState[field];
            if (fieldState != null)
            {
                fieldState.Errors.Clear();
            }
            ModelState.AddModelError(field, errorMessage);
        }

        private static bool IsValidPriceInput(string input)
        {
            decimal value;
            const NumberStyles numberStyles = NumberStyles.AllowLeadingWhite |
                NumberStyles.AllowTrailingWhite | NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;
            return decimal.TryParse(input, numberStyles, CultureInfo.CurrentCulture, out value) ||
                decimal.TryParse(input, numberStyles, CultureInfo.InvariantCulture, out value);
        }

        // GET: SanPhams/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SanPham sanPham = db.SanPhams.Find(id);
            if (sanPham == null)
            {
                return HttpNotFound();
            }
            ViewBag.MaHang = new SelectList(db.HangSanXuats, "MaHang", "TenHang", sanPham.MaHang);
            return View(sanPham);
        }

        // POST: SanPhams/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "MaSP,TenSP,SoLuong,DonGia,HinhAnh,MaHang")] SanPham sanPham)
        {
            if (ModelState.IsValid)
            {
                db.Entry(sanPham).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.MaHang = new SelectList(db.HangSanXuats, "MaHang", "TenHang", sanPham.MaHang);
            return View(sanPham);
        }

        // GET: SanPhams/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SanPham sanPham = db.SanPhams.Include(sp => sp.HangSanXuat)
                .SingleOrDefault(sp => sp.MaSP == id);
            if (sanPham == null)
            {
                return HttpNotFound();
            }
            return View(sanPham);
        }

        // POST: SanPhams/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            SanPham sanPham = db.SanPhams.Find(id);
            if (sanPham == null)
            {
                return HttpNotFound();
            }

            db.SanPhams.Remove(sanPham);
            try
            {
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            catch (DbUpdateException)
            {
                ViewBag.DeleteError = "Không thể xóa sản phẩm. Vui lòng kiểm tra dữ liệu liên quan và thử lại.";
                return View(sanPham);
            }
        }

        public ActionResult ThongKeTheoHang()
        {
            var hangSanXuats = db.HangSanXuats
                .Include(h => h.SanPhams)
                .OrderBy(h => h.TenHang)
                .ToList();
            return View(hangSanXuats);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
