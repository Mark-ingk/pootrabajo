using System;
using System.Collections.Generic;
using System.Text;

using capaDatos; // Para acceder a CD_Usuarios
using capaEntidad; // Para acceder a Usuario
// using capaNegocio; // Redundante dentro del mismo namespace


namespace capaNegocio
{
    public class CN_Usuario
    {
        private CD_Usuarios cdUsuario = new CD_Usuarios();

        public List<Usuario> Listar()
        {
            return cdUsuario.Listar();
        }
    }
}
