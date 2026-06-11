
$(document).ready(function () {

    var date = new Date();
    date.setDate(date.getDate());
    $("#txtFechaInicio").val(moment(date).format('YYYY-MM-DD'));
    $("#txtFechaFin").val(moment(date).format('YYYY-MM-DD'));
    
    $('#btnConsultar').on('click', function () {
        var fechaInicio = $('#txtFechaInicio').val();
        var fechaFin = $('#txtFechaFin').val();
        
        if (fechaInicio === "") {
            swal("error", "Ingrese Fecha de Inicio", "error");
            return;
        }

        if (fechaFin === "") {
            swal("error", "Ingrese Fecha Fin", "error");
            return;
        }

        if (fechaFin < fechaInicio) {
            swal("Error", "Fecha de Fin es Menor a Fecha de Inicio!!!", "error");
            return;
        }

        ConsultaParadaMaquina(fechaInicio, fechaFin);
    });

    $('#btnExportExcel').click(function () { ExportaPDF() });

    function ExportaPDF() {
        
        var fechaInicio = $('#txtFechaInicio').val();
        var fechaFin = $('#txtFechaFin').val();

        var baseurl = '/Consulta/ExportaExcel';

        var url = baseurl + '?fechaInicio=' + fechaInicio;
        url = url + "&fechaFin=" + fechaFin;

        location.href = url;
    }

    function ConsultaParadaMaquina(fechaInicio, fechaFin)
    {
        $.ajax({
            type: "GET",
            url: "/Consulta/ConsultaParadaMaquina",
            data: { fechaInicio: fechaInicio, fechaFin: fechaFin },
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            error: function (xhr, result, status) {
                alert('pilas ' + xhr.statusText + ' ' + xhr.responseText + ' ' + xhr.status);
                console.log(xhr.statusText);
                console.log(xhr.responseText);
                console.log(xhr.status);
            }
        }).done(function (result) {

            jdata = result.items;
            if (jdata.length > 0) {
                $("#btnExportExcel").show();                
            } else {
                $("#btnExportExcel").hide();
            }

            CargaDatosParadaMaquina(result.items);
        });

        //$.ajax({
        //    url: "/Consulta/ConsultaDetParadaMaquina",
        //    type: "GET",
        //    dataType: "json",
        //    data: { fechaInicio: fechaInicio, fechaFin: fechaFin },
        //    success: function (data) {
        //        CargarDatosParadaMaquina(data);
        //    }
        //});
    }

    function CargaDatosParadaMaquina(detParametros) {

        $('#tblParadaMaquina').DataTable().destroy();

        $('#tblParadaMaquina').DataTable({
            "order": [[0, "desc"]],
            orderable: false,
            retrieve: true,
            searching: true,
            fixedColumns: true,
            paging: true,

            select: { style: 'multi', selector: 'td:first-child' },
            "data": detParametros,
            "buttons": [
                'selectAll',
                'selectNone'
            ],
            "autoWidth": true,
            "pagingType": "full_numbers",
            language: {
                buttons: {
                    selectAll: "Select all items",
                    selectNone: "Select none"
                },
                "url": "//cdn.datatables.net/plug-ins/1.10.15/i18n/Spanish.json",

                "select": {
                    "rows": {
                        _: '%d filas seleccionadas',
                        0: '',
                        1: '1 fila seleccionada'
                    }
                }
            },
            "columns": [
                { "data": "NNuIdOF", "className": 'text-center', "title": "NNuIdOF", "width": "3%" },
                { "data": "DocNum", "className": 'text-center', "title": "DocNum", "width": "3%" },
                { "data": "CCiMaquina", "className": 'text-center', "title": "Máquina", "width": "3%" },
                { "data": "CDsMotivoParada", "className": 'text-center', "title": "Motivo Parada", "orderable": false, "width": "18%" },
                { "data": "CTpCausa", "className": 'text-center', "title": "Cód Causa Parada", "orderable": false, "width": "7%" },
                { "data": "CDsDetMotivoParada", "className": 'text-center', "title": "Desc Causa Parada", "orderable": false, "width": "18%", },
                {
                    "data": "HrxInicio", "className": 'text-center', "width": "5%", "title": "Fecha Inicio", "orderable": false,
                    "render": function (data, type, row) {
                        return moment(row.DFxInicio).format('YYYY-MM-DD HH:mm:ss');
                        //return moment(row.HrxInicio).format('HH:mm:ss');
                    }
                },
                {
                    "data": "DFxFin", "className": 'text-center', "width": "5%", "title": "Fecha Fin", "orderable": false,
                    "render": function (data, type, row) {

                        if (row.HrxFin === null) {
                            return "";
                        }
                        return moment(row.HrxFin).format('YYYY-MM-DD HH:mm:ss');
                        //return moment(row.HrxFin).format('HH:mm:ss');
                    }
                },
                { "data": "CDsMinParadaMaquina", "className": 'text-center', "title": "Tiempo Transcurrido", "orderable": false, "width": "8%" },
            ]
        });
    }

    $('#btnNuevo').on('click', function () {
        nuevo();
    });

    $('#btnSelectTodo').click(function () {
        var table1 = $('#tblParadaMaquina').DataTable();
        var data = table1.rows().data().toArray();
        for (var i = 0; i < data.length; i++) {
            table1.row(i).nodes().to$().addClass('selected');
        }
    });

    $('#btnBorrarSelec').click(function () {
        var table1 = $('#tblParadaMaquina').DataTable();
        table1.rows().deselect();
    });

    function nuevo() {
        $("#txtFechaFin").val("");     
    }  
});