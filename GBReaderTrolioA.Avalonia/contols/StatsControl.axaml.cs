using Avalonia.Controls;

namespace GBReaderTrolioA.Avalonia.contols
{
    public partial class StatsControl : UserControl
    {
        public StatsControl()
        {
            InitializeComponent();
        }


        public void SetValue(string title, string isbn, string page, string firstDate, string lastDate)
        {
            this.title.Text = title;
            this.isbn.Text = isbn;
            this.page.Text = page;
            this.firstRead.Text = firstDate;
            this.lastRead.Text = lastDate;
        }
    }
}
