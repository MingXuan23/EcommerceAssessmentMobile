using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceAssessment.Helpers
{
    public class AlertHelper
    {
        public static void Alert(string title, string message)
        {
            Shell.Current.DisplayAlert(title, message, "Ok");
        }
        public static async Task<string> Actions(string title, string message)
        {
           var res = await Shell.Current.DisplayActionSheet(title, "Cancel", null, null, message);
            return res;
        }
        public static async Task<bool> ConfirmAlert(string title, string message)
        {
            var res = await Shell.Current.DisplayAlert(title, message, "Ok","Cancel");
            return res;
        }


    }
}
