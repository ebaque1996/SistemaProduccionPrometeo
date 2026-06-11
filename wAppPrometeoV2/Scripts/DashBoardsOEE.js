// var table = $('#tblPrDetMotivoParada').DataTable({});
var iRow;
var rowIndexSelected;
var data;
var date = new Date();
var start = moment().subtract(29, 'days');
var end = moment();
var sTitleToast = 'Dashboard OEE';

$(document).ready(function () {

    $('input[name="daterange"]').daterangepicker(
        {
            locale: {
                format: 'DD/MM/YYYY'
            }
        }
    );

    $('#txtProductoPadre').select2('disable');
    $('#txtSelectMaquina').select2('disable');
    $('#txtMolde').select2('enable');
    $('#txtSelectMaquina2').select2('enable');

    $("#txtSelectMaquina").on("select2-selecting", function (e) { document.getElementById('txtMaquina').value = e.val; });
    $("#txtProductoPadre").on("select2-selecting", function (e) { document.getElementById('txtProdPadre').value = e.val; });
    $("#txtSelectMaquina2").on("select2-selecting", function (e) { document.getElementById('txtMaquina2').value = e.val; });
    $("#txtMolde").on("select2-selecting", function (e) { document.getElementById('txtMol').value = e.val; });
    $("#txtSelectCTpConsulta").on("select2-selecting", function (e) { document.getElementById('txtCTpConsulta').value = e.val; });



  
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

    $('#txtSelectMaquina2').on("change", function (e) {

        if (e.val == "") {
            $("#txtSelectMaquina2").select2("val", "");
            document.getElementById('txtMaquina2').value = null;
        }
    });

    $('#txtProductoPadre').on("change", function (e) {
        if (e.val == "") {
            $("#txtProductoPadre").select2("val", "");
            document.getElementById('txtProdPadre').value = null;
        }
    });

    $('#txtMolde').on("change", function (e) {
        if (e.val == "") {
            $("#txtMolde").select2("val", "");
            document.getElementById('txtMol').value = null;
        }
    });

    $('#txtSelectCTpConsulta').on("change", function (e) {
        if (e.val == "") {
            $("#txtSelectCTpConsulta").select2("val", "");
            document.getElementById('txtCTpConsulta').value = null;
        }
    });


    $('#txtSelectMaquina').select2({
        width: '90%',
        allowClear: true,
        // minimumInputLength: 3,
        placeholder: "Máquina",

        ajax: {
            url: '/Dashboard/GetMaquinaCrearOF',
            dataType: 'json',

            data: function (term, page) {
                return {
                    q: term, // search term
                    CCiProdPadre: $("#txtProdPadre").val()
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

    $('#txtSelectMaquina2').select2({
        width: '90%',
        allowClear: true,
        // minimumInputLength: 3,
        placeholder: "Máquina",

        ajax: {
            url: '/Dashboard/GetMaquinaCrearOF',
            dataType: 'json',

            data: function (term, page) {
                return {
                    q: term, // search term
                    CCiMolde: $("#txtMol").val()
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

    $('#txtProductoPadre').select2({
        width: '90%',
        allowClear: true,
        minimumInputLength: 3,
        placeholder: "Producto Padre",

        ajax: {
            url: '/Dashboard/GetProductoPadre',
            dataType: 'json',
            data: function (term, page) {
                //var CCiMaquina: document.getElementById("txtMaquina").value
                //CCiMaquina = $("#txtMaquina").val();

                return {
                    keyword: term, // search term
                    CCiMaquina: $("#txtMaquina").val()
                };
            },
            results: function (data, page) { // parse the results into the format expected by Select2.
                // since we are using custom formatting functions we do not need to alter the remote JSON data
                return { results: data.items };
            },
            cache: true
        },
        dropdownCssClass: "bigdrop", // apply css that makes the dropdown taller
        "language": {
            "noResults": function () {
                return "No Results Found <a href='#' class='btn btn-danger'>Use it anyway</a>";
            }
        },
        escapeMarkup: function (m) { return m; } // we do not want to escape markup since we are displaying html in results
    });

    $('#txtMolde').select2({
        width: '90%',
        allowClear: true,
        minimumInputLength: 3,
        placeholder: "Molde",

        ajax: {
            url: '/Dashboard/GetMoldeCrearOF',
            dataType: 'json',
            data: function (term, page) {
                //var CCiMaquina: document.getElementById("txtMaquina").value
                //CCiMaquina = $("#txtMaquina").val();

                return {
                    keyword: term, // search term
                    CCiMaquina: $("#txtMaquina2").val()
                };
            },
            results: function (data, page) { // parse the results into the format expected by Select2.
                // since we are using custom formatting functions we do not need to alter the remote JSON data
                return { results: data.items };
            },
            cache: true
        },
        dropdownCssClass: "bigdrop", // apply css that makes the dropdown taller
        "language": {
            "noResults": function () {
                return "No Results Found <a href='#' class='btn btn-danger'>Use it anyway</a>";
            }
        },
        escapeMarkup: function (m) { return m; } // we do not want to escape markup since we are displaying html in results
    });

    $('#txtSelectCTpConsulta').select2({
        width: '100%',
        allowClear: true,
        // minimumInputLength: 3,
        placeholder: "Seleccione Tipo Consulta ",

        ajax: {
            url: '/Dashboard/GetTipoConsultaOEE',
            dataType: 'json',
            data: function (term, page) {
              
                return {
                    sBusqueda: term, // search term
  
                };
            },
            results: function (data, page) { // parse the results into the format expected by Select2.
                // since we are using custom formatting functions we do not need to alter the remote JSON data
                return { results: data.items };
            },
            cache: true
        },
        dropdownCssClass: "bigdrop", // apply css that makes the dropdown taller
        "language": {
            "noResults": function () {
                return "No Results Found <a href='#' class='btn btn-danger'>Use it anyway</a>";
            }
        },
        escapeMarkup: function (m) { return m; } // we do not want to escape markup since we are displaying html in results
    });

    doalert(false);

    function ConsultaDashboard() {


        $.ajax({
            type: "GET",
            url: "/Dashboard/ConsultaDatosOEE",
            dataType: "json",
            data: { CTpConsulta: "RESUM"  },
            success: function (data) {

                ResuemnOEE(data);

                DetalladoXmaquina(data.resumenXmaq);


            }
        });

    }

    function DetalladoXmaquina(detaXmaq) {


        $('#tblDetOEExMaq').DataTable().destroy();
        $('#tblDetOEExMaq').DataTable({
            orderable: false,
            paging: false,
            searching: false,
            "data": detaXmaq,
            "columns": [
                { "data": "CCiMaquina", "className": 'CCiMaquina', "title": "Maquina" },
                { "data": "NVtPorDispoibilidad", "className": 'NVtPorDispoibilidad', "title": "Disponibilidad" },
                { "data": "NVtPorRendimiento", "className": 'NVtPorRendimiento', "title": "Rendimiento" },
                { "data": "NVtPorCalidad", "className": 'NVtPorCalidad', "title": "Calidad" },
                { "data": "NvtPorOEE", "className": 'NvtPorOEE', "title": "%OEE" },
            ]

        });


    }


    $('#btnBusqueda').click(function () {
        var txtCTpConsulta = $('#txtCTpConsulta').val(); 

        var NNuIdOF = 0; 
        var txtFechaInicio = $('#txtDFxRangeFilter').data('daterangepicker').startDate._d.format("yyyymmdd");
        var txtFechaFin = $('#txtDFxRangeFilter').data('daterangepicker').endDate._d.format("yyyymmdd");
        var tipoBusqueda = $('input[name="chkEstado"]').is(':checked')
        

        var txtMaquina = $('#txtMaquina').val(); 
        var txtProdPadre = $('#txtProdPadre').val(); 
        var txtMaquina2 = $('#txtMaquina2').val(); 
        var txtMol = $('#txtMol').val(); 

        var CCiMaquina = txtMaquina == "" ? txtMaquina2: txtMaquina; 


        jsonCad = ''; 
        //if (txtCTpConsulta == "") {
        //    toastr.error('Debe seleccionar Tipo de Consulta', sTitleToast);
        //    return;
        //}

        fechaFin = new Date(txtFechaInicio + ' 00:00:00');
        fechaini = new Date(txtFechaFin + ' 00:00:00');

        var jsonCad = "{";
        jsonCad = jsonCad + " 'CTpConsulta': '" + txtCTpConsulta + "'" ;
        jsonCad = jsonCad + ", 'DocNum': 0 "; 
        jsonCad = jsonCad + ", 'CCiMaquina':'" + CCiMaquina + "'";
        jsonCad = jsonCad + ", 'CCiProductoPadre':'" + txtProdPadre + "'";
        jsonCad = jsonCad + ", 'CCiMolde':'" + txtMol + "'";
        jsonCad = jsonCad + ", 'DFxInicio':'" + txtFechaInicio + "'";
        jsonCad = jsonCad + ", 'DFxFin':'" + txtFechaFin + "'";
        jsonCad = jsonCad + "}";

       

        $.ajax({
            type: "POST",
            url: "/Dashboard/ConsultaDatosOEE/",
            dataType: "json",
            data: {
                CTpConsulta: txtCTpConsulta, 
                DocNum: 0,
                CCiMaquina: CCiMaquina, 
                CCiProductoPadre: txtProdPadre, 
                CCiMolde: txtMol,
                DFxInicio: txtFechaInicio, 
                DFxFin: txtFechaFin
            },
            success: function (data) {

              ResuemnOEE(data);

            }
        });



        /* */
        $.ajax({
            type: "POST",
            url: "/Dashboard/ConsultaDetOEE/",
            dataType: "json",
            data: {
                CTpConsulta: txtCTpConsulta,
                DocNum: 0,
                CCiMaquina: CCiMaquina,
                CCiProductoPadre: txtProdPadre,
                CCiMolde: txtMol,
                DFxInicio: txtFechaInicio,
                DFxFin: txtFechaFin
            },
            success: function (data) {

                var tableHeaders;
                var tableBody;

                tableHeaders = '<tr>';
                $.each(data.columnsHeaders, function (i, val) {
                    tableHeaders += "<th>" + val.Title + "</th>";
                });
                tableHeaders += '</tr>';

                tableBody = ''; 
                $.each(data.resumen, function (i, val) {
                    tableBody  += '<tr>';
                    $.each(data.columnsHeaders, function (i, col)
                    {
                        tableBody += "<td>" + val[col.ColumnName] + "</td>";
                    });
                    tableBody += '</tr>'
                });


                $("#DetMaquina").empty();
                
                var sCadTable = '';
                sCadTable += '<table id="tblDetMaquina" class="table table-striped table-bordered dt-responsive nowrap" cellspacing="0" width="100%">';
                sCadTable += '<thead>';
                sCadTable += tableHeaders;
                sCadTable += '</thead>';
                sCadTable += '<tbody>';
                sCadTable += tableBody;
                sCadTable += '</tbody>';
                sCadTable += '</table>';

                $("#DetMaquina").append(sCadTable);

                $('#tblDetMaquina').DataTable({
                    "autoWidth": false,
                    "info": false,
                    "JQueryUI": true,
                    "paging": true,
                    "scrollY": "500px",
                    "scrollX": true,
                    "Select": true,
                    "scrollCollapse": true,
                    "responsive": true,
                    "processing": true
                });

            }
        });






    });



    function ResuemnOEE(resum)
    {
        var NVtPorDispoibilidad = resum.resumen[0].NVtPorDispoibilidad.toFixed(2);
        var NVtPorRendimiento = resum.resumen[0].NVtPorRendimiento.toFixed(2);
        var NVtPorCalidad = resum.resumen[0].NVtPorCalidad.toFixed(2);
        var NvtPorOEE = resum.resumen[0].NvtPorOEE.toFixed(2);

        var chartDisponibilidad = {
            chart: {
                height: 280,
                type: "radialBar",
            },
            series: [NVtPorDispoibilidad],
            colors: ["#20E647"],
            plotOptions: {
                radialBar: {
                    startAngle: -135,
                    endAngle: 135,
                    track: {
                        background: '#333',
                        startAngle: -135,
                        endAngle: 135,
                    },
                    dataLabels: {
                        name: {
                            offsetY: -10,
                            color: "#black",
                            fontSize: "13px"
                        },
                        value: {
                            fontSize: "30px",
                            show: true
                        }
                    }
                }
            },
            fill: {
                type: "gradient",
                gradient: {
                    shade: "dark",
                    type: "horizontal",
                    gradientToColors: ["#87D4F9"],
                    stops: [0, 100]
                }
            },
            stroke: {
                lineCap: "butt"
            },
            labels: ["Disponibilidad"]
        };

        var chartDispo = new ApexCharts(document.querySelector("#chartDisponibilidad"), chartDisponibilidad);
        

        var chartRendimiento = {
            chart: {
                height: 280,
                type: "radialBar",
            },
            series: [NVtPorRendimiento],
            colors: ["#20E647"],
            plotOptions: {
                radialBar: {
                    startAngle: -135,
                    endAngle: 135,
                    track: {
                        background: '#333',
                        startAngle: -135,
                        endAngle: 135,
                    },
                    dataLabels: {
                        name: {
                            offsetY: -10,
                            color: "#black",
                            fontSize: "13px"
                        },
                        value: {
                            fontSize: "30px",
                            show: true
                        }
                    }
                }
            },
            fill: {
                type: "gradient",
                gradient: {
                    shade: "dark",
                    type: "horizontal",
                    gradientToColors: ["#87D4F9"],
                    stops: [0, 100]
                }
            },
            stroke: {
                lineCap: "butt"
            },
            labels: ["Rendimiento"]
        };
        var chartRend = new ApexCharts(document.querySelector("#chartRendimiento"), chartRendimiento);
        

        var chartCalidad = {
            chart: {
                height: 280,
                type: "radialBar",
            },
            series: [NVtPorCalidad],
            colors: ["#20E647"],
            plotOptions: {
                radialBar: {
                    startAngle: -135,
                    endAngle: 135,
                    track: {
                        background: '#333',
                        startAngle: -135,
                        endAngle: 135,
                    },
                    dataLabels: {
                        name: {
                            offsetY: -10,
                            color: "#black",
                            fontSize: "13px"
                        },
                        value: {
                            fontSize: "30px",
                            show: true
                        }
                    }
                }
            },
            fill: {
                type: "gradient",
                gradient: {
                    shade: "dark",
                    type: "horizontal",
                    gradientToColors: ["#87D4F9"],
                    stops: [0, 100]
                }
            },
            stroke: {
                lineCap: "butt"
            },
            labels: ["Calidad"]
        };
        var chartCalid = new ApexCharts(document.querySelector("#chartCalidad"), chartCalidad);

        var chartOEE = {
            chart: {
                height: 280,
                type: "radialBar",
            },
            series: [NvtPorOEE],
            colors: ["#20E647"],
            plotOptions: {
                radialBar: {
                    startAngle: -135,
                    endAngle: 135,
                    track: {
                        background: '#333',
                        startAngle: -135,
                        endAngle: 135,
                    },
                    dataLabels: {
                        name: {
                            offsetY: -10,
                            color: "#black",
                            fontSize: "13px"
                        },
                        value: {
                            fontSize: "30px",
                            show: true
                        }
                    }
                }
            },
            fill: {
                type: "gradient",
                gradient: {
                    shade: "dark",
                    type: "horizontal",
                    gradientToColors: ["#87D4F9"],
                    stops: [0, 100]
                }
            },
            stroke: {
                lineCap: "butt"
            },
            labels: ["OEE"]
        };
        var chartOE =  new ApexCharts(document.querySelector("#chartOEE"), chartOEE);

        
        chartDispo.render();
        chartRend.render();
        chartCalid.render();
        chartOE.render();
       
    }

  

});
function doalert(checkboxElem) {

    var bChecked = false; 

    if (checkboxElem.checked == undefined) { bChecked = checkboxElem }
    else { bChecked = checkboxElem.checked; } 

    if (bChecked) {
        $('#txtProductoPadre').select2('enable');
        $('#txtSelectMaquina').select2('enable');
        $('#txtMolde').select2('disable');
        $('#txtSelectMaquina2').select2('disable');
        $('#txtSelectConsProd').select2('disable');
    } else {
        $('#txtProductoPadre').select2('disable');
        $('#txtSelectMaquina').select2('disable');
        $('#txtMolde').select2('enable');
        $('#txtSelectMaquina2').select2('enable');
        $('#txtSelectConsProd').select2('enable');
    }

    $('#txtProductoPadre').select2('data', null);
    $('#txtSelectMaquina').select2('data', null);
    document.getElementById('txtMaquina').value = null;
    document.getElementById('txtProdPadre').value = null;

    $('#txtMolde').select2('data', null);
    $('#txtSelectMaquina2').select2('data', null);
    document.getElementById('txtMaquina2').value = null;
    document.getElementById('txtMol').value = null;
}

