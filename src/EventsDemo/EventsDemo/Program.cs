namespace EventsDemo
{
    internal static class Program
    {
        /// <summary>Открывает три окна с одним контактом и ждёт закрытия последнего.</summary>
        [STAThread]
        private static void Main()
        {
            ApplicationConfiguration.Initialize();
            var contact = new Contact
            {
                FullName = "Some Name",
                PhoneNumber = "+7-999-112-23-12",
                Address = "ул. Чехова, 217"
            };

            using var context = new ApplicationContext();
            int openWindows = 3;
            var area = Screen.PrimaryScreen!.WorkingArea;
            for (int i = 0; i < 3; i++)
            {
                var form = new EventForm { Contact = contact, StartPosition = FormStartPosition.Manual };
                form.Location = new Point(
                    area.Left + Math.Min(i * (form.Width + 10), Math.Max(0, area.Width - form.Width)),
                    area.Top + (3 * (form.Width + 10) > area.Width ? i * 36 : 24));
                form.FormClosed += (_, _) =>
                {
                    openWindows--;
                    if (openWindows == 0)
                    {
                        context.ExitThread();
                    }
                };
                form.Show();
            }

            Application.Run(context);
        }
    }
}
