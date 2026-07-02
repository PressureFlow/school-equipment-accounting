using System.Windows;

namespace WpfApp2.Forms
{
    public partial class TechnicianCommentWindow : Window
    {
        public string Comment { get; private set; }

        public TechnicianCommentWindow()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtComment.Text))
            {
                MessageBox.Show("Введите комментарий техника.");
                return;
            }

            Comment = txtComment.Text.Trim();
            DialogResult = true;
            Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
