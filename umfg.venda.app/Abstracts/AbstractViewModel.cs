using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using umfg.venda.app.Interfaces;

namespace umfg.venda.app.Abstracts
{
    internal abstract class AbstractViewModel : AbstractNotifyPropertyChange, ISubject
    {
        private readonly ICollection<IObserver> _inscritos = [];

        private string _cabecalho = string.Empty;

        public string Titulo
        {
            get => _cabecalho;
            set => SetField(ref _cabecalho, value);
        }

        public UserControl UserControl { get; protected set; }
        public IObserver MainWindow { get; protected set; }

        protected AbstractViewModel(string titulo)
        {
            Titulo = titulo;
        }

        public void Notify()
        {
            foreach (var observador in _inscritos)
            {
                observador.Update(this);
            }
        }

        public void Add(IObserver observer)
        {
            _inscritos.Add(observer);
        }

        public void Remove(IObserver observer)
        {
            _inscritos.Remove(observer);
        }
    }
}
