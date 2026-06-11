var table = $('#tblDetalleDefiniciones').DataTable({});
var iRow;
var rowIndexSelected;
var data;

$(document).ready(function () {

    $('.decimalPar').inputmask({ 'alias': 'decimal', rightAlign: false, 'groupSeparator': '.', 'autoGroup': true });

    var button = document.getElementById("btnEditCabDefinicion");

    button.disabled = !button.disabled;

    $("#txtSelectMotivoDefinicion").on("select2-selecting", function (e) {
        
        console.log(e)
        if (e.val == "NEW") {
            $('#AddCabMotivoParada').modal('show');
        } else {
            document.getElementById('txtCCiDefinicion').value = e.object.id;
            document.getElementById('txtCDsDefinicion').value = e.object.text;
            button.disabled = false;

            RecuperaSecuenciaDetalle(e.val);

        }
    });

    $("#txtSelectMotivoDefinicion").on('change', function (e) {
        if (e.val == "") {

            document.getElementById('txtCCiDefinicion').value = "";
            document.getElementById('txtCDsMotivoParada').value = "";
            document.getElementById('txtNNuSecuencia').value = 0;
            button.disabled = !button.disabled;

            var table1 = $("#tblDetalleDefiniciones").dataTable();

            if (table1.fnGetData().length > 0) {
                $('#tblDetalleDefiniciones').dataTable().fnClearTable();
            }
        }
    });

    $("#txtSelectAfectaMtvP").on('change', function (e) {
        if (e.val == "") {
            document.getElementById('txtCCiAfectaMtvP').value = null;
        }
    });

})

$('#ExportaPdf').click(function () { ExportaPDF() });
$('#ExportaExcel').click(function () {
    let baseurl = '/MotivoParada/ExportaExcel'
    let txtCCiMtvParada = document.getElementById('txtCCiMtvParada').value;
    let url = baseurl + '?CCiMotivoParada=' + txtCCiMtvParada;
    // url = url + "&CTpReporte=" + sCTpReporte;

    location.href = url;
});

var checkEstado = true;
$('input[type=checkbox]').on('change', function () {
    if ($(this).is(':checked')) {
        checkEstado = $('input[name="chkEstado"]').is(':checked');
    } else {
        checkEstado = false;
    }
});

$('#btnDetalleDefinicion').on('click', function () {
    table = $('#tblDetalleDefiniciones').DataTable().data();
    
    var txtCTpRegistro = document.getElementById('txtCTpRegistro').value;
    var txtNNuSecuencia = document.getElementById('txtNNuSecuencia').value;
    var txtCCiDefinicion = document.getElementById('txtCCiDefinicion').value;
    var txtCDsDefinicion = document.getElementById('txtCDsDefinicion').value;
    var txtCCiDetDefinicion = document.getElementById('txtCCiDetDefinicion').value;
    var txtCDsDetDefinicion = document.getElementById('txtCDsDetDefinicion').value;
    var txtNNuValor = document.getElementById('txtNNuValor').value;
    var txtCTxValor = document.getElementById('txtCTxValor').value;
    var txtCTxCuenta = document.getElementById('txtCTxCuenta').value;

    //var CCeMotivoParada = $('input[name="chkEstado"]').is(':checked')
    var CCeDetDefinicion = "A";
    
    if (txtCCiDetDefinicion == "") {
        swal({
            title: "Cabecera Definición",
            text: "El campo del Detalle de Definiciones, se encuentra vacio.",
            type: "error"
        });
        return;
    }
    if (txtCDsDetDefinicion == "") {
        swal({
            title: "Cabecera Definición",
            text: "El campo del Descripción de Definiciones, se encuentra vacio.",
            type: "error"
        });
        return;
    }
    if (checkEstado == false) {
        CCeDetDefinicion = "I";
    }
     
    GrabaRegistroDet(txtCTpRegistro, txtCCiDefinicion, txtCDsDefinicion, txtCCiDetDefinicion,
        txtCDsDetDefinicion, txtNNuValor, txtCTxValor, txtCTxCuenta, CCeDetDefinicion, txtNNuSecuencia);

});

$('#btnEditCabDefinicion').on('click', function () {
    var txtCCiDefinicion = document.getElementById("txtCCiDefinicion").value;

    $.ajax(
        {
            cache: false,
            type: 'GET',
            url: "/CabDefiniciones/EditCabDefiniciones",
            data: { CCiDefinicion: txtCCiDefinicion},
            success: function (data) {
                $("#divEditarCabeceraDefinicion").html('');
                $("#divEditarCabeceraDefinicion").html(data);
            },
            error: function (xhr) {
                return false;
            },
            complete: function () {
            },
            beforeSend: function () {
            }
        });

});

$('#btnBusqueda').click(function () {

    var txtCCiDefinicion = document.getElementById("txtCCiDefinicion").value;

    if (txtCCiDefinicion == "") {
        swal({
            title: "Motivos Parada Máquina",
            text: "El campo de Definición, se encuenta vacio.",
            type: "error"
        });
        return false;
    }

    $('#tblDetalleDefiniciones').dataTable().fnClearTable();

    GeneraDetConsulta(txtCCiDefinicion);


});

$('#txtSelectMotivoDefinicion').select2({
    width: '80%', allowClear: true,
    // minimumInputLength: 3,
    placeholder: "Motivo Definición",

    ajax: {
        url: '/CabDefiniciones/GetDefiniciones',
        dataType: 'json',

        data: function (term, page) {
            return {
                CCiDefinicion: term, // search term
            };
        },
        results: function (data, page) { // parse the results into the format expected by Select2.
            // since we are using custom formatting functions we do not need to alter the remote JSON data
            return { results: data.items };
        },
        cache: true
    },
    dropdownCssClass: "bigdrop", // apply css that makes the dropdown taller
    escapeMarkup: function (m) { return m; } // we do not want to escape markup since we are displaying html in results
});

$('#UpdateDetMotivoParada').on('hidden.bs.modal', function (event) {
    var table = $('#tblDetalleDefiniciones').DataTable();
    var CCiMotivoParada = data.CCiMotivoParada;

    table
        .row(iRow)
        .draw();
    table.ajax.reload;

    GeneraDetConsulta(CCiMotivoParada);
});

function ExportaPDF() {
    // var baseurl = '@Url.Action("ExportaPDF","MotivoParada")';
    let baseurl = '/MotivoParada/ExportaPDF'
    let txtCCiMtvParada = document.getElementById('txtCCiMtvParada').value;
    let url = baseurl + '?CCiMotivoParada=' + txtCCiMtvParada;
    // url = url + "&CTpReporte=" + sCTpReporte;

    location.href = url;
}

function inicializarTablaGeneral(table) {
    $(table).dataTable({
        autoWidth: true,
        searching: true,
        paging: true,
        pagingType: "full_numbers",
        lengthMenu: [[10, 15, 20, -1], [10, 15, 20, "Todos"]],
        language: {
            sProcessing: "Procesando...",
            sLengthMenu: "_MENU_ registros por página",
            sZeroRecords: "No hay registros para mostrar",
            sEmptyTable: "No hay registros para mostrar",
            sInfo: "_END_ de _TOTAL_ registros",
            sInfoEmpty: "Mostrando 0 registros",
            sInfoFiltered: "(filtrado de un total de _MAX_ registros)",
            sSearch: "Buscar:",
            sInfoThousands: ",",
            sLoadingRecords: "Cargando...",
            oPaginate: {
                sFirst: "<<",
                sLast: ">>",
                sNext: ">",
                sPrevious: "<"
            },
            oAria: {
                sSortAscending: ": Activar para ordenar la columna de manera ascendente",
                sSortDescending: ": Activar para ordenar la columna de manera descendente"
            }
        }
    });
}

function GeneraDetConsulta(txtCCiDefinicion) {
  
    $.ajax(
        {
            cache: false,
            type: "GET",
            url: "/CabDefiniciones/ConsultaDetDefiniciones",
            data: { CCiDefinicion: txtCCiDefinicion},            
            success: function (data) {
                $("#divListaDefiniciones").html("");
                $("#divListaDefiniciones").html(data);
            },
            error: function (xhr) {
                swal("Definiciones", "Error", "info");
                return false;
            },
            complete: function () {
            },
            beforeSend: function () {
            }
        });
}

function abrirModalEditarDefinicion(parametro) {
    $.ajax(
        {
            cache: false,
            type: 'GET',
            url: "/CabDefiniciones/EditarDetalleDefinicion",
            data: parametro,
            success: function (data) {
                $("#divEditarDetalleDefinicion").html('');
                $("#divEditarDetalleDefinicion").html(data);
            },
            error: function (xhr) {
                alert(xhr);
                return false;
            },
            complete: function () {
            },
            beforeSend: function () {
            }
        });
}

function abrirModalAgregarDefinicion(parametro) {
    var Edit = $.ajax({
        type: 'GET',
        url: "/CabDefiniciones/AgregarDetalleDefinicion",
        data: parametro,
        dataType: 'html'
    });

    Edit.done(function (response) {
        $('.table-placeholder2').html(response);
        $('#ModalEditarDetalleDefinicion').modal('show');
    });
}

function GrabaRegistroDet(txtCTpRegistro, txtCCiDefinicion, txtCDsDefinicion, txtCCiDetDefinicion,
    txtCDsDetDefinicion, txtNNuValor, txtCTxValor, txtCTxCuenta, txtCCeDetDefinicion, txtNNuSecuencia) {
   
    var sText = 'Esta seguro que desea registrar ' + txtCDsDetDefinicion + ' - ' + txtCCiDetDefinicion
    sText = sText + ' en: ' + txtCCiDefinicion + '?';
    
    if (txtNNuValor === null || txtNNuValor === '') {
        txtNNuValor = "0";
    }

    var NNuValor = parseFloat(txtNNuValor.replace(',', '.').replace(' ', ''));

    var model = {
        Registro: txtCTpRegistro,
        CCiCabDefinicion: txtCCiDefinicion,
        CCiDetDefinicion: txtCCiDetDefinicion,
        NNuSecuencia: parseInt(txtNNuSecuencia),
        CDsDetDefinicion: txtCDsDetDefinicion,
        NNuValor: NNuValor,
        CTxValor: txtCTxValor,
        CTxCuenta: txtCTxCuenta,
        CCeDetDefinicion: txtCCeDetDefinicion,
    }

    var button = document.getElementById("btnEditCabDefinicion");
    button.disabled = !button.disabled;

    swal({
        title: "Detalle Definiciones",
        text: sText,
        type: "info",
        showCancelButton: true,
        closeOnConfirm: false,
        showLoaderOnConfirm: true
    }, function (isConfirm) {
        if (isConfirm) {
            $.ajax({
                type: "POST",
                url: "/CabDefiniciones/GrabarDetDefincion/",
                data: model,
                //contentType: "application/json; charset=utf-8",
                //dataType: "json",
                success: function (data) {

                    if (data.bResultado === false) {
                        swal("error", data.Message, "error");
                        return;
                    }

                    swal("Exito", "Datos Grabados Correctamente", "success");

                    $('#txtSelectMotivoDefinicion').select2('data', { id: txtCCiDefinicion, text: txtCDsDefinicion });

                    document.getElementById('txtCCiDetDefinicion').value = "";
                    document.getElementById('txtCDsDetDefinicion').value = "";
                    document.getElementById('txtNNuValor').value = "";
                    document.getElementById('txtCTxCuenta').value = "";
                    document.getElementById('txtCTxCuenta').value = "";
                    document.getElementById('txtCTxValor').value = "";

                    $("#divListaDefiniciones").html('');
                    $("#divListaDefiniciones").html(data);
                    button.disabled = !button.disabled;
                    RecuperaSecuenciaDetalle(txtCCiDefinicion);
                    document.getElementById('txtNNuSecuencia').value = parseInt(data.SecMax) + 1;
                    //GeneraDetConsulta(txtCCiDefinicion);
                },
                error: function (xhr) {
                    swal("error", xhr.statusText, "error");
                } 
            });
        }

    });
}

// Esto busca para el modal de cabecera
function GrabaRegistrosCabModalDefiniciones(CTpRegistro) {
    var CCiDefinicionModal = document.getElementById("CCiDefinicion").value;
    var CDsDefinicionModal = document.getElementById("CDsDefinicion").value;
    var CCeMotivoParada = $("input[id='chkEstadoModal']").prop("checked");
    var CDsCCeMotivoParada = "A";

    if (CCeMotivoParada == false) {
        CDsCCeMotivoParada = "I";
    }

    if (CCiDefinicionModal === "") {
        swal("error", "Ingrese Código de cabecera", "error");
        return;
    }
    if (CDsDefinicionModal === "") {
        swal("error", "Ingrese descripción", "error");
        return;
    }


    $(document).ready(function () {
        $.ajax({
            method: "POST",
            url: "/CabDefiniciones/GrabaRegistrosCab/",
            data: {
                CTpRegistro: CTpRegistro,
                CCiDefinicion: CCiDefinicionModal,
                CDsDefinicion: CDsDefinicionModal,
                CCeDefinicon: CDsCCeMotivoParada,
            }
        }).done(function (msg) {
            if (msg.bResultado) {
                toastr.success(msg.Message, 'Plapasa - Prometeo');

                document.getElementById("CCiDefinicion").value = null;
                document.getElementById("CDsDefinicion").value = null;

                $('#AddCabMotivoParada').modal('hide');

                $('#txtSelectMotivoDefinicion').select2('data', { id: CCiDefinicionModal, text: CDsDefinicionModal });
                document.getElementById('txtCCiDefinicion').value = CCiDefinicionModal;
                document.getElementById('txtCDsDefinicion').value = CDsDefinicionModal;

                if (CTpRegistro == "I") {
                    document.getElementById('txtNNuSecuencia').value = 1;
                }

                document.getElementById("btnEditCabDefinicion").disabled = false;

                $("#btnCerrarModalCabecera").click();

            } else {
                toastr.error(msg.Message, 'Plapasa - Prometeo');
            }
        });
    });
}


function RecuperaSecuenciaDetalle(CCiMotivoParada) {
    $(document).ready(function () {
        $.ajax({
            method: "GET",
            url: "/CabDefiniciones/RecuperaSecuenciaDetalle/",
            data: {
                CCiMotivoParada: CCiMotivoParada
            }
        }).done(function (data) {
            document.getElementById('txtNNuSecuencia').value = parseInt(data.SecMax) + 1;
        });
    });
}