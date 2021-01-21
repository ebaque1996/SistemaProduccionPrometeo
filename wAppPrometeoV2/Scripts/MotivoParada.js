var table = $('#tblPrDetMotivoParada').DataTable({});
var iRow;
var rowIndexSelected;
var data; 

$(document).ready(function () {
   
    var button = document.getElementById("btnEditCabMtvParada");

    let CTpMotivoParada = document.getElementById('CTpMotivoParada');

    $("#optProgramadasModal").prop('checked', false);
    $("#optNoProgramadasModal").prop('checked', false);
    $("#optEventualesModal").prop('checked', false);

    button.disabled = !button.disabled;

   
    switch (CTpMotivoParada) {
        case "PP": console.log("asdasd"); $("#optProgramadasModal").prop('checked', true); break;
        case "NP": $("#optNoProgramadasModal").prop('checked', true); break;
        case "EV": $("#optEventualesModal").prop('checked', true); break;
    }


    $("#txtSelectMotivoParada").on("select2-selecting", function (e) {
        if (e.val == "NEW") {
            $('#AddCabMotivoParada').modal('show');
        } else {
            document.getElementById('txtCCiMtvParada').value = e.val;
            document.getElementById('txtCDsMotivoParada').value = e.object.text;
            button.disabled = false;

            RecuperaSecuenciaDetalle(e.val);

        }
    });

    $("#txtSelectMotivoParada").on('change', function (e) {
        if (e.val == "") {

            document.getElementById('txtCCiMtvParada').value = "";
            document.getElementById('txtCDsMotivoParada').value = "";
            document.getElementById('txtNNuSecuencia').value = 0;
            button.disabled = !button.disabled;

            var table1 = $("#tblPrDetMotivoParada").dataTable();

            if (table1.fnGetData().length>0) {
                $('#tblPrDetMotivoParada').dataTable().fnClearTable();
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




$('#btnAddDetMotivo').on('click', function () {

    table = $('#tblPrDetMotivoParada').DataTable().data();

    var txtCTpRegistro = document.getElementById('txtCTpRegistro').value;
    var txtNNuSecuencia = document.getElementById('txtNNuSecuencia').value;
    var txtCCiMtvParada = document.getElementById('txtCCiMtvParada').value;
    var txtCDsMotivoParada = document.getElementById('txtCDsMotivoParada').value;
    var txtCCiDetParada = document.getElementById('txtCCiDetMotivoParada').value;
    var txtCDsDetMotivoParada = document.getElementById('txtCDsDetMotivoParada').value;
   
 
    var CCeMotivoParada = $('input[name="chkEstado"]').is(':checked')
    var CDsCCeMotivoParada= "A";

    if (txtCCiDetParada == "") {
        swal({
            title: "Motivos Parada Máquina",
            text: "El campo del Detalle Motivos Parada , se encuenta vacio.",
            type: "error"
        });
        return false;
    }
    if (CCeMotivoParada == false) {
        CDsCCeMotivoParada = "I";
    }

    var Opt = document.getElementsByName('optCTpfectaMotivo');
    var txtCTpMotivoParada = "";
    for (var i = 0, length = Opt.length; i < length; i++) {
        if (Opt[i].checked) {
            txtCTpMotivoParada = Opt[i].value;
            break;
        }
    }

    GrabaRegistroDet(txtCTpRegistro, txtCCiMtvParada,txtCDsMotivoParada, txtCCiDetParada
        , txtCDsDetMotivoParada, CDsCCeMotivoParada, txtCTpMotivoParada, txtNNuSecuencia);

    //txtCDsDetMotivoParada
    
   
    
});

$('#btnEditCabMtvParada').on('click', function () {

    var txtCCiMtvParada = document.getElementById("txtCCiMtvParada").value;

    var jsonCad = "{'CCiMotivoParada':'" + txtCCiMtvParada + "'";
    jsonCad = jsonCad + "}";


    $.ajax({
        type: 'GET',
        url: "/MotivoParada/EditCabMtvoParada",
        data: { CCiMotivoParada: txtCCiMtvParada },
        dataType: 'html',
        error: function (xhr, result, status) {
            alert('pilas ' + xhr.statusText + ' ' + xhr.responseText + ' ' + xhr.status);
        }
    }).done(function (response) {
        $('.table-placeholder2').html(data);
        $('#UpdateMotivoParada').modal('show');
    });

    //var Edit = $.ajax({
    //    type: 'GET',
    //    url: "/MotivoParada/EditCabMtvoParada",
    //    data: { CCiMotivoParada: txtCCiMtvParada },
    //    dataType: 'html',
    //});

    //Edit.done(function (data) {
    //    $('.table-placeholder2').html(data);
    //    $('#UpdateMotivoParada').modal('show');
    //});
});

$('#btnEditCabMtvParada').click(function () {
    var txtCCiMtvParada = document.getElementById("txtCCiMtvParada").value;
    var jsonCad = "{'CCiMotivoParada':'" + txtCCiMtvParada + "'";
    jsonCad = jsonCad + "}";


    $.ajax({
        type: 'GET',
        url: "/MotivoParada/EditCabMtvoParada",
        data: { CCiMotivoParada: txtCCiMtvParada },
        dataType: 'html',
    }).done(function (response) {
        $('.CabMotivoParada').html(response);
        $('#UpdateMotivoParada').modal('show');
    });

});

$('#btnBusqueda').click(function () {

    var txtCCiMtvParada = document.getElementById("txtCCiMtvParada").value;

    if (txtCCiMtvParada == "") {
        swal({
            title: "Motivos Parada Máquina",
            text: "El campo de Motivo Parada Máquina, se encuenta vacio.",
            type: "error"
        });
        return false;
    }

    $('#tblPrDetMotivoParada').dataTable().fnClearTable();

    GeneraDetConsulta(txtCCiMtvParada);

    
});

$('#txtSelectAfectaMtvP').select2({
    width: '80%', allowClear: true,
    placeholder: "Afecta Parada Máquina",

    ajax: {
        url: '/MotivoParada/GetAfectaParadaMaquina',
        dataType: 'json',

        data: function (term, page) {
            return {
                CCiMotivoParada: term, // search term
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

$('#txtSelectMotivoParada').select2({
    width: '80%', allowClear: true,
    // minimumInputLength: 3,
    placeholder: "Motivo Parada Maquina",

    ajax: {
        url: '/MotivoParada/GetMtvParadaMaq',
        dataType: 'json',

        data: function (term, page) {
            return {
                CCiMotivoParada: term, // search term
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

table.on('click', '.btnEditDetMtvParada', function () {
   
    var table = $('#tblPrDetMotivoParada').DataTable();
    data = table.row($(this).parents('tr')).data();
    var newData = new Array();

    var CCiMotivoParada = data.CCiMotivoParada;
    var CCiDetMotivoParada = data.CCiDetMotivoParada;

    newData.push(data);
    var myJsonData = { detOrdens: newData };
    var jsonCad = "{'CCiMotivoParada':'" + data.CCiMotivoParada + "'"
    var jsonCad = jsonCad + ", 'CCiDetMotivoParada':'" + data.CCiDetMotivoParada + "'"
    jsonCad = jsonCad + "}"
    

    var Edit = $.ajax({
        type: 'GET',
        url: "/MotivoParada/ConsultaDetMotivoParada",
        data: {
            CCiMotivoParada: data.CCiMotivoParada
            , CCiDetMotivoParada: data.CCiDetMotivoParada
        },
        dataType: 'html'
    });
    
    Edit.done(function (response) {
        $('.table-placeholder2').html(response);
        $('#UpdateDetMotivoParada').modal('show');
    });

    Edit.fail(function () {
        alert("error");
    });


    rowIndexSelected = $(this).closest('tr').index();
    iRow = $(this).parents('tr');

    table
        .row($(this).parents('tr'))
        .draw();
    table.ajax.reload;

    GeneraDetConsulta(CCiMotivoParada);
});



$('#UpdateDetMotivoParada').on('hidden.bs.modal', function (event) {
    var table = $('#tblPrDetMotivoParada').DataTable();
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

function GeneraDetConsulta(txtCCiMtvParada)
{
    var jsonCad = "{'CCiMotivoParada':'" + txtCCiMtvParada + "'";
    jsonCad = jsonCad + "}";

    var jdata;
    var table1 = $("#tblPrDetMotivoParada").dataTable();

    $.ajax({
        type: "POST",
        url: "/MotivoParada/ConsultaDetMotivoParada",
        data: jsonCad,
        contentType: "application/json; charset=utf-8",
        dataType: "json",

        error: function (xhr, result, status) {
            alert('pilas ' + xhr.statusText + ' ' + xhr.responseText + ' ' + xhr.status);
        }
    }).done(function (result) {
        document.getElementById('txtNNuSecuencia').value = parseInt( result.NNuSecuenciaMax);

        jdata = result.items

        if (result.items.length == 0) {
            swal({
                title: "Motivos Parada",
                text: "No existen registros",
                type: "info"
            });
            return false;
        }

        table1.fnDestroy();


        table1 = $('#tblPrDetMotivoParada').dataTable({
            orderable: false,
            rowReorder: false,
            retrieve: true,
            searching: true,
            scrollY: true,
            scrollX: false,
            scrollCollapse: false,
            fixedColumns: false,
            paging: false,
            select: { style: 'single' },

            "data": result.items,
            dom: 'B<"clear">lfrtip',
            "language": {
                "decimal": ".",
                "thousands": ","
            },

            //buttons: [
            //    {
            //        extend: 'excel',
            //        text: 'Exportar Excel',
            //        class: 'exportExcel',
            //        filename: filename,
            //        title: titleName,
            //        exportOptions: {
            //            columns: [1, 2, 3, 4],
            //            modifier: { page: 'all' }
            //        }
            //    }
            //],

            responsive: true,
            "columns": [
                {
                    "render": function (data, type, row) {
                        var value = row.CCiMotivoScrap + '|' + row.CCiDetMotivoScrap;
                        var sCad = '<button type="button" class="btn btn-info btn-sm btnEditDetMtvParada"> ';
                        sCad = sCad + '<i class="fa fas fa-edit" aria - hidden="true" ></i >';
                        sCad = sCad + '</button>';
                        return sCad;
                    }
                    , orderable: false, "width": "5%"
                },
                { "data": "CCiMotivoParada", "className": 'CCiMotivoParada', "title": "Cod. Motivo", sorderable: false, "width": "5%" },
                { "data": "CCiDetMotivoParada", "className": 'CCiDetMotivoParada', "title": "Cod. Det Motivo", orderable: false, "width": "5%" },
                { "data": "CDsDetMotivoParada", "className": 'CDsDetMotivoParada', "title": "Desc. Det Motivo Parada", orderable: false, "width": "5%" },
                {
                    "data": "CTpDetAfectaMotivo", "title": "Efecta",
                    "render": function (data, type, row) {
                        var value = row.CTpDetAfectaMotivo;
                        var texto = "";

                        if (value == "MAQ") { texto = "Máquina"; }
                        if (value == "MOL") { texto = "Molde"; }
                        return texto;
                    }, orderable: false, "width": "5%"
 

                },
                {
                    "data": "CCeDetMotivoParada", "title": "Estado",
                    "render": function (data, type, row) {
                        var value = row.CCeDetMotivoParada;
                        var texto = "";

                        if (value == "A") { texto = "Activo"; }
                        if (value == "I") { texto = "Inactivo"; }
                        return texto;
                    }, orderable: false, "width": "5%"
                },
            ]

            , "columnDefs": [
                { "width": "10%", "targets": 0 },
                { "width": "10%", "targets": 1, "visible": false },
                { "width": "10%", "targets": 2 },
                { "width": "5%", "targets": 3 },
                { "width": "5%", "targets": 4 }
            ]

            , fixedColumns: true
            , destroy: false
            , iDisplayLength: 100
        });



        });
}

function GrabaRegistroDet(txtCTpRegistro, txtCCiMtvParada, txtCDsMotivoParada, txtCCiDetParada
    , txtCDsDetMotivoParada, CDsCCeMotivoParada, txtCTpMotivoParada, txtNNuSecuencia
) {

    var jsonCad = "{'CTpRegistro':'" + txtCTpRegistro + "'";
    jsonCad = jsonCad + ", 'CCiMotivoParada': '" + txtCCiMtvParada + "'"
    jsonCad = jsonCad + ", 'CCiDetMotivoParada': '" + txtCCiDetParada + "'"
    jsonCad = jsonCad + ", 'CDsDetMotivoParada': '" + txtCDsDetMotivoParada + "'"
    jsonCad = jsonCad + ", 'CTpDetAfectaMotivo': '" + txtCTpMotivoParada + "'"
    jsonCad = jsonCad + ", 'CCeDetMotivoParada': '" + CDsCCeMotivoParada + "'"
    jsonCad = jsonCad + ", 'NNuSecuencia': " + parseInt(txtNNuSecuencia)
    jsonCad = jsonCad + "}";

   
    var sText = 'Esta seguro que desea registrar ' + txtCCiDetParada + ' - ' + txtCDsDetMotivoParada
    sText = sText + ' en: ' + txtCCiMtvParada + '?';

    var button = document.getElementById("btnEditCabMtvParada");
    button.disabled = !button.disabled;

    swal({
        title: "Motivos Parada Máquina",
        text: sText,
        type: "info",
        showCancelButton: true,
        closeOnConfirm: false,
        showLoaderOnConfirm: true
    }, function (isConfirm) {
        if (isConfirm) {
            $.ajax({
                type: "POST",
                url: "/MotivoParada/GrabaRegistroDetMtvParada/",
                data: jsonCad,
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                error: function (xhr, result, status) {
                    //alert('pilas ' + xhr.statusText + ' ' + xhr.responseText + ' ' + xhr.status);
                    swal("error", xhr.statusText, "error");
                }, success: function (data) {
                    swal("Saved", "Datos Grabados Correctamete", "success");

                    $('#txtSelectMotivoParada').select2('data', { id: txtCCiMtvParada, text: txtCDsMotivoParada });

                   
                    //document.getElementById('txtCCiDetParada').value = txtCCiMtvParada;
                    //document.getElementById('txtCDsMotivoParada').value = txtCDsMotivoParada;
                    document.getElementById('txtNNuSecuencia').value = parseInt(data.SecMax) + 1;

                    document.getElementById('txtCCiDetMotivoParada').value = "";
                    document.getElementById('txtCDsDetMotivoParada').value = "";

                    button.disabled = !button.disabled;

                    GeneraDetConsulta(txtCCiMtvParada);
                }
            });
        }

    });


}

// Esto busca para el modal de cabecera
function GrabaRegistrosCabModal(CTpRegistro) {

    var txtCCiMotivoParada = document.getElementById("txtCCiMotivoParadaModal").value;
    var txtCDsMotivoParada = document.getElementById("txtCDsMotivoParadaModal").value;

    var CCeMotivoParada = $("input[id='chkEstadoModal']").prop("checked");
    // var CTpRegistro = "I";
    var CDsCCeMotivoParada = "A";

    if (CCeMotivoParada == false) {
        CDsCCeMotivoParada = "I";
    }

    var Opt = document.getElementsByName('CTpParadaModal');
    var txtCTpMotivoParada = "";
    for (var i = 0, length = Opt.length; i < length; i++) {
        if (Opt[i].checked) {
            txtCTpMotivoParada = Opt[i].value;
            break;
        }
    }

    $(document).ready(function () {
        $.ajax({
            method: "POST",
            url: "/MotivoParada/GrabaRegistrosCab/",
            data: {
                CTpRegistro: CTpRegistro,
                CCiMotivoParada: txtCCiMotivoParada,
                CDsMotivoParada: txtCDsMotivoParada,
                CTpMotivoParada: txtCTpMotivoParada,
                CCeMotivoParada: CDsCCeMotivoParada
            }
        }).done(function (msg) {
            if (msg.bResultado) 
            {
                toastr.success(msg.Message, 'Plapasa - Prometeo');

                document.getElementById("txtCCiMotivoParadaModal").value = null;
                document.getElementById("txtCDsMotivoParadaModal").value = null;

                $('#AddCabMotivoParada').modal('hide');

                $('#txtSelectMotivoParada').select2('data', { id: txtCCiMotivoParada, text: txtCDsMotivoParada });
                document.getElementById('txtCCiMtvParada').value = txtCCiMotivoParada;
                document.getElementById('txtCDsMotivoParada').value = txtCDsMotivoParada;

                if(CTpRegistro == "I"){
                    document.getElementById('NNuSecuencia').value = 1;
                }


                

                document.getElementById("btnEditMotivoScrap").disabled = true;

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
            url: "/MotivoParada/RecuperaSecuenciaDetalle/",
            data: {
                CCiMotivoParada: CCiMotivoParada
            }
        }).done(function (data) {

            document.getElementById('txtNNuSecuencia').value = parseInt(data.SecMax) + 1;

        });

    });



}



