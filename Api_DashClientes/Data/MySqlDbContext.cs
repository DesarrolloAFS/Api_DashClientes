using System;
using System.Collections.Generic;
using Api_DashClientes.Models;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace Api_DashClientes.Data;

public partial class MySqlDbContext : DbContext
{
    public MySqlDbContext()
    {
    }

    public MySqlDbContext(DbContextOptions<MySqlDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CbTrafico> CbTraficos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=216.251.68.5;port=33036;database=bd_demo_43;uid=demo_43;pwd=34TQx.102", Microsoft.EntityFrameworkCore.ServerVersion.Parse("5.7.24-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("latin1_swedish_ci")
            .HasCharSet("latin1");

        modelBuilder.Entity<CbTrafico>(entity =>
        {
            entity.HasKey(e => e.SCveTrafico).HasName("PRIMARY");

            entity.ToTable("cb_trafico", tb => tb.HasComment("InnoDB free: 15360 kB; (`sCveTransfer`) REFER `bd_trafico/cu"));

            entity.HasIndex(e => e.SCveTransfer, "cb_trafico_FKIndex1");

            entity.HasIndex(e => e.SCveTrafico, "cb_trafico_FKIndex10");

            entity.HasIndex(e => e.SCveBulto, "cb_trafico_FKIndex11");

            entity.HasIndex(e => e.SCveAduana, "cb_trafico_FKIndex12");

            entity.HasIndex(e => e.SNumPedimento, "cb_trafico_FKIndex13");

            entity.HasIndex(e => e.SCveDocumento, "cb_trafico_FKIndex14");

            entity.HasIndex(e => e.ECveRegimen, "cb_trafico_FKIndex15");

            entity.HasIndex(e => e.SCveDestino, "cb_trafico_FKIndex16");

            entity.HasIndex(e => e.SCveTransporteSalida, "cb_trafico_FKIndex17");

            entity.HasIndex(e => e.SCveTransporteArribo, "cb_trafico_FKIndex18");

            entity.HasIndex(e => e.SCveTransporteEntrada, "cb_trafico_FKIndex19");

            entity.HasIndex(e => e.SCveCliente, "cb_trafico_FKIndex2");

            entity.HasIndex(e => e.SNumPatente, "cb_trafico_FKIndex20");

            entity.HasIndex(e => e.IConsecutivoApoderado, "cb_trafico_FKIndex21");

            entity.HasIndex(e => e.SReferenciaCliente, "cb_trafico_FKIndex22");

            entity.HasIndex(e => e.SCveTransportistaMexicano, "cb_trafico_FKIndex3");

            entity.HasIndex(e => e.SCveTransportistaAmericano, "cb_trafico_FKIndex4");

            entity.HasIndex(e => e.IConsecutivoOficina, "cb_trafico_FKIndex5");

            entity.HasIndex(e => e.ICveEmbarque, "cb_trafico_FKIndex6");

            entity.HasIndex(e => e.SCveProcedencia, "cb_trafico_FKIndex7");

            entity.HasIndex(e => e.SCveLineaConsolidadora, "cb_trafico_FKIndex8");

            entity.HasIndex(e => e.ICveRecinto, "cb_trafico_FKIndex9");

            entity.HasIndex(e => e.SCvePaisDestino, "cb_trafico_ibfk_20");

            entity.HasIndex(e => e.SCvePrevalidador, "cb_trafico_ibfk_21");

            entity.HasIndex(e => e.IConsecutivoCertificadoBaseSagarpa, "cb_trafico_ibfk_22");

            entity.HasIndex(e => e.ETipoReferencia, "cb_trafico_ibfk_23");

            entity.HasIndex(e => e.EPedimentoConsolidado, "cb_trafico_ibfk_24");

            entity.HasIndex(e => e.SNumPedido, "cb_trafico_ibfk_25");

            entity.HasIndex(e => e.SNumCajaTrailerIn, "cb_trafico_ibfk_27");

            entity.HasIndex(e => e.SNumCajaTrailerOut, "cb_trafico_ibfk_29");

            entity.HasIndex(e => e.SSellos1in, "cb_trafico_ibfk_31");

            entity.HasIndex(e => e.SSellos2in, "cb_trafico_ibfk_32");

            entity.HasIndex(e => e.SSellos3in, "cb_trafico_ibfk_33");

            entity.HasIndex(e => e.SSellos1out, "cb_trafico_ibfk_34");

            entity.HasIndex(e => e.SSellos2out, "cb_trafico_ibfk_35");

            entity.HasIndex(e => e.SSellos3out, "cb_trafico_ibfk_36");

            entity.HasIndex(e => e.EPesoBruto, "cb_trafico_ibfk_37");

            entity.HasIndex(e => e.ETipoOperacion, "cb_trafico_ibfk_38");

            entity.HasIndex(e => e.IPesoBruto, "cb_trafico_ibfk_39");

            entity.HasIndex(e => e.DFechaLlegadaMercancia, "cb_trafico_ibfk_40");

            entity.HasIndex(e => e.DFechaCruce, "cb_trafico_ibfk_41");

            entity.HasIndex(e => e.DFechaPago, "cb_trafico_ibfk_42");

            entity.HasIndex(e => e.DFechaIngreso, "cb_trafico_ibfk_43");

            entity.HasIndex(e => e.SUsuarioIngreso, "cb_trafico_ibfk_44");

            entity.HasIndex(e => e.DFechaActualizacion, "cb_trafico_ibfk_45");

            entity.HasIndex(e => e.SUsuarioActualizacion, "cb_trafico_ibfk_46");

            entity.HasIndex(e => e.SCveCorresponsal, "cb_trafico_ibfk_47");

            entity.HasIndex(e => e.SCveEmpleado, "cb_trafico_ibfk_48");

            entity.HasIndex(e => e.SCveAduanaEs, "cb_trafico_ibfk_49");

            entity.HasIndex(e => e.ETipoPeriodoConsolidado, "cb_trafico_ibfk_50");

            entity.Property(e => e.SCveTrafico)
                .HasMaxLength(15)
                .HasColumnName("sCveTrafico");
            entity.Property(e => e.BBaseGravableSolicitudImpuestos)
                .HasDefaultValueSql("'1'")
                .HasColumnType("enum('0','1','2')")
                .HasColumnName("bBaseGravableSolicitudImpuestos");
            entity.Property(e => e.BFaltantes)
                .HasDefaultValueSql("'0'")
                .HasColumnType("enum('0','1')")
                .HasColumnName("bFaltantes");
            entity.Property(e => e.BFletePagadoAmericano)
                .HasDefaultValueSql("'0'")
                .HasColumnType("enum('0','1')")
                .HasColumnName("bFletePagadoAmericano");
            entity.Property(e => e.BFletePagadoMexicano)
                .HasDefaultValueSql("'0'")
                .HasColumnType("enum('0','1')")
                .HasColumnName("bFletePagadoMexicano");
            entity.Property(e => e.BInBond)
                .HasDefaultValueSql("'0'")
                .HasColumnType("enum('0','1')")
                .HasColumnName("bInBond");
            entity.Property(e => e.BIncluirIdenticadoresPartidaAgrupacion)
                .HasDefaultValueSql("'1'")
                .HasColumnType("enum('0','1')")
                .HasColumnName("bIncluirIdenticadoresPartidaAgrupacion");
            entity.Property(e => e.BIncluirPermisosPartidaAgrupacion)
                .HasDefaultValueSql("'1'")
                .HasColumnType("enum('0','1')")
                .HasColumnName("bIncluirPermisosPartidaAgrupacion");
            entity.Property(e => e.BMercanciaDanada)
                .HasDefaultValueSql("'0'")
                .HasColumnType("enum('0','1')")
                .HasColumnName("bMercanciaDanada");
            entity.Property(e => e.BModoAgrupamientoFichaClasificacion)
                .HasDefaultValueSql("'3'")
                .HasColumnType("enum('0','1','2','3','4','5','6','7','8')")
                .HasColumnName("bModoAgrupamientoFichaClasificacion");
            entity.Property(e => e.BModoOrdenamientoFichaClasificacion)
                .HasDefaultValueSql("'0'")
                .HasColumnType("enum('0','1','2','3')")
                .HasColumnName("bModoOrdenamientoFichaClasificacion");
            entity.Property(e => e.BPedimentoValidadoFirmaElectronica)
                .HasDefaultValueSql("'0'")
                .HasColumnType("enum('0','1')")
                .HasColumnName("bPedimentoValidadoFirmaElectronica");
            entity.Property(e => e.BReexpedicion)
                .HasDefaultValueSql("'0'")
                .HasColumnType("enum('0','1')")
                .HasColumnName("bReexpedicion");
            entity.Property(e => e.BReferenciaAuditada)
                .HasDefaultValueSql("'N'")
                .HasColumnType("enum('N','P','T')")
                .HasColumnName("bReferenciaAuditada");
            entity.Property(e => e.BReferenciaConciliada)
                .HasDefaultValueSql("'N'")
                .HasColumnType("enum('N','S','E')")
                .HasColumnName("bReferenciaConciliada");
            entity.Property(e => e.DFechaActualizacion)
                .HasColumnType("datetime")
                .HasColumnName("dFechaActualizacion");
            entity.Property(e => e.DFechaArribo)
                .HasColumnType("datetime")
                .HasColumnName("dFechaArribo");
            entity.Property(e => e.DFechaAviso)
                .HasColumnType("datetime")
                .HasColumnName("dFechaAviso");
            entity.Property(e => e.DFechaCruce)
                .HasColumnType("datetime")
                .HasColumnName("dFechaCruce");
            entity.Property(e => e.DFechaEntradaBuque)
                .HasColumnType("datetime")
                .HasColumnName("dFechaEntradaBuque");
            entity.Property(e => e.DFechaEntradaOriginal)
                .HasColumnType("datetime")
                .HasColumnName("dFechaEntradaOriginal");
            entity.Property(e => e.DFechaEntradaRecintoFiscal)
                .HasColumnType("datetime")
                .HasColumnName("dFechaEntradaRecintoFiscal");
            entity.Property(e => e.DFechaIngreso)
                .HasColumnType("datetime")
                .HasColumnName("dFechaIngreso");
            entity.Property(e => e.DFechaLlegadaMercancia)
                .HasColumnType("datetime")
                .HasColumnName("dFechaLlegadaMercancia");
            entity.Property(e => e.DFechaPago)
                .HasColumnType("datetime")
                .HasColumnName("dFechaPago");
            entity.Property(e => e.DFechaPosicionaTransporte)
                .HasColumnType("datetime")
                .HasColumnName("dFechaPosicionaTransporte");
            entity.Property(e => e.DFechaPresentacionOriginal)
                .HasColumnType("datetime")
                .HasColumnName("dFechaPresentacionOriginal");
            entity.Property(e => e.DFechaSolicitaTransporte)
                .HasColumnType("datetime")
                .HasColumnName("dFechaSolicitaTransporte");
            entity.Property(e => e.DFechaVencimientoInBondIn)
                .HasColumnType("datetime")
                .HasColumnName("dFechaVencimientoInBondIn");
            entity.Property(e => e.DFechaVencimientoInBondOut)
                .HasColumnType("datetime")
                .HasColumnName("dFechaVencimientoInBondOut");
            entity.Property(e => e.ECantidadDiesel)
                .HasDefaultValueSql("'-1'")
                .HasColumnType("enum('-1','0','1','2','3','4')")
                .HasColumnName("eCantidadDiesel");
            entity.Property(e => e.EColorSemaforo)
                .HasDefaultValueSql("'0'")
                .HasColumnType("enum('0','1','2')")
                .HasColumnName("eColorSemaforo");
            entity.Property(e => e.EConsolidado)
                .HasDefaultValueSql("'1'")
                .HasColumnType("enum('1','2')")
                .HasColumnName("eConsolidado");
            entity.Property(e => e.ECveRegimen)
                .HasDefaultValueSql("'IMD'")
                .HasColumnType("enum('IMD','EXD','ITR','ITE','ETR','ETE','DFI','RFE','TRA','RFS','NOA')")
                .HasColumnName("eCveRegimen");
            entity.Property(e => e.EHacenFaltaDocumentos)
                .HasDefaultValueSql("'0'")
                .HasColumnType("enum('0','1')")
                .HasColumnName("eHacenFaltaDocumentos");
            entity.Property(e => e.EMandarCorreoAutomatizado)
                .HasDefaultValueSql("'0'")
                .HasColumnType("enum('0','1')")
                .HasColumnName("eMandarCorreoAutomatizado");
            entity.Property(e => e.EPedimentoConsolidado)
                .HasDefaultValueSql("'0'")
                .HasColumnType("enum('0','1')")
                .HasColumnName("ePedimentoConsolidado");
            entity.Property(e => e.EPesoBruto)
                .HasDefaultValueSql("'1'")
                .HasColumnType("enum('1','2')")
                .HasColumnName("ePesoBruto");
            entity.Property(e => e.EPesoNeto)
                .HasDefaultValueSql("'1'")
                .HasColumnType("enum('1','2')")
                .HasColumnName("ePesoNeto");
            entity.Property(e => e.ETipoCarga)
                .HasDefaultValueSql("'S'")
                .HasColumnType("enum('S','R')")
                .HasColumnName("eTipoCarga");
            entity.Property(e => e.ETipoOperacion)
                .HasDefaultValueSql("'I'")
                .HasColumnType("enum('I','E')")
                .HasColumnName("eTipoOperacion");
            entity.Property(e => e.ETipoPeriodoConsolidado)
                .HasColumnType("enum('1','2')")
                .HasColumnName("eTipoPeriodoConsolidado");
            entity.Property(e => e.ETipoReferencia)
                .HasDefaultValueSql("'N'")
                .HasColumnType("enum('N','S','R','RG','VT','CR','CA')")
                .HasColumnName("eTipoReferencia");
            entity.Property(e => e.HContenidoImagenDigitalizada)
                .HasColumnType("mediumblob")
                .HasColumnName("hContenidoImagenDigitalizada");
            entity.Property(e => e.HContenidoPedimentoDigitalizado)
                .HasColumnType("mediumblob")
                .HasColumnName("hContenidoPedimentoDigitalizado");
            entity.Property(e => e.HContenidoVideoDigitalizado)
                .HasColumnType("mediumblob")
                .HasColumnName("hContenidoVideoDigitalizado");
            entity.Property(e => e.ICantidadBultosRecibidos)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("iCantidadBultosRecibidos");
            entity.Property(e => e.IConsecutivoApoderado)
                .HasColumnType("smallint(5) unsigned")
                .HasColumnName("iConsecutivoApoderado");
            entity.Property(e => e.IConsecutivoBuque)
                .HasColumnType("bigint(20) unsigned")
                .HasColumnName("iConsecutivoBuque");
            entity.Property(e => e.IConsecutivoCertificadoBaseSagarpa)
                .HasColumnType("bigint(20) unsigned")
                .HasColumnName("iConsecutivoCertificadoBaseSagarpa");
            entity.Property(e => e.IConsecutivoEdespacho)
                .HasColumnType("int(11)")
                .HasColumnName("iConsecutivoEDespacho");
            entity.Property(e => e.IConsecutivoOficina)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("iConsecutivoOficina");
            entity.Property(e => e.ICveEmbarque)
                .HasColumnType("smallint(5) unsigned")
                .HasColumnName("iCveEmbarque");
            entity.Property(e => e.ICveRecinto)
                .HasColumnType("int(10)")
                .HasColumnName("iCveRecinto");
            entity.Property(e => e.IImporteFleteAmericano).HasColumnName("iImporteFleteAmericano");
            entity.Property(e => e.IImporteFleteMexicano).HasColumnName("iImporteFleteMexicano");
            entity.Property(e => e.IPesoBruto).HasColumnName("iPesoBruto");
            entity.Property(e => e.IPesoNeto)
                .HasDefaultValueSql("'0'")
                .HasColumnName("iPesoNeto");
            entity.Property(e => e.ITamanioArchivoImagen)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("iTamanioArchivoImagen");
            entity.Property(e => e.ITamanioArchivoPedimentoDigitalizado)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("iTamanioArchivoPedimentoDigitalizado");
            entity.Property(e => e.ITamanioArchivoVideo)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("iTamanioArchivoVideo");
            entity.Property(e => e.ITemperaturaF).HasColumnName("iTemperaturaF");
            entity.Property(e => e.ITipoCambio).HasColumnName("iTipoCambio");
            entity.Property(e => e.SAgenteAduanalAmericanoInBondIn)
                .HasMaxLength(120)
                .HasColumnName("sAgenteAduanalAmericanoInBondIn");
            entity.Property(e => e.SComentariosFichaClasificacion)
                .HasColumnType("text")
                .HasColumnName("sComentariosFichaClasificacion");
            entity.Property(e => e.SComentariosGenerales)
                .HasColumnType("text")
                .HasColumnName("sComentariosGenerales");
            entity.Property(e => e.SComentariosSolicitudImpuestos)
                .HasColumnType("text")
                .HasColumnName("sComentariosSolicitudImpuestos");
            entity.Property(e => e.SCuentasCorreoAutomatizadas)
                .HasColumnType("text")
                .HasColumnName("sCuentasCorreoAutomatizadas");
            entity.Property(e => e.SCveAduana)
                .HasMaxLength(3)
                .IsFixedLength()
                .HasColumnName("sCveAduana");
            entity.Property(e => e.SCveAduanaEs)
                .HasMaxLength(3)
                .IsFixedLength()
                .HasColumnName("sCveAduanaES");
            entity.Property(e => e.SCveBulto)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("sCveBulto");
            entity.Property(e => e.SCveCliente)
                .HasMaxLength(15)
                .HasColumnName("sCveCliente");
            entity.Property(e => e.SCveCorresponsal)
                .HasMaxLength(15)
                .HasColumnName("sCveCorresponsal");
            entity.Property(e => e.SCveDestino)
                .HasMaxLength(2)
                .IsFixedLength()
                .HasColumnName("sCveDestino");
            entity.Property(e => e.SCveDocumento)
                .HasMaxLength(3)
                .IsFixedLength()
                .HasColumnName("sCveDocumento");
            entity.Property(e => e.SCveEmpleado)
                .HasMaxLength(15)
                .HasColumnName("sCveEmpleado");
            entity.Property(e => e.SCveEstatusEdespacho)
                .HasMaxLength(2)
                .HasDefaultValueSql("'E1'")
                .IsFixedLength()
                .HasColumnName("sCveEstatusEDespacho");
            entity.Property(e => e.SCveLineaConsolidadora)
                .HasMaxLength(15)
                .HasColumnName("sCveLineaConsolidadora");
            entity.Property(e => e.SCvePaisDestino)
                .HasMaxLength(3)
                .IsFixedLength()
                .HasColumnName("sCvePaisDestino");
            entity.Property(e => e.SCvePlanta)
                .HasMaxLength(15)
                .HasColumnName("sCvePlanta");
            entity.Property(e => e.SCvePrevalidador)
                .HasMaxLength(10)
                .HasColumnName("sCvePrevalidador");
            entity.Property(e => e.SCveProcedencia)
                .HasMaxLength(3)
                .IsFixedLength()
                .HasColumnName("sCveProcedencia");
            entity.Property(e => e.SCveTransfer)
                .HasMaxLength(15)
                .HasColumnName("sCveTransfer");
            entity.Property(e => e.SCveTransporteArribo)
                .HasMaxLength(2)
                .IsFixedLength()
                .HasColumnName("sCveTransporteArribo");
            entity.Property(e => e.SCveTransporteEntrada)
                .HasMaxLength(2)
                .IsFixedLength()
                .HasColumnName("sCveTransporteEntrada");
            entity.Property(e => e.SCveTransporteSalida)
                .HasMaxLength(2)
                .IsFixedLength()
                .HasColumnName("sCveTransporteSalida");
            entity.Property(e => e.SCveTransportistaAmericano)
                .HasMaxLength(15)
                .HasColumnName("sCveTransportistaAmericano");
            entity.Property(e => e.SCveTransportistaMexicano)
                .HasMaxLength(15)
                .HasColumnName("sCveTransportistaMexicano");
            entity.Property(e => e.SDescImagenDigitalizada)
                .HasMaxLength(255)
                .HasColumnName("sDescImagenDigitalizada");
            entity.Property(e => e.SDescPedimentoDigitalizado)
                .HasMaxLength(255)
                .HasColumnName("sDescPedimentoDigitalizado");
            entity.Property(e => e.SDescVideoDigitalizado)
                .HasMaxLength(255)
                .HasColumnName("sDescVideoDigitalizado");
            entity.Property(e => e.SDescripcionMercancia)
                .HasColumnType("text")
                .HasColumnName("sDescripcionMercancia");
            entity.Property(e => e.SFirmaElectronica)
                .HasMaxLength(8)
                .HasColumnName("sFirmaElectronica");
            entity.Property(e => e.SIpactualizacion)
                .HasMaxLength(15)
                .HasColumnName("sIPActualizacion");
            entity.Property(e => e.SIpingreso)
                .HasMaxLength(15)
                .HasColumnName("sIPIngreso");
            entity.Property(e => e.SMarcas)
                .HasMaxLength(120)
                .HasColumnName("sMarcas");
            entity.Property(e => e.SNombreArchivoImagen)
                .HasMaxLength(255)
                .HasColumnName("sNombreArchivoImagen");
            entity.Property(e => e.SNombreArchivoPedimentoDigitalizado)
                .HasMaxLength(255)
                .HasColumnName("sNombreArchivoPedimentoDigitalizado");
            entity.Property(e => e.SNombreArchivoVideo)
                .HasMaxLength(255)
                .HasColumnName("sNombreArchivoVideo");
            entity.Property(e => e.SNumCajaTrailerIn)
                .HasMaxLength(15)
                .HasColumnName("sNumCajaTrailerIn");
            entity.Property(e => e.SNumCajaTrailerOut)
                .HasMaxLength(15)
                .HasColumnName("sNumCajaTrailerOut");
            entity.Property(e => e.SNumContenedor)
                .HasMaxLength(120)
                .HasColumnName("sNumContenedor");
            entity.Property(e => e.SNumEntradaRecintoFiscal)
                .HasMaxLength(20)
                .HasColumnName("sNumEntradaRecintoFiscal");
            entity.Property(e => e.SNumGuiaHouse)
                .HasColumnType("text")
                .HasColumnName("sNumGuiaHouse");
            entity.Property(e => e.SNumPatente)
                .HasMaxLength(4)
                .HasColumnName("sNumPatente");
            entity.Property(e => e.SNumPedido).HasColumnName("sNumPedido");
            entity.Property(e => e.SNumPedimento)
                .HasMaxLength(7)
                .HasColumnName("sNumPedimento");
            entity.Property(e => e.SNumTalonIn)
                .HasColumnType("text")
                .HasColumnName("sNumTalonIn");
            entity.Property(e => e.SNumTalonOut)
                .HasColumnType("text")
                .HasColumnName("sNumTalonOut");
            entity.Property(e => e.SNumeroFurgon)
                .HasMaxLength(15)
                .HasColumnName("sNumeroFurgon");
            entity.Property(e => e.SNumeroInBondIn)
                .HasMaxLength(30)
                .HasColumnName("sNumeroInBondIn");
            entity.Property(e => e.SNumeroInBondOut)
                .HasMaxLength(30)
                .HasColumnName("sNumeroInBondOut");
            entity.Property(e => e.SReferenciaCliente)
                .HasMaxLength(25)
                .HasColumnName("sReferenciaCliente");
            entity.Property(e => e.SRfcsociedad)
                .HasMaxLength(13)
                .HasColumnName("sRFCSociedad");
            entity.Property(e => e.SSellos1in)
                .HasMaxLength(120)
                .HasColumnName("sSellos_1In");
            entity.Property(e => e.SSellos1out)
                .HasMaxLength(120)
                .HasColumnName("sSellos_1Out");
            entity.Property(e => e.SSellos2in)
                .HasMaxLength(120)
                .HasColumnName("sSellos_2In");
            entity.Property(e => e.SSellos2out)
                .HasMaxLength(120)
                .HasColumnName("sSellos_2Out");
            entity.Property(e => e.SSellos3in)
                .HasMaxLength(120)
                .HasColumnName("sSellos_3In");
            entity.Property(e => e.SSellos3out)
                .HasMaxLength(120)
                .HasColumnName("sSellos_3Out");
            entity.Property(e => e.STipoArchivoImagen)
                .HasMaxLength(200)
                .HasColumnName("sTipoArchivoImagen");
            entity.Property(e => e.STipoArchivoPedimentoDigitalizado)
                .HasMaxLength(200)
                .HasColumnName("sTipoArchivoPedimentoDigitalizado");
            entity.Property(e => e.STipoArchivoVideo)
                .HasMaxLength(200)
                .HasColumnName("sTipoArchivoVideo");
            entity.Property(e => e.SUsuarioActualizacion)
                .HasMaxLength(15)
                .HasColumnName("sUsuarioActualizacion");
            entity.Property(e => e.SUsuarioIngreso)
                .HasMaxLength(15)
                .HasColumnName("sUsuarioIngreso");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
