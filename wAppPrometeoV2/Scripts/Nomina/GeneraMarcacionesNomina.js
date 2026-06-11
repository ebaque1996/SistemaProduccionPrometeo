// var table = $('#tblPrDetMotivoParada').DataTable({});
var iRow;
var rowIndexSelected;
var data;
var date = new Date();
var start = moment().subtract(29, 'days');
var end = moment();

$(document).ready(function () {
    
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

    $('#txtSelectEmpleado').on("change", function (e) {

        if (e.val == "") {
            $("#txtSelectEmpleado").select2("val", "");
            document.getElementById('txtEmpleado').value = null;
        }
    });

    $("#txtSelectTpPlanifica").on("select2-selecting", function (e) {
        document.getElementById('txtCTpPlanifica').value = e.val;
    });

    $('#txtSelectTpPlanifica').on("change", function (e) {
        if (e.val == "") {
            $("#txtSelectTpPlanifica").select2("val", "");
            document.getElementById('txtCTpPlanifica').value = null;
        }
    });
    $('#txtSelectTpPlanifica').select2({
        width: '100%',
        allowClear: true,
        // minimumInputLength: 3,
        placeholder: "Seleccione Tipo Planificacion",

        ajax: {
            url: '/Nomina/GetTipoPlanificacion2',
            dataType: 'json',

            data: function (term, page) {
                return {
                    TipoPlanifica: term
                };
            },
            results: function (data, page) { // parse the results into the format expected by Select2.
                // since we are using custom formatting functions we do not need to alter the remote JSON data
                return { results: data.DetPlanifica };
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

    $('#ExportaExcel').click(function () {
        var txtCTpPlanifica = $("#txtCTpPlanifica").val();
        
        ExportaExcel(txtCTpPlanifica);
    });

    $('#ExportaPlanProdPDF').click(function () { ExportaPDF("PROD") });
    $('#ExportaPlanAdminPDF').click(function () { ExportaPdfAdmin("ADMIN") });

    $('#btnBusqueda').click(function () {
        var txtCTpPlanifica = $("#txtCTpPlanifica").val();

        consultar(txtCTpPlanifica);
    });


    function ExportaExcel(sCTpReporte) {
        var txtFechaInicio = $('#txtDFxRangeFilter').data('daterangepicker').startDate._d.format("yyyy-mm-dd");
        var txtFechaFin = $('#txtDFxRangeFilter').data('daterangepicker').endDate._d.format("yyyy-mm-dd");
        var txtEmpleado = document.getElementById("txtEmpleado").value;
       
        if (txtFechaInicio == null) { txtFechaInicio = ""; }
        if (txtFechaFin == null) { txtFechaInicio = ""; }
        if (txtEmpleado == '') { txtEmpleado = ""; }

        var txtCTpPlanifica = $("#txtCTpPlanifica").val();
        if (txtCTpPlanifica == "")
        {
            swal("Generación de Marcaciones"
                , "No ha seleccionado Fecha de Planificación - Produccion / Mantenimiento ", "error");
            return;
        }


        $.ajax({
            type: "POST",
            url: "/Nomina/ExportaExcel",
            data: {
                DFxInicio: txtFechaInicio,
                DFxFin: txtFechaFin, 
                CCiIdentificacion: txtEmpleado, 
                CtpConsulta: sCTpReporte
            },
            success: function (data) {
                console.log("baseurl");

                let baseurl = '/Nomina/Download'
                baseurl = baseurl + "?FileNameExcel=" + data.fileName;

                location.href = baseurl;
                // window.location = '/Nomina/Download';

            }
        });



    }
    function ExportaPDF(sCTpReporte) {
        var txtFechaIni = $('#txtDFxRangeFilter').data('daterangepicker').startDate._d.format("yyyy-mm-dd");
        var txtFechaFin = $('#txtDFxRangeFilter').data('daterangepicker').endDate._d.format("yyyy-mm-dd");
        var txtEmpleado = document.getElementById("txtEmpleado").value;

        if (txtFechaInicio == null) { txtFechaIni = ""; }
        if (txtFechaFin == null) { txtFechaFin = ""; }
        if (txtEmpleado == '') { txtEmpleado = ""; }

        var txtCTpPlanifica = $("#txtCTpPlanifica").val();
        if (txtCTpPlanifica == "") {
            swal("Generación de Marcaciones"
                , "No ha seleccionado Fecha de Planificación - Produccion / Mantenimiento ", "error");
            return;
        }

        var baseurl = '/Nomina/ExportPDF';

        var dataJson = '';
        dataJson = dataJson + '?CTxFechaInicio=' + txtFechaIni;
        dataJson = dataJson + '&CTxFechaFin=' + txtFechaFin;
        dataJson = dataJson + '&CCiDocumento=' + txtEmpleado;
        dataJson = dataJson + '&CTpReporte=' + sCTpReporte;

        window.location =  baseurl + dataJson;
        
    }
    function ExportaPdfAdmin(sCTpReporte) {
        var txtFechaIni = $('#txtDFxRangeFilter').data('daterangepicker').startDate._d.format("yyyy-mm-dd");
        var txtFechaFin = $('#txtDFxRangeFilter').data('daterangepicker').endDate._d.format("yyyy-mm-dd");
        var txtEmpleado = document.getElementById("txtEmpleado").value;

        if (txtFechaInicio == null) { txtFechaIni = ""; }
        if (txtFechaFin == null) { txtFechaFin = ""; }
        if (txtEmpleado == '') { txtEmpleado = ""; }

        var txtCTpPlanifica = $("#txtCTpPlanifica").val();
        if (txtCTpPlanifica == "") {
            swal("Generación de Marcaciones"
                , "No ha seleccionado Fecha de Planificación - Produccion / Mantenimiento ", "error");
            return;
        }

        var baseurl = '/Nomina/ExportPdfAdmin';

        var dataJson = '';
        dataJson = dataJson + '?CTxFechaInicio=' + txtFechaIni;
        dataJson = dataJson + '&CTxFechaFin=' + txtFechaFin;
        dataJson = dataJson + '&CCiDocumento=' + txtEmpleado;
        dataJson = dataJson + '&CTpReporte=' + sCTpReporte;

        window.location = baseurl + dataJson;
        

    }


    function consultar(sCTpReporte) {
        var txtFechaInicio = $('#txtDFxRangeFilter').data('daterangepicker').startDate._d.format("yyyy-mm-dd");
        var txtFechaFin = $('#txtDFxRangeFilter').data('daterangepicker').endDate._d.format("yyyy-mm-dd");
        var txtEmpleado = document.getElementById("txtEmpleado").value;
      
        if (txtFechaInicio == null) { txtFechaInicio = ""; }
        if (txtFechaFin == null) { txtFechaInicio = ""; }
        if (txtEmpleado == '') { txtEmpleado = ""; }

       
        if (sCTpReporte == "") {
            swal("Generación de Marcaciones"
                , "Debe de Seleccionar un tipo de Registro (Producción / Administración) ", "error");
            return;
        }
        var table1 = $("#tblDetMarcaciones").dataTable();

        var jsonCad = "{'DFxInicio':'" + txtFechaInicio + "'";
        jsonCad = jsonCad + ", 'DFxFin': '" + txtFechaFin + "'"
        jsonCad = jsonCad + ", 'CCiDocumento': '" + txtEmpleado + "'"
        jsonCad = jsonCad + ", 'sCtpConsulta': '" + sCTpReporte + "'"
        jsonCad = jsonCad + "}";

        $.ajax({
            type: "POST",
            url: "/Nomina/GetDetalleMarcacaciones",
            data: jsonCad,
            contentType: "application/json; charset=utf-8",
            dataType: "json",

            error: function (xhr, result, status) {
               // alert('pilas ' + xhr.statusText + ' ' + xhr.responseText + ' ' + xhr.status);
                swal("Generación de Marcaciones"
                    , "Error al generar consulta, favor verificar con Sistemas ", "error");

                console.log(xhr.statusText);
                console.log(xhr.responseText);
                console.log(xhr.status);
            }, success: function (data) {

                jdata = data.items;

                table1.fnDestroy();

                 table1 = $('#tblDetMarcaciones').dataTable({
                    orderable: false,
                    rowReorder: false,
                    retrieve: true,
                    scrollY: "500px",
                    scrollX: true,
                    scrollCollapse: true,
                    paging: false,
                    displayLength: 0,
                    searching: true,
                    fixedColumns: true,

                    select: { style: 'single' },
                     "data": data.items,

                    //"language": {
                    //    "decimal": ".",
                    //    "thousands": ","
                    //},

                    "columns": [
                        { "data": "CCiDocumento", "className": 'CCiDocumento', "title": "Cédula", orderable: false },
                        { "data": "CDsEmpleado", "className": 'CDsEmpleado', "title": "Empleado", orderable: false },
                        {  "title": "Fecha Marcacion", 
                            "data": "DFxMarcacion",
                            "type": 'date', "className": 'DFxMarcacion' 

                            , "render": function (data, type, row) {
                                var DFxMarcacion = "";
                                DFxMarcacion = moment(data).format('DD/MM/YYYY');

                                if (DFxMarcacion == "1899/12/31" || DFxMarcacion == "31/12/1899") {
                                    return "   ";
                                } else {
                                    return DFxMarcacion;
                                }
                                return DFxMarcacion;

                            }, orderable: false, "width": "5%"

                        },

                        {
                            "data": "DFxMarcacion",
                            "type": 'date', "className": 'DFxMarcacion', "title": "Hora Marcacion"

                            , "render": function (data, type, row) {
                                var DFxMarcacion = "";
                                DFxMarcacion = moment(data).format('hh:mm:ss');

                                if (DFxMarcacion == "1899/12/31" || DFxMarcacion == "31/12/1899") {
                                    return "   ";
                                } else {
                                    return DFxMarcacion;
                                }
                                return DFxMarcacion;

                            }, orderable: false, "width": "5%"

                        },
                        { "data": "CTpMarcacion", "className": 'CTpMarcacion', "title": "Tipo Marcación", orderable: false },
                        { "data": "CDsRegistro", "className": 'CDsRegistro', "title": "Tipo Registro", orderable: false },
                        { "data": "CDSCargo", "className": 'CDSCargo', "title": "Cargo", orderable: false },
                        { "data": "CDsArea", "className": 'CDsArea', "title": "Area", orderable: false },
                        { "data": "CDsDepartamento", "className": 'CDsDepartamento', "title": "Departamento", orderable: false },
                        
                    ]

                    //, "columnDefs": [{
                    //    targets: [1],
                    //    orderData: [1, 1]
                    //}, { "width": "10px", "targets": 2 }
                   // ]
                   , orderFixed: [1, 'asc']


                 });


            }
        });



    }
});