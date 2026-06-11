var iRow;
var rowIndexSelected;
var data;
var date = new Date();
var start = moment().subtract(29, 'days');
var end = moment();


$(document).ready(function () {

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

    $("#txtSelectMaquina").on("select2-selecting", function (e) {
        document.getElementById('txtCCiMaquina').value = e.val;
    });
    $('#txtSelectMaquina').on("change", function (e) {

        if (e.val == "") {
            $("#txtSelectMaquina").select2("val", "");
            document.getElementById('txtCCiMaquina').value = null;
        }
    });
    $('#txtSelectMaquina').select2({
        width: '90%',
        allowClear: true,
        // minimumInputLength: 3,
        placeholder: "Máquina",

        ajax: {
            url: '/Consulta/GetMaquina',
            dataType: 'json',

            data: function (term, page) {
                return {
                    CDsMaquina: term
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



    $("#txtSelectMotivo").on("select2-selecting", function (e) { document.getElementById('txtCTpMotivo').value = e.val; });
    $('#txtSelectMotivo').on("change", function (e) {

        if (e.val == "") {
            $("#txtSelectMotivo").select2("val", "");
            document.getElementById('txtCTpMotivo').value = null;
        }
    });
    $('#txtSelectMotivo').select2({
        width: '90%',
        allowClear: true,
        // minimumInputLength: 3,
        placeholder: "Máquina",

        ajax: {
            url: '/Consulta/GetMotivoScrap',
            dataType: 'json',

            data: function (term, page) {
                return {
                    CCiMaquina: $('#txtCCiMaquina').val(),
                    CTpMotivoScrap: term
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


    $("#txtSelectCausa").on("select2-selecting", function (e) { document.getElementById('txtCTpCausa').value = e.val; });
    $('#txtSelectCausa').on("change", function (e) {

        if (e.val == "") {
            $("#txtSelectCausa").select2("val", "");
            document.getElementById('txtCTpCausa').value = null;
        }
    });
    $('#txtSelectCausa').select2({
        width: '90%',
        allowClear: true,
        // minimumInputLength: 3,
        placeholder: "Causa Scrap",

        ajax: {
            url: '/Consulta/GetCausaScrap',
            dataType: 'json',

            data: function (term, page) {
                return {
                    CCiMaquina: $('#txtCCiMaquina').val(),
                    CTpMotivoScrap: $('#txtCTpMotivo').val(),
                    CTpCausaScrap: term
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


    $('#btnConsultar').on('click', function () {

        ConsultaScraps();
    });


    $('#btnExportExcel').click(function () { ExportaExcel() });

    function ExportaExcel() {
        var txtFechaInicio = $('#txtDFxRangeFilter').data('daterangepicker').startDate._d.format("yyyy-mm-dd");
        var txtFechaFin = $('#txtDFxRangeFilter').data('daterangepicker').endDate._d.format("yyyy-mm-dd");
        var txtCCiMaquina = document.getElementById("txtCCiMaquina").value;
        var txtCTpMotivo = document.getElementById("txtCTpMotivo").value;
        var txtCTpCausa = document.getElementById("txtCTpCausa").value;



        $.ajax({
            type: "POST",
            url: "/Consulta/ExportaExcel",
            data: {
                DFxInicio: txtFechaInicio,
                DFxFin: txtFechaFin,
                CCiMaquina: txtCCiMaquina,
                CTpMotivo: txtCTpMotivo,
                CTpCausa: txtCTpCausa
            },
            success: function (data) {
                console.log("baseurl");

                let baseurl = '/Consulta/Download'
                baseurl = baseurl + "?FileNameExcel=" + data.fileName;

                location.href = baseurl;
                // window.location = '/Nomina/Download';

            }
        });
    }

    function ConsultaScraps() {
        var txtFechaInicio = $('#txtDFxRangeFilter').data('daterangepicker').startDate._d.format("yyyy-mm-dd");
        var txtFechaFin = $('#txtDFxRangeFilter').data('daterangepicker').endDate._d.format("yyyy-mm-dd");
        var CCiMaquina = $('#txtCCiMaquina').val();
        var CTpMotivo = $('#txtCTpMotivo').val();
        var CTpCausa = $('#txtCTpCausa').val();




        $.ajax({
            type: "GET",
            url: "/Consulta/ConsultaScraps",
            data: {
                fechaInicio: txtFechaInicio,
                fechaFin: txtFechaFin, 
                CCiMaquina: CCiMaquina, 
                CTpMotivo: CTpMotivo, 
                CTpCausa: CTpCausa
            },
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

            CargaDatosScraps(result.items);
        });


    }

    function CargaDatosScraps(DetScraps)
    {
        $('#tblDetScraps').DataTable().destroy();
        $('#tblDetScraps').DataTable({
            "order": [[0, "desc"]],
            orderable: false,
            retrieve: true,
            searching: true,
            fixedColumns: true,
            paging: true,

            select: { style: 'single', selector: 'td:first-child' },
            "data": DetScraps,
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
                { "data": "DocNum", "className": 'text-center', "title": "DocNum", "width": "3%" },
                { "data": "NNuIdRecibo", "className": 'text-center', "title": "Id Recibo", "width": "3%" },
                { "data": "CCiMaquina", "className": 'text-center', "title": "Máquina", "width": "5%" },
                { "data": "ItemCode", "className": 'text-center', "title": "Cod. Artículo", "width": "10%" },
                { "data": "ItemName", "className": 'text-center', "title": "Artículo", "width": "15%" },
    
                {
                    "data": "DFxFechaProduccion", "className": 'text-center', "width": "5%", "title": "F. Producción", "orderable": false,
                    "render": function (data, type, row) {
                        return moment(row.DFxInicio).format('YYYY-MM-DD ');
                        //return moment(row.HrxInicio).format('HH:mm:ss');
                    }
                },


                { "data": "CTxDetalleTurno", "className": 'text-center', "title": "Turno", "width": "15%" },
                { "data": "CCiDetTurno", "className": 'text-center', "title": "CCiDetTurno", visible: false, "width": "15%" },

                { "data": "CDsMotivoScrap", "className": 'text-center', "title": "Motivo Scrap", "width": "15%" },
                { "data": "CDsDetMotivoScrap", "className": 'text-center', "title": "Det. Causa Scrap", "width": "15%" },
                { "data": "NNuCantidad", "className": 'text-center', "title": "Un. Malas", "width": "15%" },
                { "data": "NNuKilosUMalas", "className": 'text-center', "title": "Kg. Malas", "width": "15%" },
                
            ]
        });

    }

});