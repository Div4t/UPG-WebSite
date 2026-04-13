using Microsoft.EntityFrameworkCore;
using UPG.Models;

namespace UPG.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Usuario>      Usuarios      { get; set; }
        public DbSet<Materia>      Materias      { get; set; }
        public DbSet<Inscripcion>  Inscripciones { get; set; }
        public DbSet<HorarioClase> Horarios      { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ── Usuarios ──────────────────────────────────────────────────────
            modelBuilder.Entity<Usuario>().HasData(
                new Usuario { Id = 1,  Nombre = "Administrador",           Email = "admin@upg.edu.mx",             Password = "240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9", Rol = "Admin" },
                new Usuario { Id = 2,  Nombre = "Juan Pérez López",        Email = "alumno@upg.edu.mx",            Password = "c1042ecc51482cef39f2e89e1273a35074db7f873f1ac6050efd546a9bceefc0",  Rol = "Alumno" },
                new Usuario { Id = 3,  Nombre = "Dra. María González",     Email = "maestro@upg.edu.mx",           Password = "f3741ea13474119a2ab952002aa8e310aef68bde0b8fe061bc41e106ab22710e",  Rol = "Docente" },
                new Usuario { Id = 4,  Nombre = "Carlos Ramírez",          Email = "administrativo@upg.edu.mx",    Password = "6411e8dd2ad2c7d5dcf81ca37e84f2bedc926fd94cf9c95602efd7476a564148",  Rol = "Administrativo" },
                // 10 nuevos alumnos con contraseñas individuales
                new Usuario { Id = 5,  Nombre = "Ana García Martínez",     Email = "ana.garcia@upg.edu.mx",         Password = "b79438f1513e08c676d10a36eb8a6684fcc6bf910443da868f5fa816d6dda56b", Rol = "Alumno" }, // Ana@2026
                new Usuario { Id = 6,  Nombre = "Luis Hernández Torres",   Email = "luis.hernandez@upg.edu.mx",     Password = "b4805777192dc9396590b9fe0998eb06f8cd27519d3ad715e08cc21de4918e2f", Rol = "Alumno" }, // Luis@2026
                new Usuario { Id = 7,  Nombre = "María Rodríguez López",   Email = "maria.rodriguez@upg.edu.mx",    Password = "379c8039ba4f94f12dc85409da4693f125d542560ab63a0c1e752d81dae0f5e1", Rol = "Alumno" }, // Maria@2026
                new Usuario { Id = 8,  Nombre = "Carlos Martínez Sánchez", Email = "carlos.martinez@upg.edu.mx",    Password = "30aa739086640549bab4127f37ee6c0eee414f3891e217b1122dc818aedd1940", Rol = "Alumno" }, // Carlos@2026
                new Usuario { Id = 9,  Nombre = "Sofía López Ramírez",     Email = "sofia.lopez@upg.edu.mx",        Password = "fdef3c34eb6cb59aea538860cb99de05a244e9b89ec30590b92ad685de8be99a", Rol = "Alumno" }, // Sofia@2026
                new Usuario { Id = 10, Nombre = "Diego Pérez González",    Email = "diego.perez@upg.edu.mx",        Password = "f33245cc058ec7c734db30da920e149436bf07052e68c9df87c85878696eeffa", Rol = "Alumno" }, // Diego@2026
                new Usuario { Id = 11, Nombre = "Valentina Torres Cruz",   Email = "valentina.torres@upg.edu.mx",   Password = "486f5b465e7cc640ffe96a97587823ed2e6c5b7ba5858f591488f0508bbb1155", Rol = "Alumno" }, // Valentina@2026
                new Usuario { Id = 12, Nombre = "Miguel Sánchez Flores",   Email = "miguel.sanchez@upg.edu.mx",     Password = "332a43ce6a7c784a53c21fa5f74be61959af9310aafabc13c92eb989716b2b49", Rol = "Alumno" }, // Miguel@2026
                new Usuario { Id = 13, Nombre = "Isabella Ramírez Vega",   Email = "isabella.ramirez@upg.edu.mx",   Password = "9c639aed67c4da2cec8f84dc9f350df23ec047ac34af1709dd0334ddd57c80bb", Rol = "Alumno" }, // Isabella@2026
                new Usuario { Id = 14, Nombre = "Sebastián González Luna", Email = "sebastian.gonzalez@upg.edu.mx", Password = "a3b4b818cfb2a85fcf5f80046ee45e312e3da010fe921cdfdaa70e8fcb5331d6", Rol = "Alumno" },  // Sebastian@2026
                // 10 docentes asignados al horario
                new Usuario { Id = 15, Nombre = "Dr. Roberto Sánchez",      Email = "roberto.sanchez@upg.edu.mx",   Password = "8b1749c521a76559c5531b27fdfce197b26c24560e57bb41c7d02bb52cb4f5f0", Rol = "Docente" }, // Roberto@2026
                new Usuario { Id = 16, Nombre = "Ing. Laura Vega",           Email = "laura.vega@upg.edu.mx",        Password = "467667adcc1c49c56c81b22e074ff229097181724c44092f323461f698f108e6", Rol = "Docente" }, // Laura@2026
                new Usuario { Id = 17, Nombre = "Mtra. Ana Torres",          Email = "ana.torres@upg.edu.mx",        Password = "b79438f1513e08c676d10a36eb8a6684fcc6bf910443da868f5fa816d6dda56b", Rol = "Docente" }, // Ana@2026
                new Usuario { Id = 18, Nombre = "Dr. Miguel Ríos",           Email = "miguel.rios@upg.edu.mx",       Password = "332a43ce6a7c784a53c21fa5f74be61959af9310aafabc13c92eb989716b2b49", Rol = "Docente" }, // Miguel@2026
                new Usuario { Id = 19, Nombre = "Mtra. Patricia Luna",       Email = "patricia.luna@upg.edu.mx",     Password = "d96095aeab74305cc768dc2e6151a116de1e377ed1cdf59d576d018ffd68e42a", Rol = "Docente" }, // Patricia@2026
                new Usuario { Id = 20, Nombre = "Lic. Jorge Morales",        Email = "jorge.morales@upg.edu.mx",     Password = "fec749271dc8d0d064133b7cdd55a730a103427c17231b7b19989bf6ba55d5b3", Rol = "Docente" }, // Jorge@2026
                new Usuario { Id = 21, Nombre = "Dra. Carmen Flores",        Email = "carmen.flores@upg.edu.mx",     Password = "665bb3e7ba39d306a51b20cfa2272b147e7b3d96774c585e0a34a74d1cf34528", Rol = "Docente" }, // Carmen@2026
                new Usuario { Id = 22, Nombre = "Dr. Pedro Jiménez",         Email = "pedro.jimenez@upg.edu.mx",     Password = "bbd6d28393de6d242035a64bafb860932ecd5be365efe5fa6c032ce966128ec1", Rol = "Docente" }, // Pedro@2026
                new Usuario { Id = 23, Nombre = "Mtra. Rosa Mendoza",        Email = "rosa.mendoza@upg.edu.mx",      Password = "030eca288c02d9c53055325310a0be1462fc73db3f8fdd25480721dce8d76c3a", Rol = "Docente" }, // Rosa@2026
                new Usuario { Id = 24, Nombre = "Ing. Francisco Guerrero",   Email = "francisco.guerrero@upg.edu.mx",Password = "7be9ceef16a521c6a0e4382603fa2a0a4eecf6aa3b70e73d7d4291b3a2c79e60", Rol = "Docente" }  // Francisco@2026
            );

            // ── Materias ──────────────────────────────────────────────────────
            modelBuilder.Entity<Materia>().HasData(
                new Materia { Id = 1,  Clave = "MAT101", Nombre = "Cálculo Diferencial",            Area = "Ciencias Básicas", Creditos = 8, HorasSemanales = 5, Semestre = "1° Semestre", Descripcion = "Límites, derivadas y sus aplicaciones." },
                new Materia { Id = 2,  Clave = "MAT102", Nombre = "Cálculo Integral",               Area = "Ciencias Básicas", Creditos = 8, HorasSemanales = 5, Semestre = "2° Semestre", Descripcion = "Integración y sus aplicaciones." },
                new Materia { Id = 3,  Clave = "MAT103", Nombre = "Álgebra Lineal",                 Area = "Ciencias Básicas", Creditos = 7, HorasSemanales = 4, Semestre = "1° Semestre", Descripcion = "Vectores, matrices y transformaciones lineales." },
                new Materia { Id = 4,  Clave = "MAT104", Nombre = "Estadística y Probabilidad",     Area = "Ciencias Básicas", Creditos = 7, HorasSemanales = 4, Semestre = "3° Semestre", Descripcion = "Análisis de datos, distribuciones y probabilidad." },
                new Materia { Id = 5,  Clave = "FIS101", Nombre = "Física I",                       Area = "Ciencias Básicas", Creditos = 8, HorasSemanales = 5, Semestre = "1° Semestre", Descripcion = "Mecánica clásica: cinemática y dinámica." },
                new Materia { Id = 6,  Clave = "FIS102", Nombre = "Física II",                      Area = "Ciencias Básicas", Creditos = 8, HorasSemanales = 5, Semestre = "2° Semestre", Descripcion = "Electromagnetismo, óptica y termodinámica." },
                new Materia { Id = 7,  Clave = "QUI101", Nombre = "Química General",                Area = "Ciencias Básicas", Creditos = 6, HorasSemanales = 4, Semestre = "1° Semestre", Descripcion = "Estructura atómica, enlaces y reacciones químicas." },
                new Materia { Id = 8,  Clave = "INF101", Nombre = "Fundamentos de Programación",    Area = "Ingeniería",       Creditos = 8, HorasSemanales = 5, Semestre = "1° Semestre", Descripcion = "Lógica de programación, algoritmos y pseudocódigo." },
                new Materia { Id = 9,  Clave = "INF102", Nombre = "Programación Orientada a Objetos", Area = "Ingeniería",    Creditos = 8, HorasSemanales = 5, Semestre = "2° Semestre", Descripcion = "Clases, herencia, polimorfismo y encapsulamiento." },
                new Materia { Id = 10, Clave = "INF103", Nombre = "Estructura de Datos",            Area = "Ingeniería",       Creditos = 7, HorasSemanales = 4, Semestre = "3° Semestre", Descripcion = "Listas, pilas, colas, árboles y grafos." },
                new Materia { Id = 11, Clave = "ADM101", Nombre = "Administración y Gestión",       Area = "Humanidades",      Creditos = 5, HorasSemanales = 3, Semestre = "2° Semestre", Descripcion = "Fundamentos de administración de organizaciones." },
                new Materia { Id = 12, Clave = "COM101", Nombre = "Comunicación Oral y Escrita",    Area = "Humanidades",      Creditos = 5, HorasSemanales = 3, Semestre = "1° Semestre", Descripcion = "Habilidades de expresión oral, escrita y lectura crítica." },
                new Materia { Id = 13, Clave = "ING101", Nombre = "Inglés I",                       Area = "Idiomas",          Creditos = 4, HorasSemanales = 3, Semestre = "1° Semestre", Descripcion = "Inglés básico: gramática, vocabulario y conversación." },
                new Materia { Id = 14, Clave = "ING102", Nombre = "Inglés II",                      Area = "Idiomas",          Creditos = 4, HorasSemanales = 3, Semestre = "2° Semestre", Descripcion = "Inglés intermedio aplicado a ciencias y tecnología." },
                new Materia { Id = 15, Clave = "ETI101", Nombre = "Ética Profesional",              Area = "Humanidades",      Creditos = 4, HorasSemanales = 3, Semestre = "4° Semestre", Descripcion = "Valores, deontología y ética en el ejercicio profesional." }
            );

            // ── Inscripciones y calificaciones ───────────────────────────────
            modelBuilder.Entity<Inscripcion>().HasData(
                // Juan Pérez López (Id=2)
                new Inscripcion { Id = 1,  UsuarioId = 2,  MateriaId = 1,  Calificacion1 = 8.5m,  Calificacion2 = 9.0m,  CalificacionFinal = 8.8m  },
                new Inscripcion { Id = 2,  UsuarioId = 2,  MateriaId = 3,  Calificacion1 = 9.0m,  Calificacion2 = 9.5m,  CalificacionFinal = 9.3m  },
                new Inscripcion { Id = 3,  UsuarioId = 2,  MateriaId = 5,  Calificacion1 = 7.5m,  Calificacion2 = 8.0m,  CalificacionFinal = 7.8m  },
                new Inscripcion { Id = 4,  UsuarioId = 2,  MateriaId = 7,  Calificacion1 = 6.5m,  Calificacion2 = 7.5m,  CalificacionFinal = 7.0m  },
                new Inscripcion { Id = 5,  UsuarioId = 2,  MateriaId = 8,  Calificacion1 = 9.5m,  Calificacion2 = 10.0m, CalificacionFinal = 9.8m  },
                new Inscripcion { Id = 6,  UsuarioId = 2,  MateriaId = 12, Calificacion1 = 8.0m,  Calificacion2 = 8.5m,  CalificacionFinal = 8.3m  },
                new Inscripcion { Id = 7,  UsuarioId = 2,  MateriaId = 13, Calificacion1 = 8.0m,  Calificacion2 = 7.5m,  CalificacionFinal = 7.8m  },
                // Ana García Martínez (Id=5)
                new Inscripcion { Id = 8,  UsuarioId = 5,  MateriaId = 1,  Calificacion1 = 9.5m,  Calificacion2 = 9.0m,  CalificacionFinal = 9.3m  },
                new Inscripcion { Id = 9,  UsuarioId = 5,  MateriaId = 3,  Calificacion1 = 10.0m, Calificacion2 = 9.5m,  CalificacionFinal = 9.8m  },
                new Inscripcion { Id = 10, UsuarioId = 5,  MateriaId = 8,  Calificacion1 = 9.0m,  Calificacion2 = 9.5m,  CalificacionFinal = 9.3m  },
                new Inscripcion { Id = 11, UsuarioId = 5,  MateriaId = 12, Calificacion1 = 8.5m,  Calificacion2 = 9.0m,  CalificacionFinal = 8.8m  },
                new Inscripcion { Id = 12, UsuarioId = 5,  MateriaId = 13, Calificacion1 = 9.0m,  Calificacion2 = 8.5m,  CalificacionFinal = 8.8m  },
                // Luis Hernández Torres (Id=6)
                new Inscripcion { Id = 13, UsuarioId = 6,  MateriaId = 1,  Calificacion1 = 6.0m,  Calificacion2 = 5.5m,  CalificacionFinal = 5.8m  },
                new Inscripcion { Id = 14, UsuarioId = 6,  MateriaId = 5,  Calificacion1 = 7.0m,  Calificacion2 = 6.5m,  CalificacionFinal = 6.8m  },
                new Inscripcion { Id = 15, UsuarioId = 6,  MateriaId = 7,  Calificacion1 = 8.0m,  Calificacion2 = 7.5m,  CalificacionFinal = 7.8m  },
                new Inscripcion { Id = 16, UsuarioId = 6,  MateriaId = 8,  Calificacion1 = 7.5m,  Calificacion2 = 8.0m,  CalificacionFinal = 7.8m  },
                new Inscripcion { Id = 17, UsuarioId = 6,  MateriaId = 13, Calificacion1 = 6.5m,  Calificacion2 = 7.0m,  CalificacionFinal = 6.8m  },
                // María Rodríguez López (Id=7)
                new Inscripcion { Id = 18, UsuarioId = 7,  MateriaId = 1,  Calificacion1 = 8.0m,  Calificacion2 = 8.5m,  CalificacionFinal = 8.3m  },
                new Inscripcion { Id = 19, UsuarioId = 7,  MateriaId = 3,  Calificacion1 = 7.5m,  Calificacion2 = 8.0m,  CalificacionFinal = 7.8m  },
                new Inscripcion { Id = 20, UsuarioId = 7,  MateriaId = 7,  Calificacion1 = 9.0m,  Calificacion2 = 8.5m,  CalificacionFinal = 8.8m  },
                new Inscripcion { Id = 21, UsuarioId = 7,  MateriaId = 12, Calificacion1 = 9.5m,  Calificacion2 = 9.0m,  CalificacionFinal = 9.3m  },
                new Inscripcion { Id = 22, UsuarioId = 7,  MateriaId = 13, Calificacion1 = 10.0m, Calificacion2 = 9.5m,  CalificacionFinal = 9.8m  },
                // Carlos Martínez Sánchez (Id=8)
                new Inscripcion { Id = 23, UsuarioId = 8,  MateriaId = 1,  Calificacion1 = 5.0m,  Calificacion2 = 6.0m,  CalificacionFinal = 5.5m  },
                new Inscripcion { Id = 24, UsuarioId = 8,  MateriaId = 5,  Calificacion1 = 6.5m,  Calificacion2 = 7.0m,  CalificacionFinal = 6.8m  },
                new Inscripcion { Id = 25, UsuarioId = 8,  MateriaId = 8,  Calificacion1 = 8.5m,  Calificacion2 = 9.0m,  CalificacionFinal = 8.8m  },
                new Inscripcion { Id = 26, UsuarioId = 8,  MateriaId = 12, Calificacion1 = 7.0m,  Calificacion2 = 7.5m,  CalificacionFinal = 7.3m  },
                new Inscripcion { Id = 27, UsuarioId = 8,  MateriaId = 13, Calificacion1 = 7.5m,  Calificacion2 = 7.0m,  CalificacionFinal = 7.3m  },
                // Sofía López Ramírez (Id=9)
                new Inscripcion { Id = 28, UsuarioId = 9,  MateriaId = 1,  Calificacion1 = 9.0m,  Calificacion2 = 9.5m,  CalificacionFinal = 9.3m  },
                new Inscripcion { Id = 29, UsuarioId = 9,  MateriaId = 3,  Calificacion1 = 8.5m,  Calificacion2 = 9.0m,  CalificacionFinal = 8.8m  },
                new Inscripcion { Id = 30, UsuarioId = 9,  MateriaId = 5,  Calificacion1 = 9.5m,  Calificacion2 = 9.0m,  CalificacionFinal = 9.3m  },
                new Inscripcion { Id = 31, UsuarioId = 9,  MateriaId = 8,  Calificacion1 = 8.0m,  Calificacion2 = 8.5m,  CalificacionFinal = 8.3m  },
                new Inscripcion { Id = 32, UsuarioId = 9,  MateriaId = 13, Calificacion1 = 9.0m,  Calificacion2 = 9.5m,  CalificacionFinal = 9.3m  },
                // Diego Pérez González (Id=10)
                new Inscripcion { Id = 33, UsuarioId = 10, MateriaId = 1,  Calificacion1 = 7.0m,  Calificacion2 = 7.5m,  CalificacionFinal = 7.3m  },
                new Inscripcion { Id = 34, UsuarioId = 10, MateriaId = 3,  Calificacion1 = 6.0m,  Calificacion2 = 6.5m,  CalificacionFinal = 6.3m  },
                new Inscripcion { Id = 35, UsuarioId = 10, MateriaId = 7,  Calificacion1 = 7.5m,  Calificacion2 = 8.0m,  CalificacionFinal = 7.8m  },
                new Inscripcion { Id = 36, UsuarioId = 10, MateriaId = 12, Calificacion1 = 8.0m,  Calificacion2 = 7.5m,  CalificacionFinal = 7.8m  },
                new Inscripcion { Id = 37, UsuarioId = 10, MateriaId = 13, Calificacion1 = 7.0m,  Calificacion2 = 8.0m,  CalificacionFinal = 7.5m  },
                // Valentina Torres Cruz (Id=11)
                new Inscripcion { Id = 38, UsuarioId = 11, MateriaId = 1,  Calificacion1 = 10.0m, Calificacion2 = 9.5m,  CalificacionFinal = 9.8m  },
                new Inscripcion { Id = 39, UsuarioId = 11, MateriaId = 3,  Calificacion1 = 9.5m,  Calificacion2 = 10.0m, CalificacionFinal = 9.8m  },
                new Inscripcion { Id = 40, UsuarioId = 11, MateriaId = 5,  Calificacion1 = 9.0m,  Calificacion2 = 9.5m,  CalificacionFinal = 9.3m  },
                new Inscripcion { Id = 41, UsuarioId = 11, MateriaId = 8,  Calificacion1 = 10.0m, Calificacion2 = 10.0m, CalificacionFinal = 10.0m },
                new Inscripcion { Id = 42, UsuarioId = 11, MateriaId = 12, Calificacion1 = 9.5m,  Calificacion2 = 9.0m,  CalificacionFinal = 9.3m  },
                // Miguel Sánchez Flores (Id=12)
                new Inscripcion { Id = 43, UsuarioId = 12, MateriaId = 1,  Calificacion1 = 6.5m,  Calificacion2 = 7.0m,  CalificacionFinal = 6.8m  },
                new Inscripcion { Id = 44, UsuarioId = 12, MateriaId = 5,  Calificacion1 = 7.5m,  Calificacion2 = 7.0m,  CalificacionFinal = 7.3m  },
                new Inscripcion { Id = 45, UsuarioId = 12, MateriaId = 7,  Calificacion1 = 8.0m,  Calificacion2 = 8.5m,  CalificacionFinal = 8.3m  },
                new Inscripcion { Id = 46, UsuarioId = 12, MateriaId = 8,  Calificacion1 = 9.0m,  Calificacion2 = 8.5m,  CalificacionFinal = 8.8m  },
                new Inscripcion { Id = 47, UsuarioId = 12, MateriaId = 13, Calificacion1 = 7.0m,  Calificacion2 = 7.5m,  CalificacionFinal = 7.3m  },
                // Isabella Ramírez Vega (Id=13)
                new Inscripcion { Id = 48, UsuarioId = 13, MateriaId = 1,  Calificacion1 = 8.5m,  Calificacion2 = 8.0m,  CalificacionFinal = 8.3m  },
                new Inscripcion { Id = 49, UsuarioId = 13, MateriaId = 3,  Calificacion1 = 9.0m,  Calificacion2 = 8.5m,  CalificacionFinal = 8.8m  },
                new Inscripcion { Id = 50, UsuarioId = 13, MateriaId = 7,  Calificacion1 = 7.5m,  Calificacion2 = 8.0m,  CalificacionFinal = 7.8m  },
                new Inscripcion { Id = 51, UsuarioId = 13, MateriaId = 12, Calificacion1 = 8.0m,  Calificacion2 = 9.0m,  CalificacionFinal = 8.5m  },
                new Inscripcion { Id = 52, UsuarioId = 13, MateriaId = 13, Calificacion1 = 9.5m,  Calificacion2 = 9.0m,  CalificacionFinal = 9.3m  },
                // Sebastián González Luna (Id=14)
                new Inscripcion { Id = 53, UsuarioId = 14, MateriaId = 1,  Calificacion1 = 7.0m,  Calificacion2 = 6.5m,  CalificacionFinal = 6.8m  },
                new Inscripcion { Id = 54, UsuarioId = 14, MateriaId = 5,  Calificacion1 = 5.5m,  Calificacion2 = 6.0m,  CalificacionFinal = 5.8m  },
                new Inscripcion { Id = 55, UsuarioId = 14, MateriaId = 8,  Calificacion1 = 8.0m,  Calificacion2 = 7.5m,  CalificacionFinal = 7.8m  },
                new Inscripcion { Id = 56, UsuarioId = 14, MateriaId = 12, Calificacion1 = 7.5m,  Calificacion2 = 8.0m,  CalificacionFinal = 7.8m  },
                new Inscripcion { Id = 57, UsuarioId = 14, MateriaId = 13, Calificacion1 = 6.0m,  Calificacion2 = 7.0m,  CalificacionFinal = 6.5m  }
            );

            // ── Horario (Lun-Vie, 19:00-22:00, 3 clases de 1h) ───────────────
            modelBuilder.Entity<HorarioClase>().HasData(
                // Lunes
                new HorarioClase { Id = 1,  Dia = "Lunes",     HoraInicio = new TimeOnly(19, 0), HoraFin = new TimeOnly(20, 0), MateriaId = 1,  Aula = "Aula 101", Docente = "Dr. Roberto Sánchez" },
                new HorarioClase { Id = 2,  Dia = "Lunes",     HoraInicio = new TimeOnly(20, 0), HoraFin = new TimeOnly(21, 0), MateriaId = 8,  Aula = "Lab. 201", Docente = "Ing. Laura Vega" },
                new HorarioClase { Id = 3,  Dia = "Lunes",     HoraInicio = new TimeOnly(21, 0), HoraFin = new TimeOnly(22, 0), MateriaId = 13, Aula = "Aula 305", Docente = "Mtra. Ana Torres" },
                // Martes
                new HorarioClase { Id = 4,  Dia = "Martes",    HoraInicio = new TimeOnly(19, 0), HoraFin = new TimeOnly(20, 0), MateriaId = 5,  Aula = "Aula 102", Docente = "Dr. Miguel Ríos" },
                new HorarioClase { Id = 5,  Dia = "Martes",    HoraInicio = new TimeOnly(20, 0), HoraFin = new TimeOnly(21, 0), MateriaId = 3,  Aula = "Aula 103", Docente = "Mtra. Patricia Luna" },
                new HorarioClase { Id = 6,  Dia = "Martes",    HoraInicio = new TimeOnly(21, 0), HoraFin = new TimeOnly(22, 0), MateriaId = 12, Aula = "Aula 204", Docente = "Lic. Jorge Morales" },
                // Miércoles
                new HorarioClase { Id = 7,  Dia = "Miércoles", HoraInicio = new TimeOnly(19, 0), HoraFin = new TimeOnly(20, 0), MateriaId = 1,  Aula = "Aula 101", Docente = "Dr. Roberto Sánchez" },
                new HorarioClase { Id = 8,  Dia = "Miércoles", HoraInicio = new TimeOnly(20, 0), HoraFin = new TimeOnly(21, 0), MateriaId = 7,  Aula = "Lab. 105", Docente = "Dra. Carmen Flores" },
                new HorarioClase { Id = 9,  Dia = "Miércoles", HoraInicio = new TimeOnly(21, 0), HoraFin = new TimeOnly(22, 0), MateriaId = 13, Aula = "Aula 305", Docente = "Mtra. Ana Torres" },
                // Jueves
                new HorarioClase { Id = 10, Dia = "Jueves",    HoraInicio = new TimeOnly(19, 0), HoraFin = new TimeOnly(20, 0), MateriaId = 5,  Aula = "Aula 102", Docente = "Dr. Miguel Ríos" },
                new HorarioClase { Id = 11, Dia = "Jueves",    HoraInicio = new TimeOnly(20, 0), HoraFin = new TimeOnly(21, 0), MateriaId = 8,  Aula = "Lab. 201", Docente = "Ing. Laura Vega" },
                new HorarioClase { Id = 12, Dia = "Jueves",    HoraInicio = new TimeOnly(21, 0), HoraFin = new TimeOnly(22, 0), MateriaId = 3,  Aula = "Aula 103", Docente = "Mtra. Patricia Luna" },
                // Viernes
                new HorarioClase { Id = 13, Dia = "Viernes",   HoraInicio = new TimeOnly(19, 0), HoraFin = new TimeOnly(20, 0), MateriaId = 1,  Aula = "Aula 101", Docente = "Dr. Roberto Sánchez" },
                new HorarioClase { Id = 14, Dia = "Viernes",   HoraInicio = new TimeOnly(20, 0), HoraFin = new TimeOnly(21, 0), MateriaId = 7,  Aula = "Lab. 105", Docente = "Dra. Carmen Flores" },
                new HorarioClase { Id = 15, Dia = "Viernes",   HoraInicio = new TimeOnly(21, 0), HoraFin = new TimeOnly(22, 0), MateriaId = 12, Aula = "Aula 204", Docente = "Lic. Jorge Morales" }
            );
        }
    }
}
