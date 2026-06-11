var iRow;
var rowIndexSelected;
var data;
var date = new Date();
var start = moment().subtract(29, 'days');
var end = moment();
var table;
var CTxPlanifica = ""; 
var DFxPlanifica = "";

$(document).ready(function () {

    $('input[name="daterange"]').daterangepicker(
        {
            locale: {
                format: 'DD/MM/YYYY'
            }
        }
    );

    table = $('#tblDetProgramacion').DataTable({});


    $('#txtDFxRangeFilter').on('apply.daterangepicker', function (ev, picker) {
        var startDate = picker.startDate;
        var endDate = picker.endDate;

        document.getElementById('txtFechaInicio').value = startDate._d.format("yyyy-mm-dd");
        document.getElementById('txtFechaFin').value = endDate._d.format("yyyy-mm-dd");

    });

    $('#txtDFxRangeFilter').on('cancel.daterangepicker', function (ev, picker) {
        document.getElementById('txtFechaInicio').value = null;
        document.getElementById('txtFechaFin').value = null;

        $("#txtDFxRangeFilter").datepicker('setDate', '');
    });


    var txtFechaInicio = $('#txtDFxRangeFilter').data('daterangepicker').startDate._d.format("yyyy-mm-dd");
    var txtFechaFin = $('#txtDFxRangeFilter').data('daterangepicker').endDate._d.format("yyyy-mm-dd");

    $('txtFechaInicio').val(txtFechaInicio); 
    $('txtFechaFin').val(txtFechaFin); 

    //CTxPlanifica = moment(date).format('YYYYMMDD');
    //DFxPlanifica = moment(date).format('DD/MM/YYYY'); 


    //$('#CTxPlanifica').val(start.format('DD-MM-YYYY') );
    //$('#DFxPlanifica2').val(start.format('DD-MM-YYYY'));



    $("#txtSelectEmpleado").on("select2-selecting", function (e) {
        //document.getElementById('txtEmpleado').value = e.val;
        //document.getElementById('txtEmpleado').value = e.val;
        //$('#txtCCiDocumentoEmpl').val(e);

        $('#txtEmpleado').val(e.object.id);
        $('#txtCCiDocumentoEmpl').val(e.object.CCiDocumento);


    });

    $('#txtSelectEmpleado').on("change", function (e) {
        if (e.val == "") {
            $("#txtSelectEmpleado").select2("val", "");
            document.getElementById('txtEmpleado').value = null;
            document.getElementById('txtCCiDocumentoEmpl').value = null;
        }
    });


    $("#txtSelectEmpleado").on("select2:select", function (e) {

        $('#txtEmpleado').val(e.params.data.id); 
        $('#txtCCiDocumentoEmpl').val(e.params.data.CCiDocumento);
    });



    $('#txtSelectEmpleado').select2({
        width: '100%',
        allowClear: true,
        // minimumInputLength: 3,
        placeholder: "Seleccione Empleado",

        ajax: {
            url: '/Nomina/GetEmpleadoEdicion',
            dataType: 'json',

            data: function (term, page) {
                return {
                    CDsEmpleado: term,//term, 
                    CCiRegistro: null
                };
            },
            results: function (data, page) { // parse the results into the format expected by Select2.
                // since we are using custom formatting functions we do not need to alter the remote JSON data
                return { results: data.Empleado };
            },
            cache: true
        },
        dropdownCssClass: "bigdrop", // apply css that makes the dropdown taller
        escapeMarkup: function (m) { return m; } // we do not want to escape markup since we are displaying html in results
    });

    table.on('click', '.btnDetailsRow', function () {


    });


    $('#btnAgregar').click(function () {

        //string PartialUrl = "~/Views/Partial/Recibo/_KgReprocesados.cshtml";
        // var txtDFxPlanifica = $.datepicker.formatDate("yy-mm-dd", $("#txtDFxRangeFilter").datepicker("getDate"));
        //var txtDFxPlanifica = $('#txtDFxRangeFilter').val();
        //var txtDFxPlanifica2 = $.datepicker.formatDate("yymmdd", $("#txtDFxRangeFilter").datepicker("getDate"));

        var txtFechaInicio = $('#txtDFxRangeFilter').data('daterangepicker').startDate._d.format("dd/mm/yyyy");
        var txtFechaFin = $('#txtDFxRangeFilter').data('daterangepicker').endDate._d.format("dd/mm/yyyy");

        $.ajax({
            type: 'GET',
            url: "/Nomina/AgregaPlanEmplProd",
            data: {
                DFxBusqueda: DFxPlanifica,
                CTxFechaPlanifica: CTxPlanifica,
                CTxInicio: txtFechaInicio, 
                CTxFin: txtFechaFin

            }, 
            dataType: 'html',

        }).done(function (response) {
            $('.table-placeholder').html(response);
            $('#AgregaPlanificaEmplModal').modal('show');
        }
        ).fail(function () {
            alert("error");


        });
       


    });



    $('#btnConsultar').click(function () {
       
        var txtCCiDocumento = $('#txtEmpleado').val(); 
        var txtCCiDocumentoEmpl = $('#txtCCiDocumentoEmpl').val(); 
        var txtFechaInicio = $('#txtDFxRangeFilter').data('daterangepicker').startDate._d.format("yyyy-mm-dd");
        var txtFechaFin = $('#txtDFxRangeFilter').data('daterangepicker').endDate._d.format("yyyy-mm-dd");

        //if (CTxPlanifica == null || CTxPlanifica == "") {
        //    swal("Planificación Empleado Producción"
        //        , "No ha seleccionado Fecha de Planificación - Produccion / Mantenimiento ", "error");
        //    return;
        //}

        GeneraConsulta(txtFechaInicio, txtFechaFin, txtCCiDocumentoEmpl);


        // console.log(txtDFxPlanifica);
    });


    $('#tblDetProgramacion').on('click', '.btnEdit', function () {
        var table = $('#tblDetProgramacion').DataTable();
        var data = table.row($(this).parents('tr')).data();
        var newData = new Array();


        newData.push(data);
        var myJsonData = { detOrdens: newData };
        var jsonCad = "{'NNuIdPlanTurnoProd':'" + data.NNuIdPlanTurnoProd + "'";
        jsonCad = jsonCad + "'NNuSecuencia':'" + data.NNuSecuencia + "'";
        jsonCad = jsonCad + "'NNuIdContratoEmpleado':'" + data.NNuIdContratoEmpleado + "'";
        jsonCad = jsonCad + "}";

        var rowIndexSelected;
        rowIndexSelected = $(this).closest('tr').index();

        $.ajax({
            type: 'GET',
            url: "/Nomina/EditaPlanificaEmpleadoModal",
            data: {
                NNuIdPlanTurnoProd: data.NNuIdPlanTurnoProd,
                NNuSecuencia: data.NNuSecuencia,
                NNuIdContratoEmpleado: data.NNuIdContratoEmpleado
            },
            dataType: 'html',

        }).done(function (response) {

            $('.table-placeholder2').html(response);
            $('#EditaPlanificaEmplModal').modal('show');

        }
        );

    });
 


    $("#EditaPlanificaEmplModal").on("hidden.bs.modal", function () {
      
        var txtCCiDocumento = $('#txtEmpleado').val();
        var txtFechaInicio = $('#txtDFxRangeFilter').data('daterangepicker').startDate._d.format("yyyy-mm-dd");
        var txtFechaFin = $('#txtDFxRangeFilter').data('daterangepicker').endDate._d.format("yyyy-mm-dd");


        GeneraConsulta(txtFechaInicio, txtFechaFin,txtCCiDocumento);
    });

    function GeneraConsulta(fechaInicio, fechaFin, ccidocumento)
    {
      
        $.ajax({
            type: "GET",
            url: "/Nomina/ConsultaPlanificacionEmpleado",
            dataType: "json",
            data: {
                DFxInicio: fechaInicio, 
                DFxFin: fechaFin, 
                CCiDocumento: ccidocumento
            },
            success: function (data) {
               

                $('#tblDetProgramacion').DataTable().destroy();

                $('#tblDetProgramacion').DataTable({

                    "autoWidth": false,
                    "searching": true,
                    "info": false,
                    "JQueryUI": true,
                    "ordering": false,
                    "paging": false,
                    "scrollY": "500px",
                    "scrollX": true,
                    //select: { style: 'single' },
                    "scrollCollapse": true,
                    "responsive": true,
                    "processing": true,
                    "data": data.datos,
                    "columns": [
                        { "data": "NNuIdPlanTurnoProd", "className": 'NNuIdPlanTurnoProd', "title": 'Id' },
                        { "data": "NNuSecuencia", "className": 'NNuSecuencia', "title": 'Sec' },
                        {
                            "data": "DFxPlanifica",
                            "type": 'date', "className": 'DFxPlanifica', "title": "F. Planifica "

                            , "render": function (data, type, row) {
                                var DFxPlanifica = "";
                                DFxPlanifica = moment(data).format('DD/MM/YYYY');

                                if (DFxPlanifica == "1899/12/31" || DFxPlanifica == "31/12/1899") {
                                    return "   ";
                                } else {
                                    return DFxPlanifica;
                                }
                                return DFxPlanifica;

                            }, orderable: false, "width": "5%"

                        },

                        { "data": "CCiDocumento", "className": 'CCiDocumento', "title": 'Cédula' },
                        { "data": "CDsEmpleado", "className": 'CDsEmpleado', "title": 'Empleado' },
                        { "data": "CCiRegistro", "className": 'CCiRegistro', "title": 'Código' },
                        { "data": "CDsRegistro", "className": 'CDsRegistro', "title": 'Tipo Registro' },
                        { "data": "CCiCentroCosto", "className": 'CCiCentroCosto', "title": 'Centro Costo' },

                        { "data": "CTxDetalleTurno", "className": 'CTxDetalleTurno', "title": 'Mod Turno | Turno ' },
                        { "data": "CCiModeloTurno", "className": 'CCiModeloTurno', "title": 'ModTurno' },
                        { "data": "CCiDetModeloTurno", "className": 'CCiDetModeloTurno', "title": 'Turno' },
                        {
                            "data": "btnEdit", "className": 'btnEdit', "title": "", "width": "5%"
                            , "render": function (data, type, row) {
                                var sCad = '';
                                sCad = '<button type="button" class="btn btn-info">';
                                sCad = sCad + '<i class="fa fas fa-pencil" aria - hidden="true" >';
                                sCad = sCad + ' </i ></button > ';
                                return sCad;
                            }
                        },
                    ]

                })

            }

        });



    }
});