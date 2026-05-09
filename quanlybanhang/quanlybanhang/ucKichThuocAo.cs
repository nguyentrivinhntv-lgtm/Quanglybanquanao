using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace quanlybanhang
{
    public partial class ucKichThuocAo : UserControl
    {
        private List<string> kichThuocAo = new List<string> { "S", "M", "L", "XL", "XXL", "XXXL" };
        private FlowLayoutPanel flowLayoutPanelKichThuoc;
   
        public ucKichThuocAo()
        {
            InitializeComponent();
            flowLayoutPanelKichThuoc = new FlowLayoutPanel();
            flowLayoutPanelKichThuoc.Dock = DockStyle.Fill;
            flowLayoutPanelKichThuoc.AutoScroll = true;
            flowLayoutPanelKichThuoc.WrapContents = true;
            flowLayoutPanelKichThuoc.FlowDirection = FlowDirection.TopDown;

            this.Controls.Add(flowLayoutPanelKichThuoc);

            LoadKichThuoc();

        }
        private void LoadKichThuoc()
        {
            flowLayoutPanelKichThuoc.Controls.Clear();

            foreach (var size in kichThuocAo)
            {
                Panel pnl = new Panel() { Width = 200, Height = 30, Margin = new Padding(3) };

                Label lbl = new Label()
                {
                    Text = size,
                    Width = 40,
                    Location = new Point(5, 5),
                    TextAlign = ContentAlignment.MiddleLeft
                };

                TextBox txt = new TextBox()
                {
                    Name = "txt" + size, // Ví dụ txtL, txtXL
                    Width = 50,
                    Location = new Point(50, 3)
                };

                pnl.Controls.Add(lbl);
                pnl.Controls.Add(txt);

                flowLayoutPanelKichThuoc.Controls.Add(pnl);
            }
        }

        // Hàm lấy số lượng kích thước (size, số lượng)
        public Dictionary<string, int> LaySoLuongKichThuoc()
        {
            Dictionary<string, int> result = new Dictionary<string, int>();

            foreach (var size in kichThuocAo)
            {
                var txt = flowLayoutPanelKichThuoc.Controls.Cast<Panel>()
                    .SelectMany(p => p.Controls.OfType<TextBox>())
                    .FirstOrDefault(t => t.Name == "txt" + size);

                if (txt != null)
                {
                    int sl = 0;
                    int.TryParse(txt.Text, out sl);
                    result[size] = sl;
                }
            }

            return result;
        }
    }
}

