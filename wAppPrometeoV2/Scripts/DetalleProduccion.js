

$(document).ready(function () {
    var iRow;
    var rowIndexSelected;
    var data;
    var date = new Date();
    var start = moment().subtract(29, 'days');
    var end = moment();

    $("#txtSelectMaquina").on("select2-selecting", function (e) {

        var sMaquinas = document.getElementById('txtMaquina').value;


        if (e.val == "TODAS") { sMaquinas = sMaquinas + e.val; }
        else {
            if (sMaquinas == "") { sMaquinas = sMaquinas + e.val; }
            else { sMaquinas = sMaquinas + ',' + e.val; }
        }
        document.getElementById('txtMaquina').value = sMaquinas;
        
        
    });

    $("#txtDetalleTurnos").on("select2-selecting", function (e) {

        // var sTurnos = $('#txtDetalleTurnos').val();
        var sTurnos = document.getElementById('txtCCiTurno').value;

        if (e.val == "TODAS") { sTurnos = sTurnos + e.val; }
        else {
            if (sTurnos == "") { sTurnos = sTurnos + e.val; }
            else { sTurnos = sTurnos + ',' + e.val;}
            
        }

        document.getElementById('txtCCiTurno').value = sTurnos;
    });


    $("#txtSelectArticulos").on("select2-selecting", function (e) {

        // var sTurnos = $('#txtDetalleTurnos').val();
        var sArticulos = document.getElementById('txtItemCode').value;

        if (e.val == "TODAS") { sArticulos = sArticulos + e.val; }
        else {
            if (sArticulos == "") { sArticulos = sArticulos + e.val; }
            else { sArticulos = sArticulos + ',' + e.val; }

        }

        document.getElementById('txtItemCode').value = sArticulos;
    });


    $('#txtSelectArticulos').on("change", function (e) {

        if (e.val == "") {
            $("#txtSelectArticulos").select2("val", "");
            document.getElementById('txtItemCode').value = null;
        }

    });

    $('#txtSelectMaquina').on("change", function (e) {

        if (e.val == "") {
            $("#txtSelectMaquina").select2("val", "");
            document.getElementById('txtCCiMaquina').value = null;
        }

    });

    $('#txtDetalleTurnos').on("change", function (e) {

        if (e.val == "") {
            $("#txtDetalleTurnos").select2("val", "");
            document.getElementById('txtCCiTurno').value = null;
        }

    });

    $('#txtDetalleTurnos').select2({
        width: '80%',
        allowClear: true,
        multiple: true,
        //minimumInputLength: 3,
        placeholder: "Selccione Turno",

        ajax: {
            url: '/Produccion/GetListaTurnos',
            dataType: 'json',

            data: function (term, page) {
                return {
                    q: term, // search term
                };
            },
            results: function (data, page) { // parse the results into the format expected by Select2.

                return { results: data.items };

            },
            cache: true
        },
        dropdownCssClass: "bigdrop", // apply css that makes the dropdown taller
        escapeMarkup: function (m) { return m; } // we do not want to escape markup since we are displaying html in results
    });

    $('#txtSelectMaquina').select2({
        width: '80%',
        allowClear: true,
        multiple: true,
        //minimumInputLength: 3,
        placeholder: "Selccione Máquina",

        ajax: {
            url: '/Produccion/GetMaquina',
            dataType: 'json',

            data: function (term, page) {
                return {
                    q: term, // search term
                };
            },
            results: function (data, page) { // parse the results into the format expected by Select2.
              
                return { results: data.items };

            },
            cache: true
        },
        dropdownCssClass: "bigdrop", // apply css that makes the dropdown taller
        escapeMarkup: function (m) { return m; } // we do not want to escape markup since we are displaying html in results
    });

    $('input[name="daterange"]').daterangepicker({
        "startDate": moment().startOf('isoWeek'),
        "endDate": new Date(date.getFullYear(), date.getMonth(), date.getDate() - date.getDay() + 7),
        locale: { format: 'DD/MM/YYYY' }
    });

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

    $('#btnConsultar').on('click', function () {
        var sMaquinas = document.getElementById('txtMaquina').value;
        var sTurnos = document.getElementById('txtCCiTurno').value;

        var txtDocNum = 0;
        var txtFechaInicio = $('#txtDFxRangeFilter').data('daterangepicker').startDate._d.format("yyyymmdd");
        var txtFechaFin = $('#txtDFxRangeFilter').data('daterangepicker').endDate._d.format("yyyymmdd");

        if (txtFechaInicio == null) { txtFechaInicio = ""; }
        if (txtFechaFin == null) { txtFechaInicio = ""; }
        if (txtDocNum == 0) { txtDocNum = 0; }

        var table1 = $("#tblDetProduccionDiaria").dataTable();

        var jsonCad = "{'CCiMaquinas':'" + sMaquinas + "'" 
        jsonCad = jsonCad + ", 'CCiTurnos': '" + sTurnos + "'" 
        jsonCad = jsonCad + ", 'DFxInicio':'" + txtFechaInicio + "'"
        jsonCad = jsonCad + ", 'DFxFin':'" + txtFechaFin + "'"
        jsonCad = jsonCad + ", 'DocNum': " + txtDocNum
        jsonCad = jsonCad + "}";
       // console.log(jsonCad);

        // $('#tblDetProduccionDiaria').DataTable().fnDestroy();
       

        $.ajax({
            type: "POST",
            url: "/Produccion/GeneraConsulta/",
            data: jsonCad,
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            error: function (xhr, result, status) {
                alert('pilas ' + xhr.statusText + ' ' + xhr.responseText + ' ' + xhr.status);
            }
        }).done(function (result) {

            jdata = result.data;
            table1.fnDestroy();

            table1 = $('#tblDetProduccionDiaria').dataTable({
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
                "data": result.data,

                "language": {
                    "decimal": ".",
                    "thousands": ","
                },
                responsive: true,
                "columns": [
                    { "data": "CTxMes", "className": 'CTxMes', "title": "Mes" },
                    {
                        "data": "DFxProduccion",
                        "type": 'date', "className": 'DFxProduccion', "title": "Fecha Prod"

                        , "render": function (data, type, row) {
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
                    { "data": "CCiMaquina", "className": 'CCiMaquina', "title": "Máquina" },
                    { "data": "DocNum", "className": 'DocNum', "title": "Id OF SAP" },
                    { "data": "ItemName", "className": 'ItemName', "title": "Dsc Item" },
                    { "data": "NNuCantPlanificada", "className": 'NNuCantPlanificada', "title": "Cant. Planificada" },
                    { "data": "NNuCantUniBuenas", "className": 'NNuCantUniBuenas', "title": "Un. buenas" },
                    { "data": "NNuCantUniMalas", "className": 'NNuCantUniMalas', "title": "Un. Malas" },
                    { "data": "NNuPorUnidades", "className": 'NNuPorUnidades', "title": "% Uni" },

                    { "data": "NVtKgReproceso", "className": 'NVtKgReproceso', "title": "Kg ReProceso" },
                    { "data": "NVtSobrantes", "className": 'NVtSobrantes', "title": "Kg Sobrante" },
                    { "data": "NVtKgScraps", "className": 'NVtKgScraps', "title": "Kg Corte" },


                    { "data": "NNuCicloSt", "className": 'NNuCantUniBuenas', "title": "Ciclo St" },
                    { "data": "NNuCicloReal", "className": 'NNuCicloReal', "title": "Ciclo Real" },
                    { "data": "NNuPorCiclo", "className": 'NNuPorCiclo', "title": "% Ciclo St" },

                ]
                , fixedColumns: true
                , destroy: false
                , iDisplayLength: 100
            });
        });


    });
})





