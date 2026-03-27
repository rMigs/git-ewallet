using Microsoft.VisualBasic.ApplicationServices;

namespace EWallet
{
    public partial class EWallet : Form
    {
        public int OnLogoutRequested { get; private set; }

        public EWallet()
        {
            InitializeComponent();
            LoadLogin();
        }

        private void LoadLogin()
        {
            this.Controls.Clear();

            LoginControl loginView = new LoginControl();
            loginView.Dock = DockStyle.Fill;
            loginView.RegistrationRequested += OnRegistrationRequested;
            loginView.ProfileRequested += OnProfileRequested;
            this.Controls.Add(loginView);

        }

        private void OnProfileRequested(object? sender, Users user)
        {
            this.Controls.Clear();
            ProfileControl profileView = new ProfileControl(user);
            profileView.Dock = DockStyle.Fill;
            profileView.LoginRequested += OnLoginRequested;
            this.Controls.Add(profileView);
            this.ClientSize = new Size(profileView.Width, profileView.Height);
        }

        private void LoadRegistration()
        {
            this.Controls.Clear();
            RegistrationControl registrationView = new RegistrationControl();
            registrationView.Dock = DockStyle.Fill;
            registrationView.LoginRequested += OnLoginRequested;
            this.Controls.Add(registrationView);
        }

        private void OnLoginRequested(object? sender, EventArgs e)
        {
            LoadLogin();
        }

        private void OnRegistrationRequested(object? sender, EventArgs e)
        {
            LoadRegistration();
        }

        private void EWallet_Load(object sender, EventArgs e)
        {

        }
    }
}
