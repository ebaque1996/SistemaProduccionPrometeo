$(document).ready(function () {
    var date = new Date();
    date.setDate(date.getDate());
    $("#txtFechaProduccion").val(moment(date).format('YYYY-MM-DD'));
});

function nuevo() {
    $("#txtSelectOFArt").select2("val", "");
    $('#txtSelectOFArt').select2('enable');
    $('#txtOFArt').val("");
    $('#txtSaldo').val("");
    $('#tblMolinoUnidMalas').DataTable().clear().draw();
    $('#tblMolinoUnidMalasInf').DataTable().clear().draw();
}

$('#btnNuevo').on('click', function () { nuevo(); });

$("#txtSelectOFArt").on("select2-selecting", function (e) {
    document.getElementById('txtOFArt').value = e.val;
});

$('#txtSelectOFArt').on("change", function (e) {
    if (e.val === "") {
        document.getElementById('txtOFArt').value = "";
    }
});

$('#txtSelectOFArt').select2({
    width: '100%',
    allowClear: true,
    minimumInputLength: 3,
    placeholder: "OF Sap | Artículo",

    ajax: {
        url: '/Molino/GetOFs',
        dataType: 'json',

        data: function (term, page) {
            return {
                q: term, cerr: document.getElementById("cboxCons").checked // search term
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

$("#btnConsultar").click(function () {
    let idof = document.getElementById('txtOFArt').value;
    let DFxFechaProduccion = document.getElementById('txtFechaProduccion').value;

    if (idof === "") {
        swal("Error", "Seleccione OF!!!", "error");
        return;
    }
    if (DFxFechaProduccion === "") {
        swal("Error", "Ingrese Fecha de Producción!!!", "error");
        return;
    }
    
    loadDetalle(idof, DFxFechaProduccion);
});

function loadDetalle(idof, DFxFechaProduccion) {

    $.ajax({
        type: "GET",
        url: "/Molino/ConsultarUnidMalas",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        data: {
            idof: idof,
            DFxFechaProduccion: DFxFechaProduccion,
            NNuIdMolino: 0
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
        cargarDatosUnidMalas(result.items);
    });

    $.ajax({
        type: "GET",
        url: "/Molino/ConsultarUnidMalasInf",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        data: {
            idof: idof,
            DFxFechaProduccion: DFxFechaProduccion
        },
        error: function (xhr, result, status) {
            alert('pilas ' + xhr.statusText + ' ' + xhr.responseText + ' ' + xhr.status);
            console.log(xhr.statusText);
            console.log(xhr.responseText);
            console.log(xhr.status);
        }
    }).done(function (result) {
        let NNuKgMolino = 0;
        let NNuKgPlanta = 0;
        
        for (var i in result.items) {
            NNuKgMolino += result.items[i].NNuKgMolino;
            NNuKgPlanta += result.items[i].NNuKgPlanta;
        }
        
        cargarDatosUnidMalasIng(result.items);
        $("#txtTotalKgMolino").val(NNuKgMolino.toFixed(4));
        $("#txtTotalPlanta").val(NNuKgPlanta.toFixed(4));        
    });
}

function cargarDatosUnidMalas(detsOF) {

    $('#tblMolinoUnidMalas').DataTable().destroy();

    $('#tblMolinoUnidMalas').DataTable({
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
            { "data": "NNuIdRecibo", "className": 'text-center', "title": "Recibo" },
            { "data": "CDsDetModeloTurno", "className": 'text-center', "title": "Turno" },
            { "data": "CCiMotivoScrap", "className": 'text-center', "title": "Cod. Motivo" },
            { "data": "CCiDetMotivoScrap", "className": 'text-center', "title": "Cod. Causa" },
            { "data": "CDsDetMotivoScrap", "className": 'text-center', "title": "Desc. Causa" },
            {
                "data": "NNuCantidad", "className": 'text-center', "title": "Unid. Scrap"
                , "render": function (data, type, row) {
                    return `<span"> ${row.NNuCantidad.toFixed(4)}</span>`;
                }
            },
            {
                "data": "NNuKilosUMalas", "className": 'text-center', "title": "Kg Scraps"
                , "render": function (data, type, row) {
                    return `<span"> ${row.NNuKilosUMalas.toFixed(4)}</span>`;
                }
            },
            {
                "data": "NNuSaldosUM", "className": 'text-center', "title": "Saldo"
                , "render": function (data, type, row) {
                    return `<span"> ${row.NNuSaldosUM.toFixed(4)}</span>`;
                }
            },
            {
                "data": "KgMolBMP", "className": 'text-center', "title": "Kg Mol. BMP"
                , "render": function (data, type, row) {
                    $(".decimal").inputmask('Regex', { regex: "^[0-9]{1,6}(\\.\\d{1,4})?$" });
                    return '<input type="text" width="10%" id="KgMolBMP" class="form-control KgMolBMP decimal" autocomplete="off" name="KgMolBMP" value = "' + row.KgMolBMP + '" />';
                }
            },
            {
                "data": "KgMolPlanta", "className": 'text-center', "title": "Kg Mol. Planta", "orderable": false, "width": "2%"
                , "render": function (data, type, row) {
                    $(".decimal").inputmask('Regex', { regex: "^[0-9]{1,6}(\\.\\d{1,4})?$" });
                    return '<input type="text" width="10%" id="KgMolPlanta" class="form-control KgMolPlanta decimal" autocomplete="off" name="KgMolPlanta" value = "' + row.KgMolPlanta + '" />';
                }
            },
            {
                "data": "CTpPigmento", "className": 'text-center', "title": "Pigmentado", "width": "15%",
                "render": function (data, type, row) {
                    var scad = ' <select class="selectFamilia">'
                    for (var i = 0; i < row.listPigmento.length; i++) {
                        scad = scad + ' <option value="' + row.listPigmento[i].CCiDetDefinicion + '"';

                        //Si es que la fila estaba previamente seleccionada
                        if (row.listPigmento[i].CCiDetDefinicion == row.CCiFamilia) {
                            scad = scad + ' selected';
                        }
                        scad = scad + '>' + row.listPigmento[i].CDsDetDefinicion + '</option > ';
                    }
                    scad = scad + ' </select >';
                    return scad;
                }
            },      
            { "data": "InsertUpdate", "className": 'text-center', "title": "InsertUpdate", visible: false },
            { "data": "CCiModeloTurno", "className": 'text-center', "title": "CCiModeloTurno", visible: false },
            { "data": "CCiDetModeloTurno", "className": 'text-center', "title": "CCiDetModeloTurno", visible: false },
            { "data": "CCiDetTurno", "className": 'text-center', "title": "CCiDetTurno", visible: false },
            { "data": "NNuKgMolino", "className": 'text-center', "title": "NNuKgMolino", visible: false },
            { "data": "NNuKgPlanta", "className": 'text-center', "title": "NNuKgPlanta", visible: false },
            { "data": "NNuSecuenciaUMal", "className": 'text-center', "title": "NNuSecuenciaUMal", visible: false },
        ],
        drawCallback: function () {
            $('.selectFamilia').select2({
                width: "100%"
            });
        },
        "footerCallback": function (row, data, start, end, display) {
            var api = this.api(), data;

            // Remove the formatting to get integer data for summation
            var intVal = function (i) {
                return typeof i === 'string' ?
                    i.replace(/[\$,]/g, '') * 1 :
                    typeof i === 'number' ?
                        i : 0;
            };

            // Total over all pages
            total = api
                .column(7)
                .data()
                .reduce(function (a, b) {
                    return intVal(a) + intVal(b);
                }, 0);

            console.log(total);

            // Total over this page
            pageTotal = api
                .column(7, { page: 'current' })
                .data()
                .reduce(function (a, b) {
                    return intVal(a) + intVal(b);
                }, 0);

            // Update footer
            $(api.column(7).footer()).html(`Total: ${total.toFixed(4)}`);
        }
    });
}

function cargarDatosUnidMalasIng(detsOF) {
    
    $('#tblMolinoUnidMalasInf').DataTable().destroy();

    $('#tblMolinoUnidMalasInf').DataTable({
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
            { "data": "NNuSecuencia", "className": 'text-center', "title": "NNuSecuencia", "orderable": false, "visible": false },
            { "data": "NNuIdOF", "className": 'text-center', "title": "NNuIdOF", "orderable": false, "visible": false },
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
                    return `<span"> ${row.KgMolBMP.toFixed(4)}</span>`;
                }
            },
            {
                "data": "KgMolPlanta", "className": 'text-center', "title": "KG Molino Planta", "orderable": false
                , "render": function (data, type, row) {
                    return `<span"> ${row.KgMolPlanta.toFixed(4)}</span>`;
                }
            },
            {
                "className": 'text-center', "title": "", "width": "5%", "orderable": false
                , "render": function (data, type, row) {
                    return '<button type="button" class="btn btn-primary btn-sm btnEditar"><i class="glyphicon glyphicon-pencil" aria - hidden="true" ></i ></button>';
                }
            },
        ]
    });
}

$('#tblMolinoUnidMalasInf').on('click', '.btnEditar', function () {
    
    var table = $('#tblMolinoUnidMalasInf').DataTable();
    data = table.row($(this).parents('tr')).data();

    var NNuIdOF = data.NNuIdOF;
    var NNuIdMolino = data.NNuIdMolino;
    let DFxFechaProduccion = document.getElementById('txtFechaProduccion').value;
    
    $.ajax({
        type: "GET",
        url: "/Molino/ConsultarUnidMalasDet",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        data: {
            idof: NNuIdOF,
            DFxFechaProduccion: DFxFechaProduccion,
            NNuIdMolino: NNuIdMolino,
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
        cargarDatosUnidMalas(result.items);
    });
});

$('#tblMolinoUnidMalas').on('change', '.KgMolBMP', function () {
    var $row = $(this).parents("tr");
    var rowData = $('#tblMolinoUnidMalas').DataTable().row($row).data();
    rowData.KgMolBMP = $(this).val();
});

$('#tblMolinoUnidMalas').on('change', '.selectFamilia', function () {    
    var $row = $(this).parents("tr");
    var rowData = $('#tblMolinoUnidMalas').DataTable().row($row).data();
    rowData.CTpPigmento = $(this).val();
});

$('#tblMolinoUnidMalas').on('change', '.KgMolPlanta', function () {
    var $row = $(this).parents("tr");
    var rowData = $('#tblMolinoUnidMalas').DataTable().row($row).data();
    rowData.KgMolPlanta = $(this).val();
});

$("#btnGrabar").click(() => {
    //var table1 = $('#tblMolinoUnidMalas').DataTable();
    //var data = table1.rows().data().toArray();

    var table1 = $('#tblMolinoUnidMalas').DataTable();
    var data = table1.rows(".selected").data().toArray();

    if (data.length == 0) {
        swal("Cancelled", "No existen registros seleccionados", "error");
        return;
    }

    var InsertUpdate = data[0].InsertUpdate;
    
    var cabMolino = {
        NNuIdOF: $("#txtOFArt").val(),
        NNuIdRecibo: data[0].NNuIdRecibo,
        NNuIdMolino: data[0].NNuIdMolino,
        CCiModeloTurno: data[0].CCiModeloTurno,
        CCiDetModeloTurno: data[0].CCiDetModeloTurno,
        CDsDetModeloTurno: data[0].CDsDetModeloTurno,
        CCiDetTurno: data[0].CCiDetTurno,
        CCiMotivoScrap: data[0].CCiMotivoScrapm,
        NNuCantidad: data[0].NNuCantidad,
        CCiDetModeloTurno: data[0].CCiDetModeloTurno,
        CCiModTurno: data[0].CCiModeloTurno,
        CCiTurno: data[0].CDsDetModeloTurno,
        DFxProduccion: moment(data[0].DFxFechaProduccion).format('YYYY-MM-DD'),        
    }

    if (data.length <= 150) {
        newData = new Array();
        $.each(data, function (index, value) {
            var rp = {};
            rp.NNuIdOF = $("#txtOFArt").val();
            rp.InsertUpdate = value.InsertUpdate;
            rp.NNuIdRecibo = value.NNuIdRecibo;
            rp.NNuIdMolino = value.NNuIdMolino;
            rp.NNuSecuencia = value.NNuSecuencia;
            rp.CCiModeloTurno = value.CCiModeloTurno;
            rp.CCiDetModeloTurno = value.CCiDetModeloTurno;
            rp.CDsDetModeloTurno = value.CDsDetModeloTurno;
            rp.CCiDetTurno = value.CCiDetTurno;
            rp.CCiMotivoScrap = value.CCiMotivoScrap;
            rp.NNuCantidad = value.NNuCantidad;
            rp.CCiDetModeloTurno = value.CCiDetModeloTurno;
            rp.CDsCausa = value.CDsDetMotivoScrap;
            rp.CTpCausa = value.CCiDetMotivoScrap;
            rp.CCiModTurno = value.CCiModeloTurno;
            rp.CCiMotivo = value.CCiMotivoScrap;
            rp.CCiTurno = value.CDsDetModeloTurno;
            rp.CTpPigmento = value.CTpPigmento;
            rp.NNuKgMolino = value.NNuKgMolino;
            rp.NNuKgPlanta = value.NNuKgPlanta;
            rp.KgMolBMP = value.KgMolBMP;
            rp.KgMolPlanta = value.KgMolPlanta;
            rp.NNuKilosUMalas = value.NNuKilosUMalas;
            rp.NNuSecuenciaUMal = value.NNuSecuenciaUMal;
            rp.NNuSaldosUM = value.NNuSaldosUM;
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
                        url: "/Molino/GrabarMolino",
                        data: JSON.stringify(myJsonData),
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (data) {
                            if (data.bResultado) {
                                swal("Saved", data.Message, "success");
                                var myUrl = '/Molino/MolinoUnidMalas';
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
