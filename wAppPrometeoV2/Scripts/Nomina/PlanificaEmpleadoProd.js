
// var table = $('#tblPrDetMotivoParada').DataTable({});
var iRow;
var rowIndexSelected;
var data;
var date = new Date();
var start = moment().subtract(29, 'days');
var end = moment();
var CTpRegistro = "";
var CCiTurno1 = "";
var CCiTurno2 = "";
var CCiTurno3 = "";


$(document).ready(function () {
    var date = new Date();
    var currentMonth = date.getMonth();
    var currentDate = date.getDate();
    var currentYear = date.getFullYear();
    let  disabledArr = new Array();  //["20/12/2021", "21/12/2021", "22/12/2021", "23/12/2021"];


    // recupero información de las fechas registradas 
    $.ajax({
        type: "GET",
        url: "/Nomina/GetFechaPlanEmplRegistrada/",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        error: function (xhr, result, status) {
            alert('pilas ' + xhr.statusText + ' ' + xhr.responseText + ' ' + xhr.status);
        }
    }).done(function (result) {
        console.log(result.item);
        console.log(result.bResultado);
        console.log(result.strResult);


        disabledArr = jQuery.map(result.item, function (n, i) {
            return n.CTxPlanifica;
        });


        
    });



    $('input[name="daterange"]').daterangepicker(
        {
            minDate: new Date(currentYear, currentMonth, 1),
            //startDate: moment(date),
            //endDate: moment(date).add(2, 'days'),
          
            isInvalidDate: function (arg) {
               
                var currDate = moment(arg._d).format('DD/MM/YYYY');
               
                if (disabledArr.indexOf(currDate) != -1 )
                {  
                    console.log(currDate);
                    return true; 
                }

                //var currDate = moment(ele._d).format('DD/MM/YYYY');
                //console.log(currDate);

                //return ["31/12/2021"].indexOf(currDate) != -1;
            },
            locale: {
                format: 'DD/MM/YYYY'
            }
        }
    );

    $("#tblDetOtrosRegistros").dataTable({
        "autoWidth": false,
        "info": false,
        "JQueryUI": true,
        "ordering": true,
        "paging": false,
        "scrollY": "500px",
        "scrollX": true,
        "scrollCollapse": true,
        "responsive": true,
        "processing": true,
    });


    $('#txtSelectEmpleado1').select2()

    $('#txtSelectEmpleado1').select2({
        placeholder: '-- Seleccione Empleado', 
        allowClear: true
    });


    $("#txtSelectTurno").on("select2-selecting", function (e) {
        document.getElementById('txtCabTurno').value = e.val;
    });
    $("#txtSelectModTurno").on("select2-selecting", function (e) {
        var ModTurno = e.val;

        document.getElementById('txtModTurno').value = e.val;
       // $('#txtModTurno').val(ModTurno);
        
        $.ajax({
            type: "GET",
            url: "/Nomina/GetModelosTurnos",
            data: {
                CDsModTurno: null, 
                CCiModeloTurno: ModTurno
            },
            dataType: "json",

            success: function (data) {

                $('#lblNumTurnos').val(data.items[0].NumTurnos);
                $('#lblHorasTurno').val(data.items[0].HoraTurno);



            }
        });

    });
    $("#txtSelectDetTurno").on("select2-selecting", function (e) {
        document.getElementById('txtDetTurno').value = e.val;

    });
    $("#txtSelectCargo").on("select2-selecting", function (e) {
        document.getElementById('txtCargo').value = e.val;
    });
    $("#txtSelectEmpleado").on("select2-selecting", function (e) {
        document.getElementById('txtEmpleado').value = e.val;
    });
    $("#txtSelectTpPlanifica").on("select2-selecting", function (e) {
        document.getElementById('txtCTpPlanifica').value = e.val;
    });


    $('#txtSelectTurno').on("change", function (e) {
        if (e.val == "") {
            $("#txtSelectTurno").select2("val", "");
            document.getElementById('txtCabTurno').value = null;
        }
        else {
            loadDetalle();
        }

    });

    $('#txtSelectModTurno').on("change", function (e) {
        if (e.val == "") {
            $("#txtSelectModTurno").select2("val", "");
            document.getElementById('txtModTurno').value = null;

            $('#lblNumTurnos').val("0");
            $('#lblHorasTurno').val("0");

        }
    });
    $('#txtSelectDetTurno').on("change", function (e) {
        if (e.val == "") {
            $("#txtSelectDetTurno").select2("val", "");
            document.getElementById('txtDetTurno').value = null;
        }
    });
  
    $('#txtSelectCargo').on("change", function (e) {
        if (e.val == "") {
            $("#txtSelectCargo").select2("val", "");
            document.getElementById('txtCargo').value = null;
        }
    });
    $('#txtSelectEmpleado').on("change", function (e) {
        if (e.val == "") {
            $("#txtSelectEmpleado").select2("val", "");
            document.getElementById('txtEmpleado').value = null;
        }
    });
    $('#txtSelectTpPlanifica').on("change", function (e) {
        if (e.val == "") {
            $("#txtSelectTpPlanifica").select2("val", "");
            document.getElementById('txtCTpPlanifica').value = null;
        }
    });

    $('#txtSelectTurno').select2({
        width: '100%',
        allowClear: true,
        // minimumInputLength: 3,
        placeholder: "Seleccione Turno",

        ajax: {
            url: '/Nomina/GetCabTurnos',
            dataType: 'json',

            data: function (term, page) {
                return {
                    q: term, oper: null // search term
                };
            },
            results: function (data, page) { // parse the results into the format expected by Select2.
                // since we are using custom formatting functions we do not need to alter the remote JSON data
                return { results: data.cabe };
            },
            cache: true
        },
        dropdownCssClass: "bigdrop", // apply css that makes the dropdown taller
        escapeMarkup: function (m) { return m; } // we do not want to escape markup since we are displaying html in results
    });
    $('#txtSelectModTurno').select2({
        width: '100%',
        allowClear: true,
        // minimumInputLength: 3,
        placeholder: "-- Mode Turno -- ",

        ajax: {
            url: '/Nomina/GetModelosTurnos',
            dataType: 'json',

            data: function (term, page) {
                return {
                    CDsModTurno: term,
                    CCiModeloTurno: null
                    //oper: null // search term
                };
            },
            results: function (data, page) { // parse the results into the format expected by Select2.
                // since we are using custom formatting functions we do not need to alter the remote JSON data

              
                return {
                    results: data.items
                    
                };
            },
            cache: true
        },
        dropdownCssClass: "bigdrop", // apply css that makes the dropdown taller
        escapeMarkup: function (m) { return m; } // we do not want to escape markup since we are displaying html in results
    });
    $('#txtSelectDetTurno').select2({
        width: '100%',
        allowClear: true,
        // minimumInputLength: 3,
        placeholder: "-- Turno -- ",

        ajax: {
            url: '/Nomina/GetTurnos',
            dataType: 'json',

            data: function (term, page) {
                var ModTurno = $('#txtModTurno').val(); 

                return {
                    CCiModeloTurno: ModTurno,
                    CDsTurno: term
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
    $('#txtSelectCargo').select2({
        width: '100%',
        allowClear: true,
        // minimumInputLength: 3,
        placeholder: "Seleccione Cargo",

        ajax: {
            url: '/Nomina/GetCargoDefiniciones',
            dataType: 'json',

            data: function (term, page) {
                return {
                    CDsCargo: term, oper: null // search term
                };
            },
            results: function (data, page) { // parse the results into the format expected by Select2.
                // since we are using custom formatting functions we do not need to alter the remote JSON data
                return { results: data.detaCargosDefinicion };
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
        placeholder: "Seleccione Empleado",

        ajax: {
            url: '/Nomina/GetEmpleadoOtros',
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
    $('#txtSelectTpPlanifica').select2({
        width: '100%',
        allowClear: true,
        // minimumInputLength: 3,
        placeholder: "Seleccione Tipo Planificacion",

        ajax: {
            url: '/Nomina/GetTipoPlanificacion',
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
    
    $('#btnGeneraDetalle').click(function () {
        var txtTurno = document.getElementById("txtModTurno").value;

        var jsonCad = "{'CCiModTurno':'" + txtTurno + "'"
        jsonCad = jsonCad + "}";

       
        $.ajax({
            type: "POST",
            url: "/Nomina/GeneraDetalle/",
            data: jsonCad,
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            error: function (xhr, result, status) {
                alert('pilas ' + xhr.statusText + ' ' + xhr.responseText + ' ' + xhr.status);
            }
        }).done(function (result) {

            var tableHeadersMaquina = '';
          
            $('#lblNumTurnos').val(result.iContTurnos);
            $('#lblHorasTurno').val(result.iNumHorasTurno);
           
            tableHeadersMaquina = '<tr>';
            $.each(result.ColumnsTurno, function (i, val) {
                tableHeadersMaquina += '<th>' + val + '</th>';
            });
            tableHeadersMaquina += '</tr>';
            
            // console.log(tableHeadersMaquina);

            $("#DetMaquina").empty();
          
            var sCadTable = '';
            sCadTable +=  '<table id="tblDetMaquina" class="display" cellspacing="0" width="100%">'; 
            sCadTable +=  '<thead>';
            sCadTable +=  tableHeadersMaquina;
            sCadTable +=  '</thead>';
            sCadTable += '</table>';

            $("#DetMaquina").append(sCadTable);
         
            if (result.iContTurnos == 2)
            {
                $('#tblDetMaquina').dataTable({
                    "autoWidth": false,
                    "info": false,
                    "JQueryUI": true,
                    "ordering": true,
                    "paging": false,
                    "scrollY": "500px",
                    "scrollX": true,
                    //select: { style: 'single' },
                    "scrollCollapse": true,
                    "responsive": true,
                    "processing": true,
                    "data": result.data,
                    "columns": [
                        { "data": "NNuSecuencia", "className": 'NNuSecuencia' },
                        { "data": "CTpRegistro", "className": 'CTpRegistro'},
                        { "data": "CCiRegistro", "className": 'CCiRegistro'},
                        { "data": "CTxTurno1", "className": 'CTxTurno1'},
                        {  "className": 'CDsContratoEmpleado1',
                            "render": function (data, type, row) {

                                var scad = '<select class="dt1-select2" id="txtSelectEmpleado1">';

                                for (var i = 0; i < row.ListaEmpleado.length; i++) {
                                    scad = scad + ' <option value="' + row.ListaEmpleado[i].CtrNro + '">'
                                    scad = scad + row.ListaEmpleado[i].CDsEmpleado + '</option>';
                                }
                                scad = scad + ' </select >';
                                return scad;
                                
                            }, 
                        },

                        { "data": "CTxTurno2", "className": 'CTxTurno2'},
                        {
                            "className": 'CDsContratoEmpleado2',
                            "render": function (data, type, row) {

                                var scad = '<select class="dt2-select2" id="txtSelectEmpleado2">';

                                for (var i = 0; i < row.ListaEmpleado.length; i++) {
                                    scad = scad + ' <option value="' + row.ListaEmpleado[i].CtrNro + '">'
                                    scad = scad + row.ListaEmpleado[i].CDsEmpleado + '</option>';
                                }
                                scad = scad + ' </select >';
                                return scad;
                            }
                        },
                    ],
                    drawCallback: function () {
                        $('.dt1-select2, .dt2-select2').select2({
                            width: "100%", allowClear: true,
                        });

                        $('.dt1-select2').on("change", function (row, data) {
                            var $row = $(this).parents("tr");
                            var rowData = $('#tblDetMaquina').DataTable().row($row).data();
                            rowData.NNuIdContratoEmpleado1 = $(this).val();
                        });
                        
                        $('.dt2-select2').on("change", function (row, data) {
                            var $row = $(this).parents("tr");
                            var rowData = $('#tblDetMaquina').DataTable().row($row).data();
                            rowData.NNuIdContratoEmpleado2 = $(this).val();
                        });
                    } ,
                    "columnDefs": [

                        { "visible": false, "targets": [1,3,5] }
                    ]
                }); 
            }

            if (result.iContTurnos == 3)
            {
                $('#tblDetMaquina').dataTable({
                    "autoWidth": false,
                    "info": false,
                    "JQueryUI": true,
                    "ordering": true,
                    "paging": false,
                    "scrollY": "500px",
                    "scrollX": true,
                    //select: { style: 'single' },
                    "scrollCollapse": true,
                    "responsive": true,
                    "processing": true,
                    "data": result.data,
                    "columns": [
                        { "data": "NNuSecuencia", "className": 'NNuSecuencia' },
                        { "data": "CTpRegistro", "className": 'CTpRegistro' },
                        { "data": "CCiRegistro", "className": 'CCiRegistro'},
                        { "data": "CTxTurno1", "className": 'CTxTurno1'},
                        {
                            "className": 'CDsContratoEmpleado1',
                            "render": function (data, type, row) {

                                var scad = '<select class="dt1-select2" id="txtSelectEmpleado1">';

                                for (var i = 0; i < row.ListaEmpleado.length; i++) {
                                    scad = scad + ' <option value="' + row.ListaEmpleado[i].CtrNro + '">'
                                    scad = scad + row.ListaEmpleado[i].CDsEmpleado + '</option>';
                                }
                                scad = scad + ' </select >';
                                return scad;
                            }
                        },

                        { "data": "CTxTurno2", "className": 'CTxTurno2', },

                        {
                            "className": 'CDsContratoEmpleado2', 
                            "render": function (data, type, row) {

                                var scad = '<select class="dt2-select2" id="txtSelectEmpleado2">';

                                for (var i = 0; i < row.ListaEmpleado.length; i++) {
                                    scad = scad + ' <option value="' + row.ListaEmpleado[i].CtrNro + '">'
                                    scad = scad + row.ListaEmpleado[i].CDsEmpleado + '</option>';
                                }
                                scad = scad + ' </select >';
                                return scad;
                            }
                        },

                        { "data": "CTxTurno3", "className": 'CTxTurno3' },

                        {
                            "className": 'CDsContratoEmpleado3', 
                            "render": function (data, type, row) {

                                var scad = '<select class="dt3-select2" id="txtSelectEmpleado3">';

                                for (var i = 0; i < row.ListaEmpleado.length; i++) {
                                    scad = scad + ' <option value="' + row.ListaEmpleado[i].CtrNro + '">'
                                    scad = scad + row.ListaEmpleado[i].CDsEmpleado + '</option>';
                                }
                                scad = scad + ' </select >';
                                return scad;
                            }
                        },


                    ],
                    drawCallback: function () {
                        $('.dt1-select2, .dt2-select2, .dt3-select2 ').select2({
                            width: "100%", allowClear: true,
                        });

                        $('.dt1-select2').on("change", function (row, data) {
                            var $row = $(this).parents("tr");
                            var rowData = $('#tblDetMaquina').DataTable().row($row).data();
                            rowData.NNuIdContratoEmpleado1 = $(this).val();
                        });

                        $('.dt2-select2').on("change", function (row, data) {
                            var $row = $(this).parents("tr");
                            var rowData = $('#tblDetMaquina').DataTable().row($row).data();
                            rowData.NNuIdContratoEmpleado2 = $(this).val();
                        });

                        $('.dt3-select2').on("change", function (row, data) {
                            var $row = $(this).parents("tr");
                            var rowData = $('#tblDetMaquina').DataTable().row($row).data();
                            rowData.NNuIdContratoEmpleado3 = $(this).val();
                        });

                    },
                    "columnDefs": [

                        { "visible": false, "targets": [1, 3, 5, 7] }
                    ]
                });
            }


        });

    });

    $('#btnGrabar').click(function () {

        var table = $('#tblDetMaquina').DataTable();
        var dd = table.rows().data().toArray();

        var tblDetOtrosRegistros = $('#tblDetOtrosRegistros').DataTable();
        var dataOtrReg = tblDetOtrosRegistros.rows().data().toArray();


        //var radios = document.querySelectorAll('input[type="radio"]:checked');
        //var value = radios.length > 0 ? radios[0].value : null;

        var txtFechaInicio = $('#txtDFxRangeFilter').data('daterangepicker').startDate._d.format("yyyy-mm-dd");
        var txtFechaFin = $('#txtDFxRangeFilter').data('daterangepicker').endDate._d.format("yyyy-mm-dd");
        var txtCTpPlanifica = $('#txtCTpPlanifica').val();
        var NNuIdPlanTurnoProd = $('#txtIdPlanific2').val();
        var lblHorasTurno = $('#lblHorasTurno').val(); 
        var lblNumTurnos = $('#lblNumTurnos').val(); 
        var txtModTurno = $('#txtModTurno').val(); 
        var txtComentariosCab = $('#txtComentariosCab').val();

        //if (value == null || value == "") {
        //    swal("Canceled", "No ha seleccionado Tipo de Planificación - Produccion / Mantenimiento ", "error");
        //    return; 
        //}

        if (txtCTpPlanifica == null || txtCTpPlanifica == "") {
            swal("Planificación Empleado Producción"
                , "No ha seleccionado Tipo de Planificación - Produccion / Mantenimiento ", "error");
            return; 
        }

        /* Cabecera -> TblNoCabPlanTurnoProd */
        var cabe = {}; 
        cabe.NNuIdPlanTurnoProd = NNuIdPlanTurnoProd; 
        cabe.CTpPlanificacion = txtCTpPlanifica; 
        cabe.CCiModeloTurno = txtModTurno; 
        cabe.CCiTurno = ""; 

        var fechainiproduccion = new Date(txtFechaInicio + ' 00:00');
        cabe.DFxInicio = fechainiproduccion; 

        var fechafinproduccion = new Date(txtFechaFin + ' 00:00');
        cabe.DFxFin = fechafinproduccion; 

        cabe.NNuHorasTurno = lblHorasTurno; 
        cabe.NNuTurnos = lblNumTurnos; 
        cabe.CTxObservacion = txtComentariosCab;
        cabe.CTxComentario = ""; 

        var data = new Array();
        /* Detalle -> TblNoDetPlanTurnoProd */
        $.each(dd, function (index, value) {
            var detMaquinista = {};
            detMaquinista.NNuIdPlanTurnoProd = NNuIdPlanTurnoProd;
            detMaquinista.NNuSecuencia = value["NNuSecuencia"]; 

            detMaquinista.CTpRegistro = value["CTpRegistro"]; 
            detMaquinista.CCiRegistro = value["CCiRegistro"]; 
            detMaquinista.CTxTurno = value["CTxTurno1"]; 
            detMaquinista.NNuIdContratoEmpleado = value["NNuIdContratoEmpleado1"];
            detMaquinista.CTxTurnoEmpleado = detMaquinista.CTxTurno + '|' + detMaquinista.NNuIdContratoEmpleado; 
            detMaquinista.CTxObservacion = "";
            detMaquinista.CTxComentario = "";

            data.push(detMaquinista);
        });

        $.each(dd, function (index, value) {
            var detMaquinista = {};
            detMaquinista.NNuIdPlanTurnoProd = NNuIdPlanTurnoProd;
            detMaquinista.NNuSecuencia = value["NNuSecuencia"];

            detMaquinista.CTpRegistro = value["CTpRegistro"];
            detMaquinista.CCiRegistro = value["CCiRegistro"];
            detMaquinista.CTxTurno = value["CTxTurno2"];
            detMaquinista.NNuIdContratoEmpleado = value["NNuIdContratoEmpleado2"];
            detMaquinista.CTxTurnoEmpleado = detMaquinista.CTxTurno + '|' + detMaquinista.NNuIdContratoEmpleado;
            detMaquinista.CTxObservacion = "";
            detMaquinista.CTxComentario = "";
            data.push(detMaquinista);
        });

        if (lblNumTurnos == 3) {

            $.each(dd, function (index, value) {
                var detMaquinista = {};
                detMaquinista.NNuIdPlanTurnoProd = NNuIdPlanTurnoProd;
                detMaquinista.NNuSecuencia = value["NNuSecuencia"];

                detMaquinista.CTpRegistro = value["CTpRegistro"];
                detMaquinista.CCiRegistro = value["CCiRegistro"];
                detMaquinista.CTxTurno = value["CTxTurno3"];
                detMaquinista.NNuIdContratoEmpleado = value["NNuIdContratoEmpleado3"];
                detMaquinista.CTxTurnoEmpleado = detMaquinista.CTxTurno + '|' + detMaquinista.NNuIdContratoEmpleado;
                detMaquinista.CTxObservacion = "";
                detMaquinista.CTxComentario = "";
                data.push(detMaquinista);
            });
        }



        var data2 = new Array();
        $.each(dataOtrReg, function (index, value) {
            var detOtrosRegistros = {};
            detOtrosRegistros.NNuIdPlanTurnoProd = NNuIdPlanTurnoProd; 
            detOtrosRegistros.CTpRegistro = "DETPLAPROD";
            detOtrosRegistros.CCiRegistro = value[1];
            detOtrosRegistros.CTxTurno = value[3];
            detOtrosRegistros.NNuIdContratoEmpleado = value[5];
            detOtrosRegistros.CTxTurnoEmpleado = value[7];
            detOtrosRegistros.CTxObservacion = "";
            detOtrosRegistros.CTxComentario = value[8];
            detOtrosRegistros.CCeDetPlanTurnosOtros = "A";

            data2.push(detOtrosRegistros);
        });



    /* compara fechas */
        var mdyIni = txtFechaInicio.split('-');
        var mdyFin = txtFechaFin.split('-');
        var fechaIni = new Date(mdyIni[2], mdyIni[0] - 1, mdyIni[1]);
        var fechaFin = new Date(mdyFin[2], mdyFin[0] - 1, mdyFin[1]);
        var NNuDias = Math.round((fechaFin - fechaIni) / (1000 * 60 * 60 * 24)) + 1;

       
        var myJsonData = {
            cabe: cabe,
            detMaquinista: data,
            detOtros: data2,
            NNuDiasRegistro: NNuDias
        };

        var previousWindowKeyDown = window.onkeydown;

        swal({
            title: "Planficacion Empleado de producción ",
            text: "¿Desea Guardar el registro?",
            type: "info",
            showCancelButton: true,
            closeOnConfirm: false,
            showLoaderOnConfirm: true
        }, function (isConfirm) {
            window.onkeydown = previousWindowKeyDown;
            if (isConfirm) {

                $.ajax({
                    url: "/Nomina/GeneraPlanificacion",
                    type: "POST",
                    data: JSON.stringify(myJsonData),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (data) {
                        if (data.bResultado) {
                            swal("Saved", data.Message, "success");
                            // nuevo();

                            var myUrl = '/Nomina/PlanificaPersonalProd'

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

    });


    $('#btnAgregaOtros').on('click', function () {
        var table = $('#tblDetOtrosRegistros').DataTable();
        var dd = table.rows().data().toArray();
        var msg = "";

        var txtDetTurno = $('#txtDetTurno').val();
        var txtCDsDetTurno = $('#txtSelectDetTurno').select2('data').text;
        var txtCargo = $('#txtCargo').val();
        var txtCDsCargo = $('#txtSelectCargo').select2('data').text;
        var txtEmpleado = $('#txtEmpleado').val();
        var txtCDsEmpleado = $('#txtSelectEmpleado').select2('data').text;

        var TurnoEmpleado = txtDetTurno + '|' + txtEmpleado;

        var txtObsercacionOtr = $('#txtObsercacionOtr').val();


        if (txtCDsDetTurno == "") {
            swal("Planificación Empleado Producción"
                , "No ha seleccionado el Detalle Turno", "error");
            return; 
        }


        var counter = table.rows().count();
        counter = counter + 1;

        table.row.add([
            counter,
            txtCargo,
            txtCDsCargo,
            txtDetTurno,
            txtCDsDetTurno,
            txtEmpleado,
            txtCDsEmpleado,
            TurnoEmpleado,
            txtObsercacionOtr, 
            '<button type="button" class="btn btn-danger btn-sm"><i class="fa fas fa-trash" aria - hidden="true" ></i ></button>'
        ]).draw(false);


        $("#txtSelectDetTurno").select2("val", "");
        $("#txtSelectCargo").select2("val", "");
        $("#txtSelectEmpleado").select2("val", "");

        document.getElementById('txtDetTurno').value = null;
        document.getElementById('txtCargo').value = null;
        document.getElementById('txtEmpleado').value = null;
        $('#txtObsercacionOtr').val('');
        
    });


    $('#tblDetOtrosRegistros').on('click', 'button', function () {
        var table = $('#tblDetOtrosRegistros').DataTable();
        var row = $(this).parents('tr');

        if ($(row).hasClass('child')) {
            table.row($(row).prev('tr')).remove().draw();
        } else {
            table.row($(this).parents('tr')).remove().draw();
        }

        var data = table.rows().data();
        data.each(function (value, index) {
            var rowData = $('#tblDetOtrosRegistros').DataTable().row(index).data();
            rowData.LineNum = +(parseInt(index) + 1);
            $('#tblDetOtrosRegistros').DataTable().row(index).data(rowData).draw();
        });

    });

    function nuevo() {

        $("#DetMaquina").empty();
        // $("#tblDetOtrosRegistros").empty();

        $("#txtSelectTurno").select2("val", "");
        document.getElementById('txtCabTurno').value = null;

        $("#txtSelectModTurno").select2("val", "");
        document.getElementById('txtModTurno').value = null;
        document.getElementById('lblNumTurnos').value = null;
        document.getElementById('lblHorasTurno').value = null;

        $("#txtSelectDetTurno").select2("val", "");
        document.getElementById('txtDetTurno').value = null;


        $("#txtSelectCargo").select2("val", "");
        document.getElementById('txtCargo').value = null;

        $("#txtSelectEmpleado").select2("val", "");
        document.getElementById('txtEmpleado').value = null;

        $("#txtSelectTpPlanifica").select2("val", "");
        document.getElementById('txtCTpPlanifica').value = null;

        
        var startDate = picker.startDate;
        var endDate = picker.endDate;

        document.getElementById('txtFechaInicio').value = startDate;
        document.getElementById('txtFechaFin').value = endDate;


    }

    

});