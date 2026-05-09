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
    public partial class ucKichThuocQuan : UserControl
    {
        private List<int> kichThuocQuan = new List<int> { 36, 37, 38, 39, 40, 41, 42, 43,44,45 };
        private FlowLayoutPanel flowLayoutPanelKichThuoc;
      
        public ucKichThuocQuan()
        {
            InitializeComponent();
            flowLayoutPanelKichThuoc = new FlowLayoutPanel();
            flowLayoutPanelKichThuoc.Dock = DockStyle.Fill;
            this.Controls.Add(flowLayoutPanelKichThuoc);
    
            LoadKichThuoc();
        }
        private void LoadKichThuoc()
        {
            flowLayoutPanelKichThuoc.Controls.Clear();

            foreach (var size in kichThuocQuan)
            {
                Panel pnl = new Panel() { Width = 200, Height = 30, Margin = new Padding(3) };

                Label lbl = new Label()
                {
                    Text = size.ToString(),
                    Width = 40,
                    Location = new Point(5, 5),
                    TextAlign = ContentAlignment.MiddleLeft
                };

                TextBox txt = new TextBox()
                {
                    Name = "txt" + size.ToString(),  // Ví dụ txt28, txt29
                    Width = 50,
                    Location = new Point(50, 3)
                };

                pnl.Controls.Add(lbl);
                pnl.Controls.Add(txt);

                flowLayoutPanelKichThuoc.Controls.Add(pnl);
            }
        }

        // Lấy số lượng nhập cho từng kích thước quần
        public Dictionary<string, int> LaySoLuongKichThuoc()
        {
            Dictionary<string, int> result = new Dictionary<string, int>();

            foreach (var size in kichThuocQuan)
            {
                var txt = flowLayoutPanelKichThuoc.Controls.Cast<Panel>()
                    .SelectMany(p => p.Controls.OfType<TextBox>())
                    .FirstOrDefault(t => t.Name == "txt" + size.ToString());

                if (txt != null)
                {
                    int sl = 0;
                    int.TryParse(txt.Text, out sl);
                    result[size.ToString()] = sl;
                }
            }

            return result;
        }

    }
}

