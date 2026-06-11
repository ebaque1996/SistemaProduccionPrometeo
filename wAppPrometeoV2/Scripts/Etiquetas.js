$(document).ready(function () {

    $("#txtSelectOFArt").on("select2-selecting", function (e) {
        document.getElementById('txtOFArt').value = e.val;
    });
    $("#txtSelectRecibo").on("select2-selecting", function (e) {
        document.getElementById('txtTipoRec').value = e.val;
    });

    $('#btnModalImprimir').on('click', function () {
        $('#txtDesdeE').val("");
        $('#txtHastaE').val("");
        $('#txtCantidadE').val("");

        var NNuIdRecibo = document.getElementById('txtTipoRec').value;
        var NNuIdOF = document.getElementById('txtOFArt').value;

        var Edit = $.ajax({
            type: 'GET',
            url: "/Etiquetas/ModalEtiquetas",
            data: { NNuIdRecibo: NNuIdRecibo, NNuIdOF: NNuIdOF },
            dataType: 'html'
        });

        Edit.done(function (response) {
            $('.table-placeholder2').html(response);
            $('#ImprimmirModal').modal('show');
        });
    });

    $("#txtSelectMaquina").on("select2-selecting", function (e) {
        $('#txtMaquina').val(e.val);
    });
    
    $('#txtSelectRecibo').select2({
        width: '100%',
        allowClear: true,
        placeholder: "Recibo",

        ajax: {
            url: '/Etiquetas/GetRecibo',
            dataType: 'json',

            data: function (term, page) {
                return {
                    q: term,
                    NNuIdOF: $('#txtOFArt').val()// search term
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

    $('#txtSelectOFArt').select2({
        width: '100%',
        allowClear: true,
        minimumInputLength: 3,
        placeholder: "OF Sap | Artículo",

        ajax: {
            url: '/Etiquetas/GetOFs',
            dataType: 'json',

            data: function (term, page) {
                var CCiMaquina = $('#txtMaquina').val();
                return {
                    q: term, cerr: document.getElementById("cboxCons").checked // search term
                    , CCiMaquina: $('#txtMaquina').val()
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

    $('#txtSelectOFArt').on("change", function (e) {
        if (e.val == "") {
            $("#txtSelectOFArt").select2("val", "");
            document.getElementById('txtOFArt').value = null;
        }
    });

    $('#txtSelectMaquina').on("change", function (e) {
        if (e.val == "") {
            $("#txtSelectMaquina").select2("val", "0");
            document.getElementById('txtMaquina').value = "0";
        }
    });
    
    $('#btnConsultar').on('click', function () {

        var NNuIdRecibo = document.getElementById('txtTipoRec').value;
        var NNuIdOF = document.getElementById('txtOFArt').value;

        if (NNuIdOF === "") {
            swal("Error", "Seleccione OF", "error");
        }
        if (NNuIdRecibo === "") {
            swal("Error", "Seleccione Recibo", "error");
            return;
        }

        ConsultaDatos(NNuIdRecibo, NNuIdOF);
        $('#btnModalImprimir').show();
        $('#btnModalParametros').show();
    });


    function ConsultaDatos(NNuIdRecibo, NNuIdOF)
    {
        $.ajax({
            url: "/Etiquetas/ConsultaEtiquetasProd",
            type: "GET",
            dataType: "json",
            data: { NNuIdRecibo: NNuIdRecibo, NNuIdOF: NNuIdOF },
            success: function (data) {
                llenarDatosEtiquetas(data);
                $("#btnConsultar").prop('disabled', true);
                $('#txtSelectOFArt, #txtSelectRecibo').select2('disable');
                CargaDatos(data.listaEtiquetas);
            }
        });
    }

    function validarDatos(data) {
        if (data.listaEtiquetas.length > 0 && data.NNuIdOF > 0) {
            $("#btnGenerar").hide();
            return true;
        }
        if (data.listaEtiquetas.length === 0 && data.NNuIdOF === 0) {
            $("#btnGenerar").hide();
            return true;
        }
        if (data.listaEtiquetas.length === 0 && data.NNuIdOF > 0) {
            $("#btnGenerar").show();
            return true;
        }
        return false;
    }

    function llenarDatosEtiquetas(data) {
        
        validarDatos(data);

        $("#txtDescArt").val(data.NNuIdOF);
        $("#txtMaquina").val(data.CCiMaquina);
        $("#txtTurno").val(data.CDsDetModeloTurno + " - " + data.CDsModeloTurno);
        $("#txtFechaProduccion").val(data.DFxFechaProduccion);
        $("#txtCantPlanificadas").val(data.NNuCantPlanificada);
        $("#txtUnidadesBuenas").val(data.NNuCantBuenas);
        $("#txtOperador").val(data.Operador);
        $("#txtNNuPesoNeto").val(data.NNuPesoNeto);
        $("#txtNNuCiclo").val(data.NNuCiclo);
        $("#txtNNuApilamiento").val(data.NNuApilamiento);
        $("#txtApilamiento").val(data.NNuApilamiento);
        $("#txtNNuCantPlanificada").val(data.NNuCantPlanificada);
        $("#txtNNuCantBuenas").val(data.NNuCantBuenas);
        $("#txNBultos").val(data.NNuBultos);
        $("#txtCiclo").val(data.NNuCiclo);        
    }

    $('#btnSelectTodo').click(function () {
        var table1 = $('#tblDetEtiquetas').DataTable();
        var data = table1.rows().data().toArray();
        for (var i = 0; i < data.length; i++) {
            table1.row(i).nodes().to$().addClass('selected');
        }
    });

    $('#btnBorrarSelec').click(function () {
        var table1 = $('#tblDetEtiquetas').DataTable();
        table1.rows().deselect();
    });

    function CargaDatos(detParametros)
    {
        $('#tblDetEtiquetas').DataTable().destroy();
        $('#tblDetEtiquetas').DataTable({
            "order": [[14, "asc"]],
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
            language: {
                buttons: {
                    selectAll: "Select all items",
                    selectNone: "Select none"
                }
            },
            "columns": [
                //Columnas ocultas
                { "data": "NNuIdEtiquetaProduccion", "className": 'NNuIdEtiquetaProduccion', "title": "NNuIdEtiquetaProduccion", "width": "5%", "visible": false },
                { "data": "DocNum", "className": 'DocNum', "title": "DocNum", "width": "5%", "visible": false },
                { "data": "ItemCode", "className": 'ItemCode', "title": "ItemCode","width": "5%", "visible": false },
                { "data": "ItemName", "className": 'ItemName', "title": "ItemName", "width": "5%", "visible": false },
                { "data": "CDsDetModeloTurno", "className": 'CDsDetModeloTurno', "title": "CDsDetModeloTurno", "width": "5%", "visible": false },
                { "data": "CDsMaquinista", "className": 'CDsMaquinista', "title": "CDsMaquinista",  "width": "5%", "visible": false },
                { "data": "NNuIdRecibo", "className": 'NNuIdRecibo', "title": "NNuIdRecibo", "width": "5%", "visible": false },
                { "data": "NNuApilamiento", "className": 'NNuApilamiento', "title": "NNuApilamiento", "width": "5%", "visible": false },
                { "data": "NNuIdRecibo", "className": 'NNuIdRecibo', "title": "NNuIdRecibo",  "width": "5%", "visible": false },
                { "data": "NNuUnidadesBuenas", "className": 'NNuUnidadesBuenas', "title": "NNuUnidadesBuenas", "width": "5%", "visible": false },
                {
                    "data": "DFxRegistro", "className": 'DFxRegistro', "title": "DFxRegistro", "orderable": false, "visible": false ,
                    "render": function (data, type, row) {
                        return moment(row.DFxRegistro).format('DD-MM-YYYY');
                    }
                },
                
                { "data": "NNuBultos", "className": 'NNuBultos', "title": "NNuBultos", "width": "5%", "visible": false },
                { "data": "DFxFechaProduccion", "className": 'DFxFechaProduccion', "title": "DFxFechaProduccion", "width": "5%", "visible": false },
                { "data": "CCiModTurno", "className": 'CCiModTurno', "title": "CCiModTurno", "width": "5%", "visible": false },

                //Solo mostramos estas columnas
                { "data": "NNuSecuencia", "className": 'text-center', "title": "Nª", "width": "5%" },
                { "data": "CSnImpreso", "className": 'text-center', "title": "Impreso", "width": "5%" },
                { "data": "NNuSecImpreso", "className": 'text-center', "title": "Sec Imp", "width": "10%" },
                { "data": "NNuCantEtiqPlanificada", "className": 'text-center', "title": "Cant Etiq Plan", "width": "20%"},
                { "data": "NNuPeso", "className": 'text-center', "title": "Peso" },
                { "data": "NNuPesoSt", "className": 'text-center', "title": "Peso St", "width": "10%", "visible": true },
                { "data": "NNuCiclo", "className": 'text-center', "title": "Ciclo" },
                { "data": "NNuCicloST", "className": 'text-center', "title": "Ciclo St", "width": "10%", "visible": true },
                { "data": "NNuUnidadesBultos", "className": 'text-center', "title": "U Bultos", "width": "10%", "visible":true },
            ]
        });
    }
});