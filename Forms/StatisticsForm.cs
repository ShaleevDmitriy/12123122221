using WarehouseSystem.Controllers;
using WarehouseSystem.Models;

namespace WarehouseSystem.Forms
{
    /// <summary>Окно статистики: распределение товаров по категориям (отрисовка GDI+).</summary>
    public class StatisticsForm : Form
    {
        private readonly ProductController _productController;

        public StatisticsForm(ProductController productController)
        {
            _productController = productController;
            Text = "Статистика по категориям";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(640, 460);
            Font = new Font("Segoe UI", 9f);
            DoubleBuffered = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            var groups = _productController.Products
                .GroupBy(p => p.Category)
                .Select(grp => new { Category = grp.Key, Count = grp.Sum(p => p.AvailableQuantity) })
                .Where(x => x.Count > 0)
                .ToList();

            using var titleFont = new Font("Segoe UI", 13f, FontStyle.Bold);
            g.DrawString("Доступное количество товаров по категориям", titleFont, Brushes.Black, 20, 15);

            if (groups.Count == 0)
            {
                g.DrawString("Нет данных для отображения.", Font, Brushes.Gray, 20, 60);
                return;
            }

            int max = groups.Max(x => x.Count);
            int top = 70;
            int barHeight = 30;
            int gap = 14;
            int labelWidth = 130;
            int chartWidth = ClientSize.Width - labelWidth - 80;
            Color[] palette = { Color.SteelBlue, Color.SeaGreen, Color.IndianRed, Color.Goldenrod, Color.MediumPurple, Color.Teal, Color.SlateGray };

            for (int i = 0; i < groups.Count; i++)
            {
                var item = groups[i];
                int y = top + i * (barHeight + gap);
                int barWidth = max == 0 ? 0 : (int)((double)item.Count / max * chartWidth);

                using var brush = new SolidBrush(palette[i % palette.Length]);
                g.DrawString(item.Category.ToString(), Font, Brushes.Black, 20, y + 6);
                g.FillRectangle(brush, labelWidth, y, Math.Max(barWidth, 2), barHeight);
                g.DrawString(item.Count.ToString(), Font, Brushes.Black, labelWidth + barWidth + 8, y + 6);
            }
        }
    }
}
