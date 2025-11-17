using PagedList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication1.Models.ViewModel
{
    public class CategoryProductVM
    {
        // Lưu ID danh mục mà người dùng đang xem
        public int CategoryID { get; set; }

        // Lưu tên danh mục để hiển thị trên View
        public string CategoryName { get; set; }

        // Từ khóa tìm kiếm (Search box)
        public string SearchTerm { get; set; }

        // Danh sách sản phẩm sau khi đã lọc + phân trang   
        public IPagedList<Product> Products { get; set; }
    }
}