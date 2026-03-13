using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public class Cliente
    {
        public static ML.Result GetAll()
        {
            ML.Result result = new ML.Result();
            try
            {
                using (DL.ApiClientesEntities1 context = new DL.ApiClientesEntities1())
                {
                    var listaCliente = context.ClienteGetAll().ToList();
                    if (listaCliente.Count > 0)
                    {
                        result.Objects = new List<object>();
                        foreach (var clienteDB in listaCliente)
                        {
                            ML.Cliente cliente = new ML.Cliente();
                            cliente.IdCliente = clienteDB.IdCliente;
                            cliente.Nombre = clienteDB.Nombre;
                            cliente.Email = clienteDB.Email;
                            cliente.Telefono = clienteDB.Telefono;
                            cliente.Ciudad = clienteDB.Ciudad;

                            result.Objects.Add(cliente);
                        }
                        result.Correct = true;
                    }
                    else
                    {
                        result.ErrorMessage = "No se encontro ningun cliente";
                        result.Correct = false;
                    }
                }
            }
            catch (Exception e)
            {
                result.Correct = false;
                result.ErrorMessage = e.Message;
            }
            return result;
        }
        public static ML.Result GetById(int idCliente)
        {
            ML.Result result = new ML.Result();
            try
            {
                using (DL.ApiClientesEntities1 context = new DL.ApiClientesEntities1())
                {
                    var Cliente = context.ClienteGetDyId(idCliente).SingleOrDefault();
                    if (Cliente != null)
                    {

                        ML.Cliente cliente = new ML.Cliente();
                        cliente.IdCliente = Cliente.IdCliente;
                        cliente.Nombre = Cliente.Nombre;
                        cliente.Email = Cliente.Email;
                        cliente.Telefono = Cliente.Telefono;
                        cliente.Ciudad = Cliente.Ciudad;

                        result.Object = cliente;
                        result.Correct = true;
                    }
                    else
                    {
                        result.ErrorMessage = "No se encontro ningun cliente";
                        result.Correct = false;
                    }
                }
            }
            catch (Exception e)
            {
                result.Correct = false;
                result.ErrorMessage = e.Message;
            }
            return result;
        }
        public static ML.Result Update(ML.Cliente cliente)
        {
            ML.Result result = new ML.Result();
            try
            {
                using (DL.ApiClientesEntities1 context = new DL.ApiClientesEntities1())
                {
                    int filasAfectadas = context.ClienteUpdate(cliente.IdCliente, cliente.Nombre, cliente.Email, cliente.Telefono, cliente.Ciudad);
                    if (filasAfectadas > 0)
                    {
                        result.Correct = true;
                    }
                    else
                    {
                        result.ErrorMessage = "No se encontro ningun cliente";
                        result.Correct = false;
                    }
                }
            }
            catch (Exception e)
            {
                result.Correct = false;
                result.ErrorMessage = e.Message;
            }
            return result;
        }
        public static ML.Result Delete(int IdCliente)
        {
            ML.Result result = new ML.Result();
            try
            {
                using (DL.ApiClientesEntities1 context = new DL.ApiClientesEntities1())
                {
                    int filasAfectadas = context.ClienteDelete(IdCliente);
                    if (filasAfectadas > 0)
                    {
                        result.Correct = true;
                    }
                    else
                    {
                        result.ErrorMessage = "No se encontro ningun cliente";
                        result.Correct = false;
                    }
                }
            }
            catch (Exception e)
            {
                result.Correct = false;
                result.ErrorMessage = e.Message;
            }
            return result;
        }
        public static ML.Result Add(ML.Cliente cliente)
        {
            ML.Result result = new ML.Result();
            try
            {
                using (DL.ApiClientesEntities1 context = new DL.ApiClientesEntities1())
                {
                    int filasAfectadas = context.ClienteADD( cliente.Nombre, cliente.Email, cliente.Telefono, cliente.Ciudad);
                    if (filasAfectadas > 0)
                    {
                        result.Correct = true;
                    }
                    else
                    {
                        result.ErrorMessage = "No se encontro ningun cliente";
                        result.Correct = false;
                    }
                }
            }
            catch (Exception e)
            {
                result.Correct = false;
                result.ErrorMessage = e.Message;
            }
            return result;
        }
    }
}
