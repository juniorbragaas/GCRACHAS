using GCRACHAS.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GCRACHAS.Data.Maps
{
    public class UsuarioMap : IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> builder)
        {
            builder.ToTable("Usuario");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Login)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.Senha)
                .HasMaxLength(255)
                .IsRequired();
            builder.Property(x => x.Email);
            builder.Property(x => x.Foto);
            builder.Property(x => x.DataCriacao);
        }
    }
}