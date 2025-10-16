using System;

namespace FormSize
{
    class MainApp:Form
    {
        static void Main(string[] args)
        {
            MainApp form = new MainApp();
            form.Width = 300;
            form.Height = 200;

            // 이벤트 등록 (물론 이벤트 처리 메서드도)
            form.MouseDown += new MouseEventHandler(form_MouseDown);

            Application.Run(form);
        }

        static void form_MouseDown(object sender, MouseEventArgs e)
        {
            Form form = (Form)sender;
            int oldWidth = form.Width;
            int oldHeight = form.Height;

            if (e.Button == MouseButtons.Left)
            {
                if (oldWidth < oldHeight) // 가로가 세로보다 작으면
                {
                    form.Width = oldHeight;
                    form.Height = oldWidth;
                }
            }
            else if (e.Button == MouseButtons.Right)
            {
                if (oldHeight < oldWidth) // 가로가 세로보다 크면
                {
                    form.Width = oldHeight;
                    form.Height = oldWidth;
                }
            }

            Console.WriteLine("윈도우의 크기가 변경되었습니다.");
            Console.WriteLine($"Width: {form.Width}, Height: {form.Height}");
        }
    }
}
