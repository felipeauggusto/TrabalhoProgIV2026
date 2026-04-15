using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using umfg.venda.app.Abstracts;
using umfg.venda.app.Commands;
using umfg.venda.app.Interfaces;
using umfg.venda.app.Models;

namespace umfg.venda.app.ViewModels
{
    public enum TipoCartao
    {
        NaoSelecionado, CartaoDebito, CartaoCredito
    };
    internal sealed class ReceberPedidoViewModel : AbstractViewModel
    {
        private PedidoModel _carrinho = new();
        private TipoCartao _formaPagamento = TipoCartao.NaoSelecionado;
        private string _numCartao = string.Empty;
        private long _codigoSeguranca = 0;
        private DateTime _vencimento = DateTime.Now;
        private string _titularCartao = string.Empty;

        public bool IsPedidoRecebido { get; set; } = false;

        public PedidoModel Pedido
        {
            get => _carrinho;
            set => SetField(ref _carrinho, value);
        }

        public TipoCartao CartaoSelecionado
        {
            get => _formaPagamento;
            set => SetField(ref _formaPagamento, value);
        }

        public string NumeroCartao
        {
            get => _numCartao;
            set => SetField(ref _numCartao, value);
        }

        public long CVV
        {
            get => _codigoSeguranca;
            set => SetField(ref _codigoSeguranca, value);
        }

        public DateTime DataValidade
        {
            get => _vencimento;
            set => SetField(ref _vencimento, value);
        }

        public string NomeCartao
        {
            get => _titularCartao;
            set => SetField(ref _titularCartao, value);
        }

        public ReceberPedidoViewModel(UserControl userControl, IObserver observer, PedidoModel pedido) 
            : base("Receber Pedido")
        {
            UserControl = userControl ?? throw new ArgumentNullException(nameof(userControl));
            MainWindow = observer ?? throw new ArgumentNullException(nameof(observer));
            Pedido = pedido ?? throw new ArgumentNullException(nameof(pedido));

            Add(observer);
        }

        public ReceberCompraCommand Finalizar { get; private set; } = new();
    }
}
