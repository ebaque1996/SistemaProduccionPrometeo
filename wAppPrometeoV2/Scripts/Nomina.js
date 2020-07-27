// var table = $('#tblPrDetMotivoParada').DataTable({});
var iRow;
var rowIndexSelected;
var data; 
var date = new Date();
var start = moment().subtract(29, 'days');
var end = moment();


$(document).ready(function () {

    $("#txtSelectMaquina").on("select2-selecting", function (e) { document.getElementById('txtMaquina').value = e.val; });
    $("#txtSelectEmpleado").on("select2-selecting", function (e) { document.getElementById('txtEmpleado').value = e.val; });


    $('input[name="daterange"]').daterangepicker(
        {
            locale: {
                format: 'DD/MM/YYYY'
            }
        }
    );

    $('#txtDFxRangeFilter').on('apply.daterangepicker', function (ev, picker) {
        var startDate = picker.startDate;
        var endDate = picker.endDate;

        document.getElementById('txtFechaInicio').value = startDate;
        document.getElementById('txtFechaFin').value = endDate;

        // alert("New date range selected: '" + startDate.format('YYYY-MM-DD') + "' to '" + endDate.format('YYYY-MM-DD') + "'");
    });

    $('#txtDFxRangeFilter').on('cancel.daterangepicker', function (ev, picker) {
        document.getElementById('txtFechaInicio').value = null;
        document.getElementById('txtFechaFin').value = null;

        $("#txtDFxRangeFilter").datepicker('setDate', '');

    });


    $('#txtSelectMaquina').on("change", function (e) {

        if (e.val == "") {
            $("#txtSelectMaquina").select2("val", "");
            document.getElementById('txtMaquina').value = null;
        }
    });

    $('#txtSelectEmpleado').on("change", function (e) {

        if (e.val == "") {
            $("#txtSelectEmpleado").select2("val", "");
            document.getElementById('txtEmpleado').value = null;
        }
    });

    $('#txtSelectMaquina').select2({
        width: '100%',
        allowClear: true,
        // minimumInputLength: 3,
        placeholder: "Seleccione Máquina (opcional)",

        ajax: {
            url: '/OrdenFabricacion/GetMaquina',
            dataType: 'json',

            data: function (term, page) {
                return {
                    q: term, // search term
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

    $('#txtSelectEmpleado').select2({
        width: '100%',
        allowClear: true,
        // minimumInputLength: 3,
        placeholder: "Seleccione Empleado / Colaborador (Opcional)",

        ajax: {
            url: '/Nomina/GetMaquinistas',
            dataType: 'json',

            data: function (term, page) {
                return {
                    q: term, oper: null // search term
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

    $('#btnBusqueda').click(function () {
        var txtMaquina = document.getElementById("txtMaquina").value;
        var txtEmpleado = document.getElementById("txtEmpleado").value;
        //var txtFechaInicio = document.getElementById("txtFechaInicio").value;
        // var txtFechaFin = document.getElementById("txtFechaFin").value;

        var txtFechaInicio = $('#txtDFxRangeFilter').data('daterangepicker').startDate._d.format("yyyymmdd");
        var txtFechaFin = $('#txtDFxRangeFilter').data('daterangepicker').endDate._d.format("yyyymmdd");


        if (txtFechaInicio == null) { txtFechaInicio = ""; }
        if (txtFechaFin == null) { txtFechaInicio = ""; }
        if (txtEmpleado == '') { txtEmpleado = 0;}

        var jsonCad = "{'CCiMaquina':'" + txtMaquina + "'"
        jsonCad = jsonCad + ", 'IdEmpleado': " + txtEmpleado 
        jsonCad = jsonCad + ", 'DFxInicio':'" + txtFechaInicio + "'"
        jsonCad = jsonCad + ", 'DFxFin':'" + txtFechaFin + "'"
        jsonCad = jsonCad + "}";


        $('#tblMaqEmpleado').DataTable().destroy();

        $.ajax(
            {
                type: "POST",
                url: "/Nomina/DetalleActividadesEmpleado/",
                data: jsonCad,
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {

                    var filename = 'Produccion ' + txtFechaInicio + '_' + txtFechaFin;
                    var titleName = 'Produccion ' + txtFechaInicio + ' ' + txtFechaFin;

                    $('#tblMaqEmpleado').DataTable({
                        "autoWidth": false,
                        "info": false,
                        "JQueryUI": true,
                        "ordering": true,
                        "paging": false,
                        "scrollY": "500px",
                        "scrollX": true,
                        "Select": true,
                        "scrollCollapse": true,
                        "responsive": true,
                        "processing": true,
                        "data": data.data,
                        dom: 'B<"clear">lfrtip',
                        buttons: [
                            {
                                extend: 'excel',
                                text: 'Exportar Excel',
                                class: 'exportExcel',
                                filename: filename,
                                title: titleName,
                                exportOptions: {
                                    columns: [1, 2, 3, 4],
                                    modifier: { page: 'all'}
                                }
                            }
                        ],
                        "columns": [
                            { "data": "NNuSecuencia", "className": 'NNuSecuencia', "title": "No." },
                            { "data": "CCiEmpleado", "className": 'CCiEmpleado', "title": "Cedula" },
                            { "data": "CDsEmpleado", "className": 'CDsEmpleado', "title": "Empleado" },
                            { "data": "CCiMaquina", "className": 'CCiMaquina', "title": "Maquina" },
                            {
                                "data": "DFxFechaProduccion",
                                "type": 'date', "className": 'DFxFechaProduccion', "title": "Fecha Prod"

                                ,"render": function (data, type, row) {
                                    var DFxFechaProduccion = "";
                                    DFxFechaProduccion = moment(data).format('DD/MM/YYYY');

                                    if (DFxFechaProduccion == "1899/12/31" || DFxFechaProduccion == "31/12/1899") {
                                        return "   ";
                                    } else {
                                        return DFxFechaProduccion;
                                    }
                                    return DFxFechaProduccion;

                                }, orderable: false, "width": "5%"
                                
                            },

                            { "data": "CTpRegistro", "className": 'CTpRegistro', "title": "Actividad" },
                        ]

                    });
                }
            }
        );

    });
});

