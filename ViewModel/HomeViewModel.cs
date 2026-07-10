using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WelcomeAppDotNet.Models;

namespace WelcomeAppDotNet.ViewModel
{
    public class HomeViewModel
    {
        public string Materia { get; set; } = string.Empty;
        public AlumnoModel Alumno { get; set; } = null!;
    }
}