using Microsoft.EntityFrameworkCore;
using InventarioAPI.Models;

namespace InventarioAPI.Data
{
    public class InventarioContext : DbContext
    {
        public InventarioContext(DbContextOptions<InventarioContext> options)
            : base(options)
        {
        }

        public DbSet<Rol> Roles { get; set; }
        public DbSet<Departamento> Departamentos { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<EstadoArticulo> EstadosArticulo { get; set; }
        public DbSet<Ubicacion> Ubicaciones { get; set; }
        public DbSet<Articulo> Articulos { get; set; }
        public DbSet<MovimientoInventario> MovimientosInventario { get; set; }
        public DbSet<Notificacion> Notificaciones { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de Roles
            modelBuilder.Entity<Rol>()
                .HasKey(r => r.rol_id);

            modelBuilder.Entity<Rol>()
                .Property(r => r.nombre)
                .IsRequired()
                .HasMaxLength(100);

            // Configuración de Departamentos
            modelBuilder.Entity<Departamento>()
                .HasKey(d => d.departamento_id);

            modelBuilder.Entity<Departamento>()
                .Property(d => d.nombre)
                .IsRequired()
                .HasMaxLength(100);

            // Configuración de Categorías
            modelBuilder.Entity<Categoria>()
                .HasKey(c => c.categoria_id);

            modelBuilder.Entity<Categoria>()
                .Property(c => c.nombre)
                .IsRequired()
                .HasMaxLength(100);

            // Configuración de Estados de Artículo
            modelBuilder.Entity<EstadoArticulo>()
                .HasKey(ea => ea.estado_articulo_id);

            modelBuilder.Entity<EstadoArticulo>()
                .Property(ea => ea.nombre)
                .IsRequired()
                .HasMaxLength(100);

            // Configuración de Ubicaciones
            modelBuilder.Entity<Ubicacion>()
                .HasKey(u => u.ubicacion_id);

            modelBuilder.Entity<Ubicacion>()
                .Property(u => u.nombre)
                .IsRequired()
                .HasMaxLength(100);

            // Configuración de Usuarios con relaciones
            modelBuilder.Entity<Usuario>()
                .HasKey(u => u.usuario_id);

            modelBuilder.Entity<Usuario>()
                .Property(u => u.nombre)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Usuario>()
                .Property(u => u.correo)
                .IsRequired()
                .HasMaxLength(150);

            modelBuilder.Entity<Usuario>()
                .Property(u => u.contraseña)
                .IsRequired()
                .HasMaxLength(255);

            modelBuilder.Entity<Usuario>()
                .HasOne(u => u.Rol)
                .WithMany()
                .HasForeignKey(u => u.rol_id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Usuario>()
                .HasOne(u => u.Departamento)
                .WithMany()
                .HasForeignKey(u => u.departamento_id)
                .OnDelete(DeleteBehavior.Restrict);

            // Configuración de Artículos con relaciones
            modelBuilder.Entity<Articulo>()
                .HasKey(a => a.articulo_id);

            modelBuilder.Entity<Articulo>()
                .Property(a => a.nombre)
                .IsRequired()
                .HasMaxLength(150);

            modelBuilder.Entity<Articulo>()
                .Property(a => a.fecha_registro);

            modelBuilder.Entity<Articulo>()
                .HasOne(a => a.Categoria)
                .WithMany()
                .HasForeignKey(a => a.categoria_id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Articulo>()
                .HasOne(a => a.EstadoArticulo)
                .WithMany()
                .HasForeignKey(a => a.estado_articulo_id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Articulo>()
                .HasOne(a => a.Ubicacion)
                .WithMany()
                .HasForeignKey(a => a.ubicacion_id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Articulo>()
                .HasOne(a => a.Departamento)
                .WithMany()
                .HasForeignKey(a => a.departamento_id)
                .OnDelete(DeleteBehavior.Restrict);

            // Configuración de Movimientos de Inventario con relaciones
            modelBuilder.Entity<MovimientoInventario>()
                .HasKey(m => m.movimiento_id);

            modelBuilder.Entity<MovimientoInventario>()
                .Property(m => m.tipo_movimiento)
                .IsRequired()
                .HasMaxLength(50);

            modelBuilder.Entity<MovimientoInventario>()
                .Property(m => m.fecha_movimiento);

            modelBuilder.Entity<MovimientoInventario>()
                .HasOne(m => m.Articulo)
                .WithMany()
                .HasForeignKey(m => m.articulo_id)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<MovimientoInventario>()
                .HasOne(m => m.Usuario)
                .WithMany()
                .HasForeignKey(m => m.usuario_id)
                .OnDelete(DeleteBehavior.Restrict);

            // Configuración de Notificaciones con relaciones
            modelBuilder.Entity<Notificacion>()
                .HasKey(n => n.notificacion_id);

            modelBuilder.Entity<Notificacion>()
                .Property(n => n.estado)
                .IsRequired()
                .HasMaxLength(20);

            modelBuilder.Entity<Notificacion>()
                .HasOne(n => n.Movimiento)
                .WithMany()
                .HasForeignKey(n => n.movimiento_id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Notificacion>()
                .HasOne(n => n.UsuarioRemitente)
                .WithMany()
                .HasForeignKey(n => n.usuario_remitente_id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Notificacion>()
                .HasOne(n => n.DepartamentoDestino)
                .WithMany()
                .HasForeignKey(n => n.departamento_destino_id)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}