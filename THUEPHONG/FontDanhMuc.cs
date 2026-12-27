
using System;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraBars;

namespace THUEPHONG
{
    public static class FontDanhMuc
    {
        private static readonly Font FontTieuDe =
            new Font("Times New Roman", 12F, FontStyle.Bold);

        // Tạo font mới, giữ kiểu đậm/nghiêng nếu có
        private static Font TaoFont(Font fontCu)
        {
            FontStyle kieu = fontCu == null
                ? FontStyle.Regular
                : fontCu.Style;

            return new Font("Times New Roman", 12F, kieu);
        }

        // Hàm gọi từ các Form
        public static void ApDung(Control form)
        {
            if (form == null) return;

            DuyetControl(form);
        }

        private static void DuyetControl(Control control)
        {
            // 1. Đổi font control hiện tại
            control.Font = TaoFont(control.Font);

            // 2. DevExpress LabelControl
            if (control is LabelControl)
            {
                LabelControl lbl = (LabelControl)control;

                lbl.Appearance.Font = TaoFont(lbl.Appearance.Font);
                lbl.Appearance.Options.UseFont = true;
            }

            // 3. DevExpress SimpleButton
            if (control is SimpleButton)
            {
                SimpleButton btn = (SimpleButton)control;

                btn.Appearance.Font = TaoFont(btn.Appearance.Font);
                btn.Appearance.Options.UseFont = true;
            }

            // 4. DevExpress GroupControl
            if (control is GroupControl)
            {
                GroupControl group = (GroupControl)control;

                group.AppearanceCaption.Font = FontTieuDe;
                group.AppearanceCaption.Options.UseFont = true;
            }

            // 5. DevExpress GridControl
            if (control is GridControl)
            {
                GridControl grid = (GridControl)control;

                foreach (var view in grid.ViewCollection)
                {
                    GridView gv = view as GridView;

                    if (gv == null) continue;

                    // Nội dung các dòng
                    gv.Appearance.Row.Font =
                        TaoFont(gv.Appearance.Row.Font);
                    gv.Appearance.Row.Options.UseFont = true;

                    // Tiêu đề cột
                    gv.Appearance.HeaderPanel.Font = FontTieuDe;
                    gv.Appearance.HeaderPanel.Options.UseFont = true;

                    // Dòng được chọn
                    gv.Appearance.FocusedRow.Font =
                        TaoFont(gv.Appearance.FocusedRow.Font);
                    gv.Appearance.FocusedRow.Options.UseFont = true;

                    // Dòng nhóm
                    gv.Appearance.GroupRow.Font =
                        TaoFont(gv.Appearance.GroupRow.Font);
                    gv.Appearance.GroupRow.Options.UseFont = true;

                    // Chân bảng
                    gv.Appearance.FooterPanel.Font =
                        TaoFont(gv.Appearance.FooterPanel.Font);
                    gv.Appearance.FooterPanel.Options.UseFont = true;

                    // Định dạng riêng từng cột
                    foreach (GridColumn col in gv.Columns)
                    {
                        col.AppearanceHeader.Font = FontTieuDe;
                        col.AppearanceHeader.Options.UseFont = true;

                        col.AppearanceCell.Font =
                            TaoFont(col.AppearanceCell.Font);
                        col.AppearanceCell.Options.UseFont = true;
                    }

                    // Tăng chiều cao hàng
                    gv.RowHeight = Math.Max(gv.RowHeight, 30);

                    gv.ColumnPanelRowHeight =
                        Math.Max(gv.ColumnPanelRowHeight, 34);
                }
            }

            // 6. Thanh công cụ ToolStrip
            if (control is ToolStrip)
            {
                ToolStrip tool = (ToolStrip)control;

                DoiFontToolStrip(tool.Items);
            }

            // 7. Duyệt tiếp các control nằm bên trong
            foreach (Control con in control.Controls)
            {
                DuyetControl(con);
            }
        }

        private static void DoiFontToolStrip(
            ToolStripItemCollection danhSach)
        {
            foreach (ToolStripItem item in danhSach)
            {
                item.Font = TaoFont(item.Font);

                // Xử lý cả menu xổ xuống
                ToolStripDropDownItem menu =
                    item as ToolStripDropDownItem;

                if (menu != null)
                {
                    DoiFontToolStrip(menu.DropDownItems);
                }
            }
        }

        // Dành riêng cho Form dùng DevExpress BarManager
        public static void ApDungBarManager(BarManager bar)
        {
            if (bar == null) return;

            foreach (BarItem item in bar.Items)
            {
                item.ItemAppearance.Normal.Font =
                    FontTieuDe;

                item.ItemAppearance.Normal.Options.UseFont =
                    true;

                item.ItemInMenuAppearance.Normal.Font =
                    FontTieuDe;

                item.ItemInMenuAppearance.Normal.Options.UseFont =
                    true;
            }
        }
    }
}
