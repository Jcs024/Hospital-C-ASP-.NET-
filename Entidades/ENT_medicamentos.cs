using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class ENT_medicamentos
    {
        int idMedicamento;
        string nombre;
        string stock;
        float precio;
        string estado;

        public ENT_medicamentos()
        {
            idMedicamento = -1;
            nombre = "";
            stock = "";
            precio = -1;
            estado = "";
        }

        public void setIdMedicamento(int idMedicamento) {  this.idMedicamento = idMedicamento; }
        public void setNombre(string nombre) {  this.nombre = nombre;  }
        public void setStock(string stock) {  this.stock = stock;  }
        public void setPrecio(float precio) {  this.precio = precio;  }
        public void setEstado(string estado) { this.estado = estado; }
        public int getIdMedicamento() {  return idMedicamento;  }
        public string getNombre() {  return nombre;  }
        public string getStock()  {  return stock;  }
        public float getPrecio()  {  return precio;  }
        public string getEstado()  {  return estado;  }
    }
}
