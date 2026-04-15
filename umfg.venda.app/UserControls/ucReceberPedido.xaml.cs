using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using umfg.venda.app.Interfaces;
using umfg.venda.app.Models;
using umfg.venda.app.ViewModels;

namespace umfg.venda.app.UserControls
{
    /// <summary>
    /// Interação lógica para ucReceberPedido.xaml
    /// </summary>
    public partial class ucReceberPedido : UserControl
    {
        private ucReceberPedido(IObserver observer, PedidoModel pedido)
        {
            InitializeComponent();
            DataContext = new ReceberPedidoViewModel(this, observer, pedido);
        }

        internal static void Exibir(IObserver observer, PedidoModel pedido)
        {
            (new ucReceberPedido(observer, pedido).DataContext as ReceberPedidoViewModel).Notify();
        }

        private void DatePicker_Loaded(object sender, RoutedEventArgs e)
        {
            var seletor = sender as DatePicker;

            if (seletor != null)
            {
                var campoTexto = (System.Windows.Controls.TextBox)
                    seletor.Template.FindName("PART_TextBox", seletor);

                if (campoTexto != null)
                {
                    campoTexto.Text = seletor.SelectedDate?.ToString("MM/yyyy");
                }
            }
        }

        private void DatePicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            var seletor = sender as DatePicker;

            if (seletor != null)
            {
                var campoTexto = (System.Windows.Controls.TextBox)
                    seletor.Template.FindName("PART_TextBox", seletor);

                if (campoTexto != null && seletor.SelectedDate != null)
                {
                    campoTexto.Text = seletor.SelectedDate.Value.ToString("MM/yyyy");
                }
            }
        }
    }
}
