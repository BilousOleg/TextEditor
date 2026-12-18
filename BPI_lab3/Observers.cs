using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace BPI_lab3
{
    public interface INotificationObserver
    {
        void Update(string text);
    }

    public class RealNumberObserver : INotificationObserver
    {
        public void Update(string text)
        {
            string pattern = @"(?<![\w.,])[-+]?\d+(?:[.,]\d+)?(?![\w.,])";

            MatchCollection matches = Regex.Matches(text, pattern);

            foreach (Match match in matches)
            {
                MessageBox.Show(
                    $"Real number detected: {match.Value}",
                    "Number found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }
    }

    public class TextEditorSubject
    {
        private List<INotificationObserver> observers = new List<INotificationObserver>();

        public void Subscribe(INotificationObserver observer)
        {
            observers.Add(observer);
        }

        public void Unsubscribe(INotificationObserver observer)
        {
            observers.Remove(observer);
        }

        public void Notify(string text)
        {
            foreach (INotificationObserver observer in observers)
            {
                observer.Update(text);
            }
        }
    }
}
