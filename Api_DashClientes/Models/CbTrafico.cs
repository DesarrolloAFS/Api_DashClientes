using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Api_DashClientes.Models;

/// <summary>
/// InnoDB free: 15360 kB; (`sCveTransfer`) REFER `bd_trafico/cu
/// </summary>
[Table("cb_trafico")]
public partial class CbTrafico
{
    [Key]
    public string SCveTrafico { get; set; } = null!;

    public string ETipoReferencia { get; set; } = null!;

    public string EPedimentoConsolidado { get; set; } = null!;

    public ushort ICveEmbarque { get; set; }

    public uint IConsecutivoOficina { get; set; }

    public string? SCveTransportistaAmericano { get; set; }

    public string? SCveTransportistaMexicano { get; set; }

    public string SCveCliente { get; set; } = null!;

    public string? SCveTransfer { get; set; }

    public string ETipoOperacion { get; set; } = null!;

    public string? SCvePlanta { get; set; }

    public string ETipoCarga { get; set; } = null!;

    public double? ITemperaturaF { get; set; }

    public string ECantidadDiesel { get; set; } = null!;

    public string EConsolidado { get; set; } = null!;

    public string BInBond { get; set; } = null!;

    public string BReexpedicion { get; set; } = null!;

    public string? SNumeroFurgon { get; set; }

    public DateTime? DFechaAviso { get; set; }

    public DateTime? DFechaArribo { get; set; }

    public string? SCveProcedencia { get; set; }

    public string? SCveLineaConsolidadora { get; set; }

    public int? ICveRecinto { get; set; }

    public string? SNumPedido { get; set; }

    public string? SNumTalonIn { get; set; }

    public string? SNumCajaTrailerIn { get; set; }

    public string BFletePagadoAmericano { get; set; } = null!;

    public double IImporteFleteAmericano { get; set; }

    public string? SMarcas { get; set; }

    public string EPesoBruto { get; set; } = null!;

    public double IPesoBruto { get; set; }

    public string EPesoNeto { get; set; } = null!;

    public double? IPesoNeto { get; set; }

    public string? SNumTalonOut { get; set; }

    public string? SNumCajaTrailerOut { get; set; }

    public string BFletePagadoMexicano { get; set; } = null!;

    public double IImporteFleteMexicano { get; set; }

    public string? SNumGuiaHouse { get; set; }

    public string? SSellos1in { get; set; }

    public string? SSellos2in { get; set; }

    public string? SSellos3in { get; set; }

    public string? SSellos1out { get; set; }

    public string? SSellos2out { get; set; }

    public string? SSellos3out { get; set; }

    public DateTime? DFechaLlegadaMercancia { get; set; }

    public DateTime? DFechaCruce { get; set; }

    public DateTime? DFechaPago { get; set; }

    public string EHacenFaltaDocumentos { get; set; } = null!;

    public string? SComentariosGenerales { get; set; }

    public string? SComentariosSolicitudImpuestos { get; set; }

    public string? SComentariosFichaClasificacion { get; set; }

    public string? SDescVideoDigitalizado { get; set; }

    public byte[]? HContenidoVideoDigitalizado { get; set; }

    public string? SNombreArchivoVideo { get; set; }

    public string? STipoArchivoVideo { get; set; }

    public uint? ITamanioArchivoVideo { get; set; }

    public string EMandarCorreoAutomatizado { get; set; } = null!;

    public string? SCuentasCorreoAutomatizadas { get; set; }

    public string? SCveAduana { get; set; }

    public string? SNumPatente { get; set; }

    public ushort? IConsecutivoApoderado { get; set; }

    public string? SNumPedimento { get; set; }

    public string? SCveDocumento { get; set; }

    public string ECveRegimen { get; set; } = null!;

    public string? SCveDestino { get; set; }

    public string? SCveTransporteSalida { get; set; }

    public string? SCveTransporteArribo { get; set; }

    public string? SCveTransporteEntrada { get; set; }

    public double? ITipoCambio { get; set; }

    public string? SNumEntradaRecintoFiscal { get; set; }

    public DateTime? DFechaEntradaRecintoFiscal { get; set; }

    public string? SNumContenedor { get; set; }

    public uint? ICantidadBultosRecibidos { get; set; }

    public string? SDescripcionMercancia { get; set; }

    public uint? SCveBulto { get; set; }

    public string BFaltantes { get; set; } = null!;

    public string BMercanciaDanada { get; set; } = null!;

    public string? SDescImagenDigitalizada { get; set; }

    public byte[]? HContenidoImagenDigitalizada { get; set; }

    public string? SNombreArchivoImagen { get; set; }

    public string? STipoArchivoImagen { get; set; }

    public uint? ITamanioArchivoImagen { get; set; }

    public string BReferenciaAuditada { get; set; } = null!;

    public string BReferenciaConciliada { get; set; } = null!;

    public string BModoAgrupamientoFichaClasificacion { get; set; } = null!;

    public string BModoOrdenamientoFichaClasificacion { get; set; } = null!;

    public DateTime DFechaIngreso { get; set; }

    public string SUsuarioIngreso { get; set; } = null!;

    public string SIpingreso { get; set; } = null!;

    public DateTime? DFechaActualizacion { get; set; }

    public string? SUsuarioActualizacion { get; set; }

    public string? SIpactualizacion { get; set; }

    public string? SReferenciaCliente { get; set; }

    public DateTime? DFechaEntradaOriginal { get; set; }

    public DateTime? DFechaPresentacionOriginal { get; set; }

    public DateTime? DFechaEntradaBuque { get; set; }

    public string? SDescPedimentoDigitalizado { get; set; }

    public byte[]? HContenidoPedimentoDigitalizado { get; set; }

    public string? SNombreArchivoPedimentoDigitalizado { get; set; }

    public string? STipoArchivoPedimentoDigitalizado { get; set; }

    public uint? ITamanioArchivoPedimentoDigitalizado { get; set; }

    public DateTime? DFechaSolicitaTransporte { get; set; }

    public DateTime? DFechaPosicionaTransporte { get; set; }

    public string? SCvePaisDestino { get; set; }

    public string BPedimentoValidadoFirmaElectronica { get; set; } = null!;

    public ulong? IConsecutivoCertificadoBaseSagarpa { get; set; }

    public string? SCvePrevalidador { get; set; }

    public string? SFirmaElectronica { get; set; }

    public string? SRfcsociedad { get; set; }

    public string? SNumeroInBondIn { get; set; }

    public DateTime? DFechaVencimientoInBondIn { get; set; }

    public string? SAgenteAduanalAmericanoInBondIn { get; set; }

    public string? SNumeroInBondOut { get; set; }

    public DateTime? DFechaVencimientoInBondOut { get; set; }

    public string EColorSemaforo { get; set; } = null!;

    public ulong? IConsecutivoBuque { get; set; }

    public string? SCveCorresponsal { get; set; }

    public string? SCveEmpleado { get; set; }

    public int? IConsecutivoEdespacho { get; set; }

    public string? SCveEstatusEdespacho { get; set; }

    public string BIncluirPermisosPartidaAgrupacion { get; set; } = null!;

    public string BIncluirIdenticadoresPartidaAgrupacion { get; set; } = null!;

    public string? SCveAduanaEs { get; set; }

    public string BBaseGravableSolicitudImpuestos { get; set; } = null!;

    public string? ETipoPeriodoConsolidado { get; set; }
}
