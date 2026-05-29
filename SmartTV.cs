using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimuladorSmartTV
{
    public class SmartTV
    {

        private string _marca;
        private int _pulgadas;
        private bool _encendido;
        private int _canalActual;
        private int _volumen;
        private bool _esPremium;

        public SmartTV(string marca, int pulgadas, bool esPremium)
        {
            Marca = marca;
            Pulgadas = pulgadas;
            EsPremium = esPremium;

            Encendido = false;
            CanalActual = 1;
            Volumen = 0;
        }

        public string Marca
        {
            get { return _marca; }

            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _marca = value;
                }
                else
                {
                    _marca = "Generico";
                }
            }
        }

        public int Pulgadas
        {
            get { return _pulgadas; }

            set
            {
                _pulgadas = value;
            }
        }


        public bool Encendido
        {
            get { return _encendido; }

            set
            {
                _encendido = value;
            }

        }

        public int CanalActual
        {
            get { return _canalActual; }

            set
            {
                int canalMaximo;
                if (EsPremium)
                {
                    canalMaximo = 500;
                }
                else
                {
                    canalMaximo = 100;
                }

                if (value < 1)
                {
                    _canalActual = 1;
                }
                else if (value > canalMaximo)
                {
                    _canalActual = canalMaximo;
                }
                else
                {
                    _canalActual = value;

                }
            }
        }

        public int Volumen
        {
            get { return _volumen; }

            set
            {
                if (value < 0)
                {
                    _volumen = 0;
                }
                else if (value > 100)
                {
                    _volumen = 100;
                }
                else
                {
                    _volumen = value;
                }
            }
        }
        public bool EsPremium
        {
            get
            {
                return _esPremium;
            }

            set
            {
                _esPremium = value;
            }
        }

        public string CodigoConfig
        {
            get
            {
                String tipo;
                if (EsPremium)
                {
                    tipo = "PREM";
                }
                else
                {
                    tipo = "STD";
                }

                return $"{Marca}-{Pulgadas}-{tipo}";
            }
        }
        public string Power()
        {
            Encendido = !Encendido;

            if (!Encendido)
            {
                CanalActual = 1;
                Volumen = 0; 
                return "Televisor apagado.";
            }
            return "Televisor encendido.";
        }


        public string CambiarCanal()
        {
            return CambiarCanal(1); 
        }
        public string CambiarCanal(int numeroCanal)
        {
            if (!Encendido)
            {
                return "El televisor esta apagado";
            }
            int CanalMaximo;
            if (EsPremium)
            {
                CanalMaximo = 500;
            }
            else
            {
                CanalMaximo = 100;
            }
            if (numeroCanal == 1)
            {
                int nuevoCanal = CanalActual + 1;
                if (nuevoCanal > CanalMaximo)
                {
                    CanalActual = 1;
                }
                else
                {
                    CanalActual = nuevoCanal;
                }
            }
            else { CanalActual = numeroCanal;
            }

            return $"Canal cambiado a: {CanalActual}";
        }
        public string RegularVolumen(bool subir)
        {
            if (!Encendido)
            {
                return "El televisor esta apagado";
            }

            if (subir)
            {
                Volumen += 2;
            }else{
                Volumen -= 2;
            }

            return $"Volumen: {Volumen}";
        }
    }
}
