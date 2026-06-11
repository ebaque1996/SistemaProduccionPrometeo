
var NNuIdMolinoNC;
var date = new Date();
date.setDate(date.getDate());
$("#txtFechaIni").val(moment(date).format('YYYY-MM-DD'));
$("#txtFechaFin").val(moment(date).format('YYYY-MM-DD'));


function nuevoNC() {
    $("#txtSelectNC").select2("val", "");
    $('#txtSelectNC').select2('enable');
    $('#txtSaldo').val("");
    $('#tblMolinoKgPlantaNC').DataTable().clear().draw();
    $('#tblMolinoKgPlantaNCInf').DataTable().clear().draw();
    $("#btnActualizarNC").hide();
    $("#btnGrabarNC").show();
}

function nuevoOF() {
    $("#txtSelectOFArt").select2("val", "");
    $('#txtSelectOFArt').select2('enable');
    $('#txtSaldo').val("");
    $('#tblMolinoKgPlantaOF').DataTable().clear().draw();
    $('#tblMolinoKgPlantaOFInf').DataTable().clear().draw();
    $("#btnActualizarOF").hide();
    $("#btnGrabarOF").show();
}

$('#btnNuevoNC').on('click', function () { nuevoNC(); });
$('#btnNuevoOF').on('click', function () { nuevoOF(); });

var NNuIdMolinoPan;
$("#btnActualizarNCOF").hide();

$('#btnNuevoNCOF').on('click', function () { nuevoNCOF(); });

function nuevoNCOF() {
    $("#txtDocNumNCOF").select2("val", "");
    $('#txtDocNumNCOF').select2('enable');
    //$('#txtSaldo').val("");
    $('#tblMolinoKgPlantaNCOF').DataTable().clear().draw();
    $('#tblMolinoKgPlantaNCOFInf').DataTable().clear().draw();
    $("#btnActualizarNCOF").hide();
    $("#btnGrabarNCOF").show();
}

$('#txtDocNumNCOF').select2({
    width: '100%',
    allowClear: true,
    minimumInputLength: 3,
    placeholder: "Seleccione DocNum",

    ajax: {
        url: '/Molino/GetNCOF',
        dataType: 'json',

        data: function (term, page) {
            return {
                search: term,
                //cerr: document.getElementById("cboxCons").checked // search term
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

$("#txtDocNumNCOF").on("select2-selecting", function (e) {
    debugger
    NNuIdMolinoPan = e.object.NNuIdMolinoPan;
    console.log(e.object);
});

$('#txtDocNumNCOF').on("change", function (e) {
    debugger
    if (e.val === "") {
        document.getElementById('txtDocNumNCOF').value = "";
        NNuIdMolinoPan = "";
    }
});

$("#btnConsultarNCOF").click(function () {
    var fechaInicio = moment($("#txtFechaIni").val()).format('YYYY-MM-DD');
    //var fechaFin = moment($("#txtFechaFin").val()).format('YYYY-MM-DD');
    var fechaFin = moment($("#txtFechaFin").val()).format('YYYY-MM-DD') + ' ' + '23:59:59';
    var docNum = $("#txtDocNumNCOF").val() == "" ? 0 : $("#txtDocNumNCOF").val();
    
    CargarDetalleNCOF(fechaInicio, fechaFin, docNum);
});

function CargarDetalleNCOF(fechaInicio, fechaFin, docNum) {

    if (fechaInicio > fechaFin) {
        return swal("Error", "Fecha de Inicio mayor a Fecha Fin!!!", "error");
    }

    $.ajax({
        type: "GET",
        url: "/Molino/ConsultarMolKgPlantaNCOF",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        data: {
            DFxInicio: fechaInicio,
            DFxFin: fechaFin,
            DocNum: docNum
        },
        error: function (xhr, result, status) {
            alert('pilas ' + xhr.statusText + ' ' + xhr.responseText + ' ' + xhr.status);
            console.log(xhr.statusText);
            console.log(xhr.responseText);
            console.log(xhr.status);
        }
    }).done(function (result) {
        $("#btnGrabarNCOF").show();
        $("#btnActualizarNCOF").hide();
        cargarDatosMolKgPlantaNCOF(result.items);
    });

    $.ajax({
        type: "GET",
        url: "/Molino/ConsultarMolKgPlantaNCOFInf",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        data: {
            DFxInicio: fechaInicio,
            DFxFin: fechaFin,
        },
        error: function (xhr, result, status) {
            alert('pilas ' + xhr.statusText + ' ' + xhr.responseText + ' ' + xhr.status);
            console.log(xhr.statusText);
            console.log(xhr.responseText);
            console.log(xhr.status);
        }
    }).done(function (result) {
        cargarDatosMolKgPlantaNCOFIng(result.items);
    });
}

function cargarDatosMolKgPlantaNCOFIng(detsOF) {

    $('#tblMolinoKgPlantaNCOFInf').DataTable().destroy();

    $('#tblMolinoKgPlantaNCOFInf').DataTable({
        "autoWidth": false,
        "orderable": false,
        "paging": true,
        retrieve: true,
        searching: true,
        fixedColumns: true,
        paging: true,
        "data": detsOF,
        "buttons": [
            'selectAll',
            'selectNone'
        ],
        language: {
            buttons: {
                selectAll: "Select all items",
                selectNone: "Select none"
            }
        },
        "data": detsOF,
        "columns": [
            { "data": "NNuIdMolinoPand", "className": 'text-center', "title": "NNuIdMolinoPand", "orderable": false, visible: false },
            { "data": "NNuIdMolino", "className": 'text-center', "title": "IdMolino", "orderable": false },
            {
                "title": "Fecha Prod.", "className": 'text-center', "render": function (data, type, row) {
                    var sCad = "No Registrada";
                    if (row.DFxFechaProduccion !== null) {
                        sCad = moment(row.DFxProduccion).format('YYYY-MM-DD');
                    }
                    return sCad;
                }
            },
            {
                "title": "Fecha Doc.", "className": 'text-center', "render": function (data, type, row) {
                    var sCad = "No Registrada";
                    if (row.DFxFechaProduccion !== null) {
                        sCad = moment(row.DFxDocumento).format('YYYY-MM-DD');
                    }
                    return sCad;
                }
            },
            {
                "data": "KgMolBMP", "className": 'text-center', "title": "Kg Molino BMP", "orderable": false
                , "render": function (data, type, row) {
                    return `<span"> ${row.NVtKgMolino}</span>`;
                }
            },
            {
                "data": "KgMolPlanta", "className": 'text-center', "title": "KG Molino Planta", "orderable": false
                , "render": function (data, type, row) {
                    return `<span"> ${row.NVtKgPlanta}</span>`;
                }
            },
            {
                "className": 'text-center', "title": "", "width": "5%", "orderable": false
                , "render": function (data, type, row) {
                    return '<button type="button" class="btn btn-primary btn-sm btnEditarNCOF"><i class="glyphicon glyphicon-pencil" aria - hidden="true" ></i ></button>';
                }
            },
        ]
    });
}

$('#btnSelectTodo').click(function () {
    var table1 = $('#tblMolinoKgPlantaNCOF').DataTable();
    var data = table1.rows().data().toArray();
    for (var i = 0; i < data.length; i++) {
        table1.row(i).nodes().to$().addClass('selected');
    }
});

$('#btnEliminarSeleccion').click(function () {
    var table1 = $('#tblMolinoKgPlantaNCOF').DataTable();
    table1.rows().deselect();
});

$('#tblMolinoKgPlantaNCOFInf').on('click', '.btnEditarNCOF', function () {
    var table = $('#tblMolinoKgPlantaNCOFInf').DataTable();
    data = table.row($(this).parents('tr')).data();

    $.ajax({
        type: "GET",
        url: "/Molino/ConsultarMolKgPlantaNCOFDet",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        data: {
            NNuIdMolino: data.NNuIdMolino,
            NNuIdMolinoPand: data.NNuIdMolinoPand,
            DFxInicio: moment(data.DFxProduccion).format('YYYY-MM-DD'),
            DFxFin: moment(data.DFxProduccion).format('YYYY-MM-DD')

        },
        error: function (xhr, result, status) {
            alert('pilas ' + xhr.statusText + ' ' + xhr.responseText + ' ' + xhr.status);
            console.log(xhr.statusText);
            console.log(xhr.responseText);
            console.log(xhr.status);
        }
    }).done(function (result) {
            $("#btnActualizarNCOF").show();
            $("#btnGrabarNCOF").hide();
        cargarDatosMolKgPlantaNCOF(result.items);
    });
});

//var table = $('#tblMolinoKgPlantaNCOF').DataTable({});

//table.on('select.dt', function (e, dt, type, indexes) {

//    var table1 = $('#tblMolinoKgPlantaNCOF').DataTable();
//    var data = table1.rows(".selected").data().toArray();
//    console.log(data);
//    debugger

//    for (var i in data) {
//        if (data[i].NNuKgMolino === 2) {
//            e.preventDefault();
//            $('#tblMolinoKgPlantaNCOF').each(function () { $(this).find('tr:even').addClass('primary'); });
//            table1.row(i).deselect();
//        }
//    }

//});

function cargarDatosMolKgPlantaNCOF(detsOF) {
    console.log(detsOF);

    $('#tblMolinoKgPlantaNCOF').DataTable().destroy();

    $('#tblMolinoKgPlantaNCOF').DataTable({
        //retrieve: true,        
        //"scrollY": true,
        "scrollX": true,
        "scrollCollapse": false,
        //"orderable": false,
        "searching": true,
        //"fixedColumns": true,
        "paging": true,
        "select": { style: 'multi', selector: 'td:first-child' },
        "buttons": [
            'selectAll',
            'selectNone'
        ],
        "language": {
            "url": "//cdn.datatables.net/plug-ins/9dcbecd42ad/i18n/Spanish.json"
        },
        "data": detsOF,
        "columns": [
            { "data": "InsertUpdate", "className": 'text-center', "title": "InsertUpdate", visible: false, "width": "2%" },            
            { "data": "NNuIdOF", "className": 'text-center', "title": "NNuIdOF", visible: false, "width": "2%" },
            { "data": "NNuIdRecibo", "className": 'text-center', "title": "NNuIdRecibo", visible: false, "width": "2%" },
            { "data": "CTpOrigen", "className": 'text-center', "title": "CTpOrigen", visible: false, "width": "2%" },
            { "data": "CCiTurno", "className": 'text-center', "title": "CCiTurno", visible: false, "width": "2%" },
            { "data": "CCiModTurno", "className": 'text-center', "title": "CCiModTurno", visible: false, "width": "2%" },            
            { "data": "NNuSecuenciaUMal", "className": 'text-center', "title": "NNuSecuenciaUMal", visible: false, "width": "2%" },    
            {
                "title": "Fecha Producción", "className": 'text-center', visible: false, "width": "5%", "render": function (data, type, row) {
                    var sCad = "No Registrada";
                    if (row.DFxFechaProduccion !== null) {
                        sCad = moment(row.DFxProduccion).format('YYYY-MM-DD');
                    }
                    return sCad;
                }
            },
            { "data": "NNuIdMolinoPand", "className": 'text-center', "title": "IdMolinoPand", "orderable": false, "width": "2%" },
            { "data": "NNuSecuencia", "className": 'text-center', "title": "Sec.", "orderable": false, "width": "2%" },
            { "data": "DocNum", "className": 'text-center', "title": "DocNum", "orderable": false, "width": "2%" },
            { "data": "ItemCode", "className": 'text-center NNuKgMolino', "title": "ItemCode", "orderable": false, "width": "5%" },
            { "data": "ItemName", "className": 'text-center', "title": "ItemName", "orderable": false },
            { "data": "NNuCantidad", "className": 'text-center', "title": "U. Molino", "orderable": false, "width": "2%" },
            { "data": "CDsCausa", "className": 'text-center', "title": "Causa", "orderable": false },
            {
                "data": "NNuSaldosUM", "className": 'text-center', "title": "Saldo"
                , "render": function (data, type, row) {
                    return `<span"> ${row.NNuSaldosUM}</span>`;
                }
            },
            {
                "className": 'text-center', "title": "U. Moler", "orderable": false, "width": "2%"
                , "render": function (data, type, row) {
                    $(".decimal").inputmask('Regex', { regex: "^[0-9]{1,6}(\\.\\d{1,4})?$" });
                    return '<input type="text" size="10" class="form-control NNuUnidadesMoler decimal" autocomplete="off" value = "' + row.NNuUnidadesMoler + '" />';
                }
            },
            {
                "className": 'text-center', "title": "Kg Unid. BPT", "orderable": false, "width": "2%"
                , "render": function (data, type, row) {
                    $(".decimal").inputmask('Regex', { regex: "^[0-9]{1,6}(\\.\\d{1,4})?$" });
                    return '<input type="text" size="10" class="form-control NNuKilosUMalas decimal" autocomplete="off" value = "' + row.NNuKilosUMalas + '" />';
                }
            },
            {
                "className": 'text-center', "title": "Kg Molido", "orderable": false, "width": "2%"
                ,"render": function (data, type, row) {
                    $(".decimal").inputmask('Regex', { regex: "^[0-9]{1,6}(\\.\\d{1,4})?$" });
                    return '<input type="text" size="10" class="form-control NNuKgMolino decimal" autocomplete="off" value = "' + row.NNuKgMolino + '" />';
                }
            },
            {
                "className": 'text-center', "title": "Kg Mol. Planta", "orderable": false, "width": "2%"
                , "render": function (data, type, row) {
                    $(".decimal").inputmask('Regex', { regex: "^[0-9]{1,6}(\\.\\d{1,4})?$" });
                    return '<input type="text" size="10" class="form-control NNuKgPlanta decimal" autocomplete="off" value = "' + row.NNuKgPlanta + '" />';
                }
            },            
            {
                "data": "CTpPigmento", "className": 'text-center', "title": "Pigmentado", "width": "15%", "orderable": false,
                "render": function (data, type, row) {
                    var scad = ' <select class="selectFamilia">'
                    for (var i = 0; i < row.listPigmento.length; i++) {
                        scad = scad + ' <option value="' + row.listPigmento[i].id + '"';

                        //Si es que la fila estaba previamente seleccionada
                        if (row.listPigmento[i].id == row.CTpPigmento) {
                            scad = scad + ' selected';
                        }
                        scad = scad + '>' + row.listPigmento[i].CDsDetDefinicion + '</option > ';
                    }
                    scad = scad + ' </select >';
                    return scad;
                }
            },
        ],
        drawCallback: function () {
            $('.selectFamilia').select2({
                width: "100%",
                placeholder: 'Seleccione Familia',
            });
        },
    });
}

$("#btnActualizarNCOF").click(() => {

    var table1 = $('#tblMolinoKgPlantaNCOF').DataTable();
    var data = table1.rows(".selected").data().toArray();

    if (data.length == 0) {
        swal("Cancelled", "No existen registros seleccionados", "error");
        return;
    }

    //Todos los registros de la tabla
    var dataSelect = table1.rows().data().toArray();

    //Al modificar debe seleccionar todos los registros de la tabla
    if (data.length < dataSelect.length) {
        return swal("Error", "Debe seleccionar todos los registros!!!", "error");
    }

    for (var i in data) {
        if (data[i].NNuUnidadesMoler <= 0 || data[i].NNuUnidadesMoler === "" || data[i].NNuUnidadesMoler === "0") {
            return swal("Error", `Ingrese Unidades a Moler, ItemCode: ${data[i].ItemCode}, Secuencia: ${data[i].NNuSecuencia}`, "error");
        }
        if (data[i].NNuSaldosUM < data[i].NNuUnidadesMoler) {
            return swal("Error", `Unidades a Moler no deber ser mayor al Saldo, ItemCode: ${data[i].ItemCode}, Secuencia: ${data[i].NNuSecuencia}`, "error");
        }
        if (data[i].CTpPigmento === "") {
            return swal("Cancelled", `Seleccione Familia, ItemCode: ${data[i].ItemCode}, Secuencia: ${data[i].NNuSecuencia}`, "error");
        }       
        if (data[i].NNuKilosUMalas <= 0 || data[i].NNuKilosUMalas === "" || data[i].NNuKilosUMalas === "0") {
            return swal("Error", `Ingrese Kg Und. BPT, IdMolino: ${data[i].NNuIdMolinoPand}, Secuencia: ${data[i].NNuSecuencia}`, "error");
        }
    }

    if (data.length <= 150) {
        newData = new Array();
        $.each(data, function (index, value) {
            var rp = {};
            rp.NNuIdOF = value.NNuIdOF;
            rp.NNuIdRecibo = value.NNuIdRecibo;
            rp.NNuIdMolino = value.NNuIdMolino;
            rp.NNuIdMolinoPand = value.NNuIdMolinoPand;            
            rp.NNuSecuencia = value.NNuSecuencia;
            rp.NNuCantidad = value.NNuCantidad;
            rp.CCiDetMotivoScrap = value.CCiDetMotivoScrap;//CCiMotivo          
            rp.CTpCausa = value.CCiCausa;//
            rp.CDsCausa = value.CDsCausa;//
            rp.CTpPigmento = value.CTpPigmento;//

            rp.NNuKgMolino = value.NNuKgMolino;//
            rp.NNuKgPlanta = value.NNuKgPlanta;//
            rp.NNuKilosUMalas = value.NNuKilosUMalas;
            rp.NNuSaldosUM = value.NNuSaldosUM;
            rp.NNuUnidadesMoler = value.NNuUnidadesMoler;

            newData.push(rp);
        });

        var myJsonData = {
            DetMolino: newData,
        };

        swal({
            title: "Molino Kg Planta",
            text: "¿Desea grabar los registros seleccionados?",
            type: "info",
            showCancelButton: true,
            closeOnConfirm: false,
            showLoaderOnConfirm: true
        }, function (isConfirm) {
            if (isConfirm) {
                $.ajax(
                    {
                        type: "POST",
                        url: "/Molino/ActualizarMolinoKgPlantaNC",
                        data: JSON.stringify(myJsonData),
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (data) {
                            if (data.bResultado) {
                                swal("Saved", data.Message, "success");
                                var myUrl = '/Molino/MolinoKGPlantaBPT';
                                window.setTimeout(function () {
                                    window.location.href = myUrl;
                                }, 1500);
                            }
                            else {
                                swal("Cancelled", data.Message, "error");
                            }
                        }
                    });
            }
        });
    }

});

$("#btnGrabarNCOF").click(() => {
    
    var table1 = $('#tblMolinoKgPlantaNCOF').DataTable();
    var data = table1.rows(".selected").data().toArray();

    if (data.length == 0) {
        swal("Cancelled", "No existen registros seleccionados", "error");
        return;
    }

    var InsertUpdate = data[0].InsertUpdate;

    for (var i in data) {
        if (data[i].NNuUnidadesMoler <= 0 || data[i].NNuUnidadesMoler === "" || data[i].NNuUnidadesMoler === "0") {
            return swal("Error", `Ingrese Unidades a Moler, ItemCode: ${data[i].ItemCode}, Secuencia: ${data[i].NNuSecuencia}`, "error");
        }
        if (data[i].NNuSaldosUM < data[i].NNuUnidadesMoler) {
            return swal("Error", `Unidades a Moler no deber ser mayor al Saldo, ItemCode: ${data[i].ItemCode}, Secuencia: ${data[i].NNuSecuencia}`, "error");
        }
        if (data[i].CTpPigmento === "" || data[i].CTpPigmento === null) {
            return swal("Cancelled", `Seleccione Familia, IdMolino: ${data[i].NNuIdMolinoPand}, Secuencia: ${data[i].NNuSecuencia}`, "error");
        }
        if (data[i].NNuKilosUMalas <= 0 || data[i].NNuKilosUMalas === ""
            || data[i].NNuKilosUMalas === "0") {
            return swal("Error", `Ingrese Kg Und. BPT, IdMolino: ${data[i].NNuIdMolinoPand}, Secuencia: ${data[i].NNuSecuencia}`, "error");
        }
    }

    var cabMolino = {
        NNuIdOF: 0,
        NNuIdMolinoPand: NNuIdMolinoNC,
        NNuIdRecibo: data[0].NNuIdRecibo,
        NNuIdMolino: data[0].NNuIdMolino,
    }

    if (data.length <= 150) {
        newData = new Array();
        $.each(data, function (index, value) {
            var rp = {};
            rp.NNuIdOF = value.NNuIdOF;
            rp.DocNum = value.DocNum;
            rp.DocEntry = value.DocEntry;
            rp.InsertUpdate = value.InsertUpdate;
            rp.NNuIdRecibo = value.NNuIdRecibo;
            rp.NNuIdMolino = value.NNuIdMolino;
            rp.ItemCode = value.ItemCode;
            rp.ItemName = value.ItemName;
            rp.NNuCantidad = value.NNuCantidad;
            rp.CCiDetMotivoScrap = value.CCiDetMotivoScrap;//CCiMotivo          
            rp.CTpCausa = value.CCiCausa;//
            rp.CDsCausa = value.CDsCausa;//
            rp.CTpPigmento = value.CTpPigmento;//
            rp.DFxFechaProduccion = moment(value.DFxProduccion).format('YYYY-MM-DD');

            rp.NNuKgMolino = value.NNuKgMolino;//
            rp.NNuKgPlanta = value.NNuKgPlanta;//
            rp.NNuSaldosUM = value.NNuSaldosUM;
            rp.NNuKilosUMalas = value.NNuKilosUMalas;
                        
            rp.NNuIdMolinoPand = value.NNuIdMolinoPand;

            rp.CCiModTurno = value.CCiModTurno;
            rp.CCiTurno = value.CCiTurno;
            rp.NNuSecuencia = value.NNuSecuencia;
            rp.CTpDocOrigen = value.CTpOrigen;
            rp.CardCode = value.CardCode;

            rp.NNuUnidadesMoler = value.NNuUnidadesMoler;

            newData.push(rp);
        });

        var myJsonData = {
            DetMolino: newData,
            CabMolino: cabMolino,
            InsertUpdate: InsertUpdate
        };

        swal({
            title: "Molino Kg Planta",
            text: "¿Desea grabar los registros seleccionados?",
            type: "info",
            showCancelButton: true,
            closeOnConfirm: false,
            showLoaderOnConfirm: true
        }, function (isConfirm) {
            if (isConfirm) {
                $.ajax(
                    {
                        type: "POST",
                        url: "/Molino/GrabarMolinoKgPlantaNCOF",
                        data: JSON.stringify(myJsonData),
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (data) {
                            if (data.bResultado) {
                                swal("Saved", data.Message, "success");
                                var myUrl = '/Molino/MolinoKGPlantaBPT';
                                window.setTimeout(function () {
                                    window.location.href = myUrl;
                                }, 1500);
                            }
                            else {
                                swal("Cancelled", data.Message, "error");
                            }
                        }
                    });
            }
        });
    }

});

$('#tblMolinoKgPlantaNCOF').on('change', '.NNuKilosUMalas', function () {
    var $row = $(this).parents("tr");
    var rowData = $('#tblMolinoKgPlantaNCOF').DataTable().row($row).data();
    rowData.NNuKilosUMalas = $(this).val();
});

$('#tblMolinoKgPlantaNCOF').on('change', '.NNuKgMolino', function () {
    var $row = $(this).parents("tr");
    var rowData = $('#tblMolinoKgPlantaNCOF').DataTable().row($row).data();
    rowData.NNuKgMolino = $(this).val();
});

$('#tblMolinoKgPlantaNCOF').on('change', '.selectFamilia', function () {
    var $row = $(this).parents("tr");
    var rowData = $('#tblMolinoKgPlantaNCOF').DataTable().row($row).data();
    rowData.CTpPigmento = $(this).val();
});

$('#tblMolinoKgPlantaNCOF').on('change', '.NNuKgPlanta', function () {
    var $row = $(this).parents("tr");
    var rowData = $('#tblMolinoKgPlantaNCOF').DataTable().row($row).data();
    rowData.NNuKgPlanta = $(this).val();
});

$('#tblMolinoKgPlantaNCOF').on('change', '.NNuUnidadesMoler', function () {
    var $row = $(this).parents("tr");
    var rowData = $('#tblMolinoKgPlantaNCOF').DataTable().row($row).data();
    rowData.NNuUnidadesMoler = $(this).val();
});

$('#txtSelectNC').select2({
    width: '100%',
    allowClear: true,
    minimumInputLength: 3,
    placeholder: "Seleccione Cliente",

    ajax: {
        url: '/Molino/GetClientesWMS',
        dataType: 'json',

        data: function (term, page) {
            return {
                search: term,
                //cerr: document.getElementById("cboxCons").checked // search term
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

$("#txtSelectNC").on("select2-selecting", function (e) {
    NNuIdMolinoNC = e.val;
    console.log(e.object);
});

$('#txtSelectNC').on("change", function (e) {
    if (e.val === "") {
        document.getElementById('txtSelectNC').value = "";
        NNuIdMolinoNC = "";
    }
});

$("#btnConsultarNC").click(function () {

    let CardCode = document.getElementById('txtSelectNC').value;

    if (CardCode === "") {
        swal("Error", "Seleccione Cliente!!!", "error");
        return;
    }

    CargarDetalleNC(NNuIdMolinoNC);
});

$("#btnActualizarNC").hide();
$("#btnActualizarOF").hide();

function CargarDetalleNC(NNuIdMolinoNC) {

    $.ajax({
        type: "GET",
        url: "/Molino/ConsultarMolKgPlantaNC",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        data: {
            //CardCode: CardCode,
            NNuIdMolino: NNuIdMolinoNC
        },
        error: function (xhr, result, status) {
            alert('pilas ' + xhr.statusText + ' ' + xhr.responseText + ' ' + xhr.status);
            console.log(xhr.statusText);
            console.log(xhr.responseText);
            console.log(xhr.status);
        }
    }).done(function (result) {
        let NNuSaldosUM = 0;

        for (var i in result.items) {
            NNuSaldosUM += result.items[i].NNuSaldosUM;
        }
        $("#btnGrabarNC").show();
        $("#btnActualizarNC").hide();        
        $("#txtSaldo").val(NNuSaldosUM.toFixed(4));
        cargarDatosMolKgPlantaNC(result.items);
    });

    $.ajax({
        type: "GET",
        url: "/Molino/ConsultarMolKgPlantaNCInf",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        data: {
            NNuIdMolinoPand: NNuIdMolinoNC,
        },
        error: function (xhr, result, status) {
            alert('pilas ' + xhr.statusText + ' ' + xhr.responseText + ' ' + xhr.status);
            console.log(xhr.statusText);
            console.log(xhr.responseText);
            console.log(xhr.status);
        }
    }).done(function (result) {
        //let NNuKgMolino = 0;
        //let NNuKgPlanta = 0;

        //for (var i in result.items) {
        //    NNuKgMolino += result.items[i].NNuKgMolino;
        //    NNuKgPlanta += result.items[i].NNuKgPlanta;
        //}
               

        cargarDatosMolKgPlantaNCIng(result.items);
        //$("#txtTotalKgMolino").val(NNuKgMolino.toFixed(4));
        //$("#txtTotalPlanta").val(NNuKgPlanta.toFixed(4));
    });
}

function cargarDatosMolKgPlantaNC(detsOF) {
    
    $('#tblMolinoKgPlantaNC').DataTable().destroy();

    $('#tblMolinoKgPlantaNC').DataTable({
        //retrieve: true,        
        //"scrollY": true,
        "scrollX": true,
        "scrollCollapse": false,
        "orderable": false,
        "searching": true,
        "fixedColumns": true,
        "paging": true,
        "select": { style: 'multi', selector: 'td:first-child' },
        "buttons": [
            'selectAll',
            'selectNone'
        ],
        language: {
            buttons: {
                selectAll: "Select all items",
                selectNone: "Select none"
            }
        },
        "data": detsOF,
        "columns": [
            { "data": "InsertUpdate", "className": 'text-center', "title": "InsertUpdate", visible: false },
            { "data": "NNuIdMolino", "className": 'text-center', "title": "InsertUpdate", visible: false },
            { "data": "CCiDetMotivoScrap", "className": 'text-center', "title": "InsertUpdate", visible: false },            
            { "data": "NNuSecuencia", "className": 'text-center', "title": "NNuSecuencia", visible: false },    
            {
                "title": "Fecha Producción", "className": 'text-center', visible:false, "width": "15%", "render": function (data, type, row) {
                    var sCad = "No Registrada";
                    if (row.DFxFechaProduccion !== null) {
                        sCad = moment(row.DFxProduccion).format('YYYY-MM-DD');
                    }
                    return sCad;
                }
            },
            { "data": "ItemCode", "className": 'text-center', "title": "ItemCode" },
            { "data": "ItemName", "className": 'text-center', "title": "ItemName" },
            { "data": "NNuCantidad", "className": 'text-center', "title": "Unid. Molino" },
            { "data": "CDsCausa", "className": 'text-center', "title": "Causa" },
            {
                "className": 'text-center', "title": "Kg Molido"
                , "render": function (data, type, row) {
                    $(".decimal").inputmask('Regex', { regex: "^[0-9]{1,6}(\\.\\d{1,4})?$" });
                    return '<input type="text" width="10%" class="form-control NNuKgMolino decimal" autocomplete="off" value = "' + row.NNuKgMolino + '" />';
                }
            },
            {
                "className": 'text-center', "title": "Kg Mol. Planta", "orderable": false, "width": "2%"
                , "render": function (data, type, row) {
                    $(".decimal").inputmask('Regex', { regex: "^[0-9]{1,6}(\\.\\d{1,4})?$" });
                    return '<input type="text" width="10%" class="form-control NNuKgPlanta decimal" autocomplete="off" value = "' + row.NNuKgPlanta + '" />';
                }
            },         
            {
                "data": "CTpPigmento", "className": 'text-center', "title": "Familia", "width": "15%",
                "render": function (data, type, row) {
                    var scad = ' <select class="selectFamilia">'
                    for (var i = 0; i < row.listPigmento.length; i++) {
                        scad = scad + ' <option value="' + row.listPigmento[i].id + '"';

                        //Si es que la fila estaba previamente seleccionada
                        if (row.listPigmento[i].id == row.CCiCausa) {
                            scad = scad + ' selected';
                        }
                        scad = scad + '>' + row.listPigmento[i].CDsDetDefinicion + '</option > ';
                    }
                    scad = scad + ' </select >';
                    return scad;
                }
            },
        ],
        drawCallback: function () {
            $('.selectFamilia').select2({
                width: "100%",
                placeholder: 'Seleccione Familia',
            });

            //$(".tblMolinoKgPlantaNC").on("change", function (row, data) {
            //    var $row = $(this).parents("tr");
            //    var rowData = $('#tblMolinoKgPlantaNC').DataTable().row($row).data();
            //    rowData.CCiFamilia = $(this).val();

            //    $(".selectFamilia").select2("val", "");
            //    $('.selectFamilia').select2('enable');
            //});
        },
    });
}

function cargarDatosMolKgPlantaNCIng(detsOF) {
    
    $('#tblMolinoKgPlantaNCInf').DataTable().destroy();

    $('#tblMolinoKgPlantaNCInf').DataTable({
        "autoWidth": false,
        "orderable": false,
        "paging": true,
        retrieve: true,
        searching: true,
        fixedColumns: true,
        paging: true,
        "data": detsOF,
        "buttons": [
            'selectAll',
            'selectNone'
        ],
        language: {
            buttons: {
                selectAll: "Select all items",
                selectNone: "Select none"
            }
        },
        "data": detsOF,
        "columns": [
            { "data": "NNuIdMolinoPand", "className": 'text-center', "title": "NNuIdMolinoPand", "orderable": false, visible:false },
            { "data": "NNuIdMolino", "className": 'text-center', "title": "IdMolino", "orderable": false },
            {
                "title": "Fecha Doc.", "className": 'text-center', "render": function (data, type, row) {
                    var sCad = "No Registrada";
                    if (row.DFxFechaProduccion !== null) {
                        sCad = moment(row.DFxDocumento).format('YYYY-MM-DD');
                    }
                    return sCad;
                }
            },
            {
                "data": "KgMolBMP", "className": 'text-center', "title": "Kg Molino BMP", "orderable": false
                , "render": function (data, type, row) {
                    return `<span"> ${row.NVtKgMolino}</span>`;
                }
            },
            {
                "data": "KgMolPlanta", "className": 'text-center', "title": "KG Molino Planta", "orderable": false
                , "render": function (data, type, row) {
                    return `<span"> ${row.NVtKgPlanta}</span>`;
                }
            },
            {
                "className": 'text-center', "title": "", "width": "5%", "orderable": false
                , "render": function (data, type, row) {
                    return '<button type="button" class="btn btn-primary btn-sm btnEditarNC"><i class="glyphicon glyphicon-pencil" aria - hidden="true" ></i ></button>';
                }
            },
        ]
    });
}

$('#tblMolinoKgPlantaNCInf').on('click', '.btnEditarNC', function () {

    var table = $('#tblMolinoKgPlantaNCInf').DataTable();
    data = table.row($(this).parents('tr')).data();

    $.ajax({
        type: "GET",
        url: "/Molino/ConsultarMolKgPlantaNCDet",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        data: {
            NNuIdMolino: data.NNuIdMolino,
            NNuIdMolinoPand: data.NNuIdMolinoPand

        },
        error: function (xhr, result, status) {
            alert('pilas ' + xhr.statusText + ' ' + xhr.responseText + ' ' + xhr.status);
            console.log(xhr.statusText);
            console.log(xhr.responseText);
            console.log(xhr.status);
        }
    }).done(function (result) {
        //let NNuSaldosUM = 0;

        //for (var i in result.items) {
        //    NNuSaldosUM += result.items[i].NNuSaldosUM;
        //}

        //$("#txtSaldo").val(NNuSaldosUM.toFixed(4));
        if (result.items) {
            $("#btnActualizarNC").show();
            $("#btnGrabarNC").hide();
        }
        cargarDatosMolKgPlantaNC(result.items);
    });
});

$('#tblMolinoKgPlantaNC').on('change', '.NNuKgMolino', function () {
    var $row = $(this).parents("tr");
    var rowData = $('#tblMolinoKgPlantaNC').DataTable().row($row).data();
    rowData.NNuKgMolino = $(this).val();
});

$('#tblMolinoKgPlantaNC').on('change', '.selectFamilia', function () {
    var $row = $(this).parents("tr");
    var rowData = $('#tblMolinoKgPlantaNC').DataTable().row($row).data();
    rowData.CTpPigmento = $(this).val();
});

$('#tblMolinoKgPlantaNC').on('change', '.NNuKgPlanta', function () {
    var $row = $(this).parents("tr");
    var rowData = $('#tblMolinoKgPlantaNC').DataTable().row($row).data();
    rowData.NNuKgPlanta = $(this).val();
});

$("#btnGrabarNC").click(() => {

    var table1 = $('#tblMolinoKgPlantaNC').DataTable();
    var data = table1.rows(".selected").data().toArray();

    if (data.length == 0) {
        swal("Cancelled", "No existen registros seleccionados", "error");
        return;
    }
    
    var InsertUpdate = data[0].InsertUpdate;

    for (var i in data) {
        if (data[i].CTpPigmento === "" || data[i].CTpPigmento === null) {
            return swal("Cancelled", `Seleccione Familia, ItemCode: ${data[i].ItemCode}, Secuencia: ${data[i].NNuSecuencia}`, "error");
        }
        if (data[i].NNuKgMolino <= 0 || data[i].NNuKgMolino === ""
            || data[i].NNuKgMolino === "0") {
            return swal("Error", `Ingrese Kg Molido, ItemCode: ${data[i].ItemCode}, Secuencia: ${data[i].NNuSecuencia}`, "error");
        }
        if (data[i].NNuKgPlanta <= 0 || data[i].NNuKgPlanta === ""
            || data[i].NNuKgPlanta === "0") {
            return swal("Error", `Ingrese Kg Planta, ItemCode: ${data[i].ItemCode}, Secuencia: ${data[i].NNuSecuencia}`, "error");
        }
    }
    
    var cabMolino = {
        NNuIdOF:0,
        NNuIdMolinoPand: NNuIdMolinoNC,
        NNuIdRecibo: data[0].NNuIdRecibo,
        NNuIdMolino: data[0].NNuIdMolino,
    }

    if (data.length <= 150) {
        newData = new Array();
        $.each(data, function (index, value) {
            var rp = {};
            rp.NNuIdOF = value.NNuIdOF;
            rp.DocNum = value.DocNum;
            rp.DocEntry = value.DocEntry;
            rp.InsertUpdate = value.InsertUpdate;
            rp.NNuIdRecibo = value.NNuIdRecibo;
            rp.NNuIdMolino = value.NNuIdMolino;
            rp.ItemCode = value.ItemCode;
            rp.ItemName = value.ItemName;
            rp.NNuCantidad = value.NNuCantidad;
            rp.CCiDetMotivoScrap = value.CCiDetMotivoScrap;//CCiMotivo          
            rp.CTpCausa = value.CCiCausa;//
            rp.CDsCausa = value.CDsCausa;//
            rp.CTpPigmento = value.CTpPigmento;//
            rp.DFxFechaProduccion = moment(value.DFxProduccion).format('YYYY-MM-DD');

            rp.NNuKgMolino = value.NNuKgMolino;//
            rp.NNuKgPlanta = value.NNuKgPlanta;//
            rp.NNuSaldosUM = value.NNuSaldosUM;
            newData.push(rp);
        });

        var myJsonData = {
            DetMolino: newData,
            CabMolino: cabMolino,
            InsertUpdate: InsertUpdate
        };

        swal({
            title: "Molino Kg Planta",
            text: "¿Desea grabar los registros seleccionados?",
            type: "info",
            showCancelButton: true,
            closeOnConfirm: false,
            showLoaderOnConfirm: true
        }, function (isConfirm) {
            if (isConfirm) {
                $.ajax(
                    {
                        type: "POST",
                        url: "/Molino/GrabarMolinoKgPlantaNC",
                        data: JSON.stringify(myJsonData),
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (data) {
                            if (data.bResultado) {
                                swal("Saved", data.Message, "success");
                                var myUrl = '/Molino/RegMolinoKgPlanta';
                                window.setTimeout(function () {
                                    window.location.href = myUrl;
                                }, 1500);
                            }
                            else {
                                swal("Cancelled", data.Message, "error");
                            }
                        }
                    });
            }
        });
    }

});

$("#btnActualizarNC").click(() => {

    var table1 = $('#tblMolinoKgPlantaNC').DataTable();
    var data = table1.rows(".selected").data().toArray();

    if (data.length == 0) {
        swal("Cancelled", "No existen registros seleccionados", "error");
        return;
    }
    
    for (var i in data) {
        if (data[i].CTpPigmento === "") {
            return swal("Cancelled", `Seleccione Familia, ItemCode: ${data[i].ItemCode}, Secuencia: ${data[i].NNuSecuencia}`, "error");
        }
        if (data[i].NNuKgMolino <= 0 || data[i].NNuKgMolino === ""
            || data[i].NNuKgMolino === "0") {
            return swal("Error", `Ingrese Kg Molido, ItemCode: ${data[i].ItemCode}, Secuencia: ${data[i].NNuSecuencia}`, "error");
        }
        if (data[i].NNuKgPlanta <= 0 || data[i].NNuKgPlanta === ""
            || data[i].NNuKgPlanta === "0") {
            return swal("Error", `Ingrese Kg Planta, ItemCode: ${data[i].ItemCode}, Secuencia: ${data[i].NNuSecuencia}`, "error");
        }
    }
    
    var cabMolino = {
        NNuIdOF: 0,
        NNuIdMolinoPand: NNuIdMolinoNC,
        NNuIdRecibo: data[0].NNuIdRecibo,
        NNuIdMolino: data[0].NNuIdMolino,
    }

    if (data.length <= 150) {
        newData = new Array();
        $.each(data, function (index, value) {
            var rp = {};
            rp.NNuIdOF = value.NNuIdOF;
            rp.NNuIdRecibo = value.NNuIdRecibo;
            rp.NNuIdMolino = value.NNuIdMolino;
            rp.NNuSecuencia = value.NNuSecuencia;
            rp.NNuCantidad = value.NNuCantidad;
            rp.CCiDetMotivoScrap = value.CCiDetMotivoScrap;//CCiMotivo          
            rp.CTpCausa = value.CCiCausa;//
            rp.CDsCausa = value.CDsCausa;//
            rp.CTpPigmento = value.CTpPigmento;//

            rp.NNuKgMolino = value.NNuKgMolino;//
            rp.NNuKgPlanta = value.NNuKgPlanta;//
            rp.NNuSaldosUM = value.NNuSaldosUM;
            //&& x.NNuSecuencia == item.NNuSecuencia).FirstOrDefault();
            newData.push(rp);
        });

        var myJsonData = {
            DetMolino: newData,
            //CabMolino: cabMolino,
            //InsertUpdate: InsertUpdate
        };

        swal({
            title: "Molino Kg Planta",
            text: "¿Desea grabar los registros seleccionados?",
            type: "info",
            showCancelButton: true,
            closeOnConfirm: false,
            showLoaderOnConfirm: true
        }, function (isConfirm) {
            if (isConfirm) {
                $.ajax(
                    {
                        type: "POST",
                        url: "/Molino/ActualizarMolinoKgPlantaNC",
                        data: JSON.stringify(myJsonData),
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (data) {
                            if (data.bResultado) {
                                swal("Saved", data.Message, "success");
                                var myUrl = '/Molino/RegMolinoKgPlanta';
                                window.setTimeout(function () {
                                    window.location.href = myUrl;
                                }, 1500);
                            }
                            else {
                                swal("Cancelled", data.Message, "error");
                            }
                        }
                    });
            }
        });
    }

});

//#region OF

var NNuIdMolinoOF;

$("#txtSelectOFArt").on("select2-selecting", function (e) {
    NNuIdMolinoOF = e.val;
    NNuIdOFOF = e.object.NNuIdOF;
    console.log(e.object);
});

$('#txtSelectOFArt').on("change", function (e) {
    if (e.val === "") {
        document.getElementById('txtSelectNC').value = "";
        NNuIdMolinoOF = "";
        NNuIdOFOF = "";
    }
});

$('#txtSelectOFArt').select2({
    width: '100%',
    allowClear: true,
    minimumInputLength: 3,
    placeholder: "OF Sap | Artículo",

    ajax: {
        url: '/Molino/GetOFsWMS',
        dataType: 'json',

        data: function (term, page) {
            return {
                search: term,
                //cerr: document.getElementById("cboxCons").checked // search term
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

$("#btnConsultarOF").click(function () {

    let NNuIdOF = document.getElementById('txtSelectOFArt').value;

    if (NNuIdOF === "") {
        swal("Error", "Seleccione OF!!!", "error");
        return;
    }

    CargarDetalleOF(NNuIdMolinoOF);
});

function CargarDetalleOF(NNuIdMolinoOF) {

    $.ajax({
        type: "GET",
        url: "/Molino/ConsultarMolKgPlantaOF",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        data: {
            NNuIdMolino: NNuIdMolinoOF,
        },
        error: function (xhr, result, status) {
            alert('pilas ' + xhr.statusText + ' ' + xhr.responseText + ' ' + xhr.status);
            console.log(xhr.statusText);
            console.log(xhr.responseText);
            console.log(xhr.status);
        }
    }).done(function (result) {
        let NNuSaldosUM = 0;

        for (var i in result.items) {
            NNuSaldosUM += result.items[i].NNuSaldosUM;
        }

        $("#txtSaldo").val(NNuSaldosUM.toFixed(4));
        $("#btnGrabarOF").show();
        $("#btnActualizarOF").hide();        
        cargarDatosMolKgPlantaOF(result.items);
    });

    $.ajax({
        type: "GET",
        url: "/Molino/ConsultarMolKgPlantaOFInf",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        data: {
            NNuIdMolinoPand: NNuIdMolinoOF,
        },
        error: function (xhr, result, status) {
            alert('pilas ' + xhr.statusText + ' ' + xhr.responseText + ' ' + xhr.status);
            console.log(xhr.statusText);
            console.log(xhr.responseText);
            console.log(xhr.status);
        }
    }).done(function (result) {
        cargarDatosMolKgPlantaOFIng(result.items);
    });
}

function cargarDatosMolKgPlantaOF(detsOF) {
    
    $('#tblMolinoKgPlantaOF').DataTable().destroy();

    $('#tblMolinoKgPlantaOF').DataTable({
        //retrieve: true,        
        //"scrollY": true,
        "scrollX": true,
        "scrollCollapse": false,
        "orderable": false,
        "searching": true,
        "fixedColumns": true,
        "paging": true,
        "select": { style: 'multi', selector: 'td:first-child' },
        "buttons": [
            'selectAll',
            'selectNone'
        ],
        language: {
            buttons: {
                selectAll: "Select all items",
                selectNone: "Select none"
            }
        },
        "data": detsOF,
        "columns": [
            { "data": "NNuIdMolino", "className": 'text-center', "title": "NNuIdMolino", visible: false },
            { "data": "InsertUpdate", "className": 'text-center', "title": "InsertUpdate", visible: false },
            { "data": "CCiModTurno", "className": 'text-center', "title": "CCiModTurno", visible: false },
            { "data": "CCiTurno", "className": 'text-center', "title": "CCiTurno", visible: false },
            { "data": "ItemCode", "className": 'text-center', "title": "ItemCode", visible:false },
            { "data": "ItemName", "className": 'text-center', "title": "ItemName", visible:false },

            { "data": "NNuIdRecibo", "className": 'text-center', "title": "Recibo", "width": "5%", },
            {
                "title": "Fecha Producción", "className": 'text-center', "width": "15%", "render": function (data, type, row) {
                    var sCad = "No Registrada";
                    if (row.DFxFechaProduccion !== null) {
                        sCad = moment(row.DFxProduccion).format('YYYY-MM-DD');
                    }
                    return sCad;
                }
            },
            { "data": "NNuCantidad", "className": 'text-center', "title": "Unid. Molino", "width": "10%" },
            { "data": "CDsCausa", "className": 'text-center', "title": "Causa" },
            {
                "className": 'text-center', "title": "Kg Molido"
                , "render": function (data, type, row) {
                    $(".decimal").inputmask('Regex', { regex: "^[0-9]{1,6}(\\.\\d{1,4})?$" });
                    return '<input type="text" width="10%" class="form-control NNuKgMolino decimal" autocomplete="off" name="NNuKgMolino" value = "' + row.NNuKgMolino + '" />';
                }
            },
            {
                "data": "NNuKgPlanta", "className": 'text-center', "title": "Kg Mol. Planta", "orderable": false, "width": "2%"
                , "render": function (data, type, row) {
                    $(".decimal").inputmask('Regex', { regex: "^[0-9]{1,6}(\\.\\d{1,4})?$" });
                    return '<input type="text" width="10%" id="KgMolPlanta" class="form-control NNuKgPlanta decimal" autocomplete="off" name="NNuKgPlanta" value = "' + row.NNuKgPlanta + '" />';
                }
            },
            {
                "data": "CTpPigmento", "className": 'text-center', "title": "Familia", "width": "15%",
                "render": function (data, type, row) {
                    var scad = ' <select class="selectFamiliaOF">'
                    for (var i = 0; i < row.listPigmento.length; i++) {
                        scad = scad + ' <option value="' + row.listPigmento[i].CCiDetDefinicion + '"';

                        //Si es que la fila estaba previamente seleccionada
                        if (row.listPigmento[i].CCiDetDefinicion == row.CCiCausa) {
                            scad = scad + ' selected';
                        }
                        scad = scad + '>' + row.listPigmento[i].CDsDetDefinicion + '</option > ';
                    }
                    scad = scad + ' </select >';
                    return scad;
                }
            },
        ],
        drawCallback: function () {
            $('.selectFamiliaOF').select2({
                width: "100%",
                placeholder: 'Seleccione Familia',
            });
        },
    });
}

function cargarDatosMolKgPlantaOFIng(detsOF) {

    $('#tblMolinoKgPlantaOFInf').DataTable().destroy();

    $('#tblMolinoKgPlantaOFInf').DataTable({
        "autoWidth": false,
        "orderable": false,
        "paging": true,
        retrieve: true,
        searching: true,
        fixedColumns: true,
        paging: true,
        "data": detsOF,
        "buttons": [
            'selectAll',
            'selectNone'
        ],
        language: {
            buttons: {
                selectAll: "Select all items",
                selectNone: "Select none"
            }
        },
        "data": detsOF,
        "columns": [
            //{ "data": "NNuSecuencia", "className": 'text-center', "title": "NNuSecuencia", "orderable": false, "visible": false },
            { "data": "NNuIdMolinoPand", "className": 'text-center', "title": "IdMolinoPand", "orderable": false, visible:false },
            { "data": "NNuIdMolino", "className": 'text-center', "title": "IdMolino", "orderable": false },
            {
                "title": "Fecha Doc.", "className": 'text-center', "render": function (data, type, row) {
                    var sCad = "No Registrada";
                    if (row.DFxFechaProduccion !== null) {
                        sCad = moment(row.DFxDocumento).format('YYYY-MM-DD');
                    }
                    return sCad;
                }
            },
            {
                "data": "NVtKgMolino", "className": 'text-center', "title": "Kg Molino BMP", "orderable": false
                , "render": function (data, type, row) {
                    return `<span"> ${row.NVtKgMolino.toFixed(4)}</span>`;
                }
            },
            {
                "data": "NVtKgPlanta", "className": 'text-center', "title": "KG Molino Planta", "orderable": false
                , "render": function (data, type, row) {
                    return `<span"> ${row.NVtKgPlanta.toFixed(4)}</span>`;
                }
            },
            {
                "className": 'text-center', "title": "", "width": "5%", "orderable": false
                , "render": function (data, type, row) {
                    return '<button type="button" class="btn btn-primary btn-sm btnEditarOF"><i class="glyphicon glyphicon-pencil" aria - hidden="true" ></i ></button>';
                }
            },
        ]
    });
}

$('#tblMolinoKgPlantaOFInf').on('click', '.btnEditarOF', function () {
    
    var table = $('#tblMolinoKgPlantaOFInf').DataTable();
    data = table.row($(this).parents('tr')).data();
    
    $.ajax({
        type: "GET",
        url: "/Molino/ConsultarMolKgPlantaOFDet",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        data: {
            NNuIdMolino: data.NNuIdMolino,
            NNuIdMolinoPand: data.NNuIdMolinoPand
            //NNuIdMolinoPand: NNuIdMolinoOF,
        },
        error: function (xhr, result, status) {
            alert('pilas ' + xhr.statusText + ' ' + xhr.responseText + ' ' + xhr.status);
            console.log(xhr.statusText);
            console.log(xhr.responseText);
            console.log(xhr.status);
        }
    }).done(function (result) {
        $("#btnActualizarOF").show();
        $("#btnGrabarOF").hide();
        cargarDatosMolKgPlantaOF(result.items);
    });
});

$('#tblMolinoKgPlantaOF').on('change', '.NNuKgMolino', function () {
    var $row = $(this).parents("tr");
    var rowData = $('#tblMolinoKgPlantaOF').DataTable().row($row).data();
    rowData.NNuKgMolino = $(this).val();
});

$('#tblMolinoKgPlantaOF').on('change', '.selectFamiliaOF', function () {
    var $row = $(this).parents("tr");
    var rowData = $('#tblMolinoKgPlantaOF').DataTable().row($row).data();
    rowData.CTpPigmento = $(this).val();
});

$('#tblMolinoKgPlantaOF').on('change', '.NNuKgPlanta', function () {
    var $row = $(this).parents("tr");
    var rowData = $('#tblMolinoKgPlantaOF').DataTable().row($row).data();
    rowData.NNuKgPlanta = $(this).val();
});

$("#btnActualizarOF").click(() => {

    var table1 = $('#tblMolinoKgPlantaOF').DataTable();
    var data = table1.rows(".selected").data().toArray();

    if (data.length == 0) {
        swal("Cancelled", "No existen registros seleccionados", "error");
        return;
    }

    for (var i in data) {
        if (data[i].CTpPigmento === "") {
            return swal("Cancelled", `Seleccione Familia, Recibo: ${data[i].NNuIdRecibo}`, "error");
        }
        if (data[i].NNuKgMolino <= 0 || data[i].NNuKgMolino === ""
            || data[i].NNuKgMolino === "0") {
            return swal("Error", `Ingrese Kg Molido, Recibo: ${data[i].NNuIdRecibo}`, "error");
        }
        if (data[i].NNuKgPlanta <= 0 || data[i].NNuKgPlanta === ""
            || data[i].NNuKgPlanta === "0") {
            return swal("Error", `Ingrese Kg Planta, Recibo: ${data[i].NNuIdRecibo}`, "error");
        }
    }
    
    var cabMolino = {
        NNuIdOF: 0,
        NNuIdMolinoPand: NNuIdMolinoNC,
        NNuIdRecibo: data[0].NNuIdRecibo,
        NNuIdMolino: data[0].NNuIdMolino,
    }

    if (data.length <= 150) {
        newData = new Array();
        $.each(data, function (index, value) {
            var rp = {};
            rp.NNuIdOF = value.NNuIdOF;
            rp.NNuIdRecibo = value.NNuIdRecibo;
            rp.NNuIdMolino = value.NNuIdMolino;
            rp.NNuSecuencia = value.NNuSecuencia;
            rp.NNuCantidad = value.NNuCantidad;
            rp.CCiDetMotivoScrap = value.CCiDetMotivoScrap;//CCiMotivo          
            rp.CTpCausa = value.CCiCausa;//
            rp.CDsCausa = value.CDsCausa;//
            rp.CTpPigmento = value.CTpPigmento;//

            rp.NNuKgMolino = value.NNuKgMolino;//
            rp.NNuKgPlanta = value.NNuKgPlanta;//
            rp.NNuSaldosUM = value.NNuSaldosUM;
            //&& x.NNuSecuencia == item.NNuSecuencia).FirstOrDefault();
            newData.push(rp);
        });

        var myJsonData = {
            DetMolino: newData,
            //CabMolino: cabMolino,
            //InsertUpdate: InsertUpdate
        };

        swal({
            title: "Molino Kg Planta",
            text: "¿Desea grabar los registros seleccionados?",
            type: "info",
            showCancelButton: true,
            closeOnConfirm: false,
            showLoaderOnConfirm: true
        }, function (isConfirm) {
            if (isConfirm) {
                $.ajax(
                    {
                        type: "POST",
                        url: "/Molino/ActualizarMolinoKgPlantaNC",
                        data: JSON.stringify(myJsonData),
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (data) {
                            if (data.bResultado) {
                                swal("Saved", data.Message, "success");
                                var myUrl = '/Molino/RegMolinoKgPlanta';
                                window.setTimeout(function () {
                                    window.location.href = myUrl;
                                }, 1500);
                            }
                            else {
                                swal("Cancelled", data.Message, "error");
                            }
                        }
                    });
            }
        });
    }

});

$("#btnGrabarOF").click(() => {

    var table1 = $('#tblMolinoKgPlantaOF').DataTable();
    var data = table1.rows(".selected").data().toArray();

    if (data.length == 0) {
        swal("Cancelled", "No existen registros seleccionados", "error");
        return;
    }

    var InsertUpdate = data[0].InsertUpdate;

    for (var i in data) {
        if (data[i].CTpPigmento === "" || data[i].CTpPigmento === null) {
            return swal("Cancelled", `Seleccione Familia, Recibo: ${data[i].NNuIdRecibo}`,  "error");
        }
        if (data[i].NNuKgMolino <= 0 || data[i].NNuKgMolino === ""
            || data[i].NNuKgMolino === "0") {
            return swal("Error", `Ingrese Kg Molido, Recibo: ${data[i].NNuIdRecibo}`, "error");
        }
        if (data[i].NNuKgPlanta <= 0 || data[i].NNuKgPlanta === ""
            || data[i].NNuKgPlanta === "0") {
            return swal("Error",`Ingrese Kg Planta, Recibo: ${data[i].NNuIdRecibo}`, "error");
        }
    }

    var cabMolino = {
        NNuIdOF: data[0].NNuIdOF,
        NNuIdRecibo: 0,
        NNuIdMolinoPand: NNuIdMolinoOF
    }

    if (data.length <= 150) {
        newData = new Array();
        $.each(data, function (index, value) {
            var rp = {};
            rp.NNuIdOF = value.NNuIdOF;
            rp.DocNum = value.DocNum;
            rp.DocEntry = value.DocEntry;
            rp.InsertUpdate = value.InsertUpdate;
            rp.NNuIdRecibo = value.NNuIdRecibo;

            rp.CCiModTurno = value.CCiModTurno;
            rp.CCiTurno = value.CCiTurno;

            rp.NNuCantidad = value.NNuCantidad;
            rp.CCiDetMotivoScrap = value.CCiDetMotivoScrap;//CCiMotivo          
            rp.CTpCausa = value.CCiCausa;//
            rp.CDsCausa = value.CDsCausa;//
            rp.CTpPigmento = value.CTpPigmento;//

            rp.ItemCode = value.ItemCode;//
            rp.ItemName = value.ItemName;//
            rp.DFxFechaProduccion = moment(value.DFxProduccion).format('YYYY-MM-DD');


            rp.NNuKgMolino = value.NNuKgMolino;//
            rp.NNuKgPlanta = value.NNuKgPlanta;//
            //rp.NNuSaldosUM = value.NNuSaldosUM;
            newData.push(rp);
        });

        var myJsonData = {
            DetMolino: newData,
            CabMolino: cabMolino,
            InsertUpdate: InsertUpdate
        };
                
        swal({
            title: "Scraps Molino",
            text: "¿Desea grabar los registros seleccionados?",
            type: "info",
            showCancelButton: true,
            closeOnConfirm: false,
            showLoaderOnConfirm: true
        }, function (isConfirm) {
            if (isConfirm) {
                $.ajax(
                    {
                        type: "POST",
                        url: "/Molino/GrabarMolinoKgPlantaOF",
                        data: JSON.stringify(myJsonData),
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (data) {
                            if (data.bResultado) {
                                swal("Saved", data.Message, "success");
                                var myUrl = '/Molino/RegMolinoKgPlanta';
                                window.setTimeout(function () {
                                    window.location.href = myUrl;
                                }, 1500);
                            }
                            else {
                                swal("Cancelled", data.Message, "error");
                            }
                        }
                    });
            }
        });
    }
});

//#endregion