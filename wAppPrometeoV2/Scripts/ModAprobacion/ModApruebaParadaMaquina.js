
$(document).ready(function () {

    $("#txtSelectOFArt").on("select2-selecting", function (e) {
        // document.getElementById('txtOFArt').value = e.val;
        $('#txtOFArt').val(e.val);

    });
    $("#txtSelectMaquina").on("select2-selecting", function (e) {
        $('#txtMaquina').val(e.val);
    });

    $('#txtSelectMaquina').select2({
        width: '100%',
        allowClear: true,
        //minimumInputLength: 3,
        placeholder: "Máquina",

        ajax: {
            url: '/ModAprobacion/GetMaquina',
            dataType: 'json',

            data: function (term, page) {
                var NNuIdOF = $('#txtOFArt').val();

                return {
                    q: term, // search term
                    NNuIdOF: NNuIdOF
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

    $('#txtSelectOFArt').select2({
        width: '100%',
        allowClear: true,
        minimumInputLength: 3,
        placeholder: "OF Sap | Artículo",

        ajax: {
            url: '/ModAprobacion/GetOFs',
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


        if (e.val === "") {
            $("#txtSelectOFArt").select2("val", "");
            //document.getElementById('txtOFArt').value = null;
            document.getElementById('txtOFArt').value = 0;
        }

    });

    $('#txtSelectMaquina').on("change", function (e) {

        if (e.val === "") {
            //$("#txtSelectMaquina").select2("val", "0");
            //document.getElementById('txtMaquina').value = "0";

            $("#txtSelectMaquina").select2("val", "");
            document.getElementById('txtMaquina').value = "";

            $("#txtSelectOFArt").select2("val", "");
            document.getElementById('txtOFArt').value = 0;

        }

    });

    $('#btnNuevo').on('click', function () {
        nuevo();
    });

    $('#btnConsultar').on('click', function () {
        var CCiMaquina = document.getElementById('txtMaquina').value;
        var NNuIdOF = document.getElementById('txtOFArt').value;

        consultarParadaMaquinas(CCiMaquina, NNuIdOF);
    });
    
    function consultarParadaMaquinas(CCiMaquina, NNuIdOF) {
        
        if (CCiMaquina === '') {
            swal("Error", "Seleccione Máquina", "error");
            return;
        }

        //if (NNuIdOF === '0' || NNuIdOF === '') {
        //    swal("Error", "Seleccione Orden de Fabricación", "error");
        //    return;
        //}

        var jsonCad = "{'CCiMaquina':'" + CCiMaquina + "'"
        jsonCad = jsonCad + ", 'NNuIdOF': " + NNuIdOF
        jsonCad = jsonCad + "}";

        $.ajax({
            type: "POST",
            url: "/ModAprobacion/ConsultaParadaMaquina",
            data: jsonCad,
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
            CargaDatos(result.items);
        });

        $.ajax({
            type: "POST",
            url: "/ModAprobacion/ConsultaParadaMaquinaAprobadas",
            data: jsonCad,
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
            CargaDatosAprobados(result.items);
        });
    }

    $('#btnApruebaParadaMaquina').on('click', function () {
        
        var CCiMaquina = document.getElementById('txtMaquina').value;
        var NNuIdOFCab = document.getElementById('txtOFArt').value;
        var table = $('#tblParadas').DataTable();
        var dataSelected = table.rows(".selected").data().toArray();

        if (dataSelected.length === 0) { swal("Cancelled", "No existen registros seleccionados", "error"); return;}
        
        if (dataSelected.length <= 100) {
            newData = new Array();
            $.each(dataSelected, function (index, value) {
                var rp = {};
                rp.NNuIdParadaMaquina = value.NNuIdParadaMaquina;
                rp.NNuIdOF = value.NNuIdOF;
                rp.CCiMaquina = value.CCiMaquina;
                newData.push(rp);
            });


            var myJsonData = { paradaMaq: newData };


            swal({
                title: "Aprobación de Parada de Máquina",
                text: "Desea Aprobar " + dataSelected.length + " registro(s) seleccionado(s) ?",
                type: "info",
                showCancelButton: true,
                closeOnConfirm: false,
                showLoaderOnConfirm: true
            }, function (isConfirm) {
                if (isConfirm) {
                    $.ajax(
                        {
                            type: "POST",
                            url: "/ModAprobacion/ApruebaParadaMaquina",
                            data: JSON.stringify(myJsonData),
                            contentType: "application/json; charset=utf-8",
                            dataType: "json",
                            success: function (data) {
                                if (data.bResultado) {
                                    consultarParadaMaquinas(myJsonData.paradaMaq[0].CCiMaquina, NNuIdOFCab);
                                    swal("Saved", data.Message, "success");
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

        

    function CargaDatos(detParametros) {

        $('#tblParadas').DataTable().destroy();

        $('#tblParadas').DataTable({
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
                { "data": "NNuIdParadaMaquina", "className": 'NNuIdParadaMaquina', "title": "Id Parada" },
                { "data": "CTxIdOF", "className": 'NNuIdOF', "title": "Id OF/DocNum" },
                {
                    "data": "DFxInicio", "className": 'DFxInicio', "title": "Fecha Inicio", "orderable": false,
                    "render": function (data, type, row) {
                        return moment(row.DFxInicio).format('YYYY-MM-DD');
                    }
                },

                {
                    "data": "DFxFin", "className": 'DFxFin', "title": "Fecha Fin", "orderable": false,
                    "render": function (data, type, row) {

                        if (row.DFxFin === null) {
                            return "";
                        }
                        return moment(row.DFxFin).format('YYYY-MM-DD');
                    }
                },
                { "data": "CDsMotivoParada", "className": 'CDsMotivoParada', "title": "Motivo Parada", "orderable": false },

                { "data": "CTpCausaParada", "className": 'CTpCausaParada', "title": "Cód Causa Parada", "orderable": false },

                { "data": "CDsCausaParada", "className": 'CDsCausaParada', "title": "Desc Causa Parada", "orderable": false },
                { "data": "CDsTiempoTranscurrido", "className": 'CDsTiempoTranscurrido', "title": "Tiempo Transcurrido", "orderable": false },
                //{
                //    "data": "CDsAprobacion", "className": 'CDsAprobacion', "title": "Estado", "orderable": false,

                //    "render": function (data, type, row) {
                //        var scad = ' <select id="CDsAprobacion" class="CDsAprobacion">' +
                //            ' <option value="P">Pendiente</option>' +
                //            ' <option value="A">Autorizado</option>' +
                //            ' <option value="R">Rechazado</option>' +
                //            ' </select >'
                //        return scad;
                //    }

                //},
                {
                    "data": "btnAnular", "className": 'btnAnular', "title": "", "width": "5%"
                    , "render": function (data, type, row) {
                        var sButton = '<button type="button" class="btn btn-danger btn-sm"><i class="fa fas fa-remove" aria - hidden="true" ></i ></button>';
                        return sButton;
                    }
                }
            ]
        });
    }

    $("#tblParadasAprobadas").on('click', '.btnAnularAprobado', function () {
        var table = $('#tblParadasAprobadas').DataTable();
        var data = table.row($(this).parents('tr')).data();

        var NNuIdParadaMaquina = data.NNuIdParadaMaquina;
        var CTpCausaParada = data.CTpCausaParada;
        var NNuIdOFDet = data.NNuIdOF;
        var CCiMaquina = $('#txtMaquina').val();
        var NNuIdOF = $('#txtOFArt').val();

        var sText = 'Esta seguro que desea rechazar el registro: ' + NNuIdParadaMaquina;
        sText = sText + '; causa parada: ' + CTpCausaParada + '; Secuencia:  ' + NNuIdOFDet;

        swal({
            title: "Rechazo Parada de Máquina",
            text: sText,
            type: "input",
            showCancelButton: true,
            closeOnConfirm: false,
            showLoaderOnConfirm: true,
            animation: "slide-from-top",
            inputPlaceholder: "Motivo de Rechazo"
        }, function (inputValue) {

            if (inputValue === false) return false;
            if (inputValue === "") {
                swal.showInputError("¡Necesitas escribir motivo de Rechazo/Anulación !");
                return false;
            }

            var jsonCad = "{'NNuIdParadaMaquina':'" + NNuIdParadaMaquina + "'"
            jsonCad = jsonCad + ", 'NNuIdOFDet':'" + NNuIdOFDet + "'"
            jsonCad = jsonCad + ", 'CCiMaquina':'" + CCiMaquina + "'"
            jsonCad = jsonCad + ", 'CTxMotivoRechazo':'" + inputValue + "'"
            jsonCad = jsonCad + "}";

            $.ajax({
                type: "POST",
                url: "/ModAprobacion/RechazaParadaMaquina/",
                data: jsonCad,
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                error: function (xhr, result, status) {
                    //alert('pilas ' + xhr.statusText + ' ' + xhr.responseText + ' ' + xhr.status);
                    swal("error", xhr.statusText, "error");
                }, success: function (data) {

                    if (data.bResultado) {
                        swal({
                            title: "Saved!",
                            text: "El recibo fue rechazado correctamente",
                            type: "success"
                        }, function () {
                            consultarParadaMaquinas(CCiMaquina, NNuIdOF);
                            //CargaDatos(data.ListParametros);
                        });

                    }
                    else {
                        swal("Cancelled", data.Message, "error");
                    }

                }
            });
        });

    });

    function CargaDatosAprobados(detParametros) {
        
        $('#tblParadasAprobadas').DataTable().destroy();
        $('#tblParadasAprobadas').DataTable({
            "order": [[0, "desc"]],
            orderable: false,
            retrieve: true,
            searching: true,
            fixedColumns: true,
            paging: true,

            //select: { style: 'multi', selector: 'td:first-child' },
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
                { "data": "NNuIdParadaMaquina", "className": 'NNuIdParadaMaquina', "title": "Id Parada" },
                { "data": "CTxIdOF", "className": 'NNuIdOF', "title": "Id OF/DocNum" },
                {
                    "data": "DFxInicio", "className": 'DFxInicio', "title": "Fecha Inicio", "orderable": false,
                    "render": function (data, type, row) {
                        return moment(row.DFxInicio).format('YYYY-MM-DD');
                    }
                },
                {
                    "data": "DFxFin", "className": 'DFxFin', "title": "Fecha Fin", "orderable": false,
                    "render": function (data, type, row) {
                        return moment(row.DFxFin).format('YYYY-MM-DD');
                    }
                },
                { "data": "CDsMotivoParada", "className": 'CDsMotivoParada', "title": "Motivo Parada", "orderable": false },

                { "data": "CTpCausaParada", "className": 'CTpCausaParada', "title": "Cód Causa Parada", "orderable": false },

                { "data": "CDsCausaParada", "className": 'CDsCausaParada', "title": "Desc Causa Parada", "orderable": false },
                { "data": "CDsTiempoTranscurrido", "className": 'CDsTiempoTranscurrido', "title": "Tiempo Transcurrido", "orderable": false },
                {
                    "data": "btnAnularAprobado", "className": 'btnAnularAprobado', "title": "", "width": "5%"
                    , "render": function (data, type, row) {
                        var sButton = '<button type="button" class="btn btn-danger btn-sm"><i class="fa fas fa-remove" aria - hidden="true" ></i ></button>';
                        return sButton;
                    }
                }
            ]
        });
    }

    $('#btnSelectTodo').click(function () {
        var table1 = $('#tblParadas').DataTable();
        var data = table1.rows().data().toArray();
        for (var i = 0; i < data.length; i++) {
            table1.row(i).nodes().to$().addClass('selected');
        }
    });

    $('#btnBorrarSelec').click(function () {
        var table1 = $('#tblParadas').DataTable();
        table1.rows().deselect();
    });

    $("#tblParadas").on('click', '.btnAnular', function () {

        var table = $('#tblParadas').DataTable();
        var data = table.row($(this).parents('tr')).data();

        var NNuIdParadaMaquina = data.NNuIdParadaMaquina;
        var CTpCausaParada = data.CTpCausaParada;
        var NNuIdOFDet = data.NNuIdOF;
        var CCiMaquina = $('#txtMaquina').val();
        var NNuIdOF = $('#txtOFArt').val();

        var sText = 'Esta seguro que desea rechazar el registro: ' + NNuIdParadaMaquina;
        sText = sText + '; causa parada: ' + CTpCausaParada + '; Secuencia:  ' + NNuIdOFDet;

        swal({
            title: "Rechazo Parada de Máquina",
            text: sText,
            type: "input",
            showCancelButton: true,
            closeOnConfirm: false,
            showLoaderOnConfirm: true,
            animation: "slide-from-top",
            inputPlaceholder: "Motivo de Rechazo"
        }, function (inputValue) {

            if (inputValue === false) return false;
            if (inputValue === "") {
                swal.showInputError("¡Necesitas escribir motivo de Rechazo/Anulación !");
                return false;
            }

            var jsonCad = "{'NNuIdParadaMaquina':'" + NNuIdParadaMaquina + "'"
            jsonCad = jsonCad + ", 'NNuIdOFDet':'" + NNuIdOFDet + "'"
            jsonCad = jsonCad + ", 'CCiMaquina':'" + CCiMaquina + "'"
            jsonCad = jsonCad + ", 'CTxMotivoRechazo':'" + inputValue + "'"
            jsonCad = jsonCad + "}";

            $.ajax({
                type: "POST",
                url: "/ModAprobacion/RechazaParadaMaquina/",
                data: jsonCad,
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                error: function (xhr, result, status) {
                    //alert('pilas ' + xhr.statusText + ' ' + xhr.responseText + ' ' + xhr.status);
                    swal("error", xhr.statusText, "error");
                }, success: function (data) {

                    if (data.bResultado) {
                        swal({
                            title: "Saved!",
                            text: "El recibo fue rechazado correctamente",
                            type: "success"
                        }, function () {
                            //CargaDatos(data.ListParametros);
                            consultarParadaMaquinas(CCiMaquina, NNuIdOF);
                        });

                    }
                    else {
                        swal("Cancelled", data.Message, "error");
                    }

                }
            });
        });
    });

    toastr.options = {
        "closeButton": false,
        "debug": false,
        "newestOnTop": false,
        "positionClass": "toast-top-right",
        "preventDuplicates": false,
        "onclick": null,
        "showDuration": "300",
        "hideDuration": "1000",
        "timeOut": "2000",
        "extendedTimeOut": "1000",
        "showEasing": "swing",
        "hideEasing": "linear",
        "showMethod": "fadeIn",
        "hideMethod": "fadeOut"
    };

    //$.ajax({
    //    type: "GET",
    //    url: "/ModAprobacion/GetParadasPendientes",
    //    dataType: "json",
    //    success: function (data) {

    //        if (data.bResultado) {
    //            loadTblParadas(data.listParadas);
    //        }
    //    }

    //});



    function loadTblParadas(listParadas) {

        $('#tblParadas').DataTable().destroy();

        $('#tblParadas').DataTable({
            orderable: false,
            paging: false,
            searching: false,
            data: listParadas,
            "order": [[0, "desc"]],
            retrieve: true,
            fixedColumns: true,
            "autoWidth": true,
            "pagingType": "full_numbers",
            language: {
                buttons: {
                    selectAll: "Select all items",
                    selectNone: "Select none"
                },
                "sProcessing": "Procesando...",
                "sLengthMenu": "Mostrar _MENU_ registros",
                "sZeroRecords": "No se encontraron resultados",
                "sEmptyTable": "No hay registros para mostrar",
                "sInfo": "Mostrando un total de _TOTAL_ registros",
                "sInfoEmpty": "Mostrando un total de 0 registros",
                "sInfoFiltered": "(filtrado de un total de _MAX_ registros)",
                "sInfoPostFix": "",
                "sSearch": "Buscar:",
                "sUrl": "",
                "sInfoThousands": ",",
                "sLoadingRecords": "Cargando...",
                "oPaginate": {
                    "sFirst": "<<",
                    "sLast": ">>",
                    "sNext": ">",
                    "sPrevious": "<"
                },
                "oAria": {
                    "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                    "sSortDescending": ": Activar para ordenar la columna de manera descendente"
                }
            },
            "columns": [
                { "data": "NNuIdParadaMaquina", "className": 'NNuIdParadaMaquina', "title": "Id Parada", "orderable": false },
                { "data": "NNuIdOF", "className": 'NNuIdOF', "title": "Id OF / DocNum", "orderable": false },
                {
                    "data": "DFxInicio", "className": 'DFxInicio', "title": "Fecha Inicio", "orderable": false,
                    "render": function (data, type, row) {
                        return moment(row.DFxInicio).format('YYYY-MM-DD');
                    }
                },

                {
                    "data": "DFxFin", "className": 'DFxFin', "title": "Fecha Fin", "orderable": false,
                    "render": function (data, type, row) {
                        return moment(row.DFxFin).format('YYYY-MM-DD');
                    }
                },

                { "data": "CDsMotivoParada", "className": 'CDsMotivoParada', "title": "Motivo Parada", "orderable": false },
                { "data": "CDsCausaParada", "className": 'CDsCausaParada', "title": "Causa Parada", "orderable": false },
                { "data": "CDsTiempoTranscurrido", "className": 'CDsTiempoTranscurrido', "title": "Tiempo Transcurrido", "orderable": false },
                {
                    "data": "CDsAprobacion", "className": 'CDsAprobacion', "title": "Estado", "orderable": false,

                    "render": function (data, type, row) {
                        var scad = ' <select id="CDsAprobacion" class="CDsAprobacion">' +
                            ' <option value="P">Pendiente</option>' +
                            ' <option value="A">Autorizado</option>' +
                            ' <option value="R">Rechazado</option>' +
                            ' </select >'
                        return scad;
                    }

                },

                {
                    "data": "CDsMotivoRechazado", "className": 'CDsMotivoRechazado', "title": "Motivo Rechazo", "orderable": false
                    , "render": function (data, type, row) {

                        return '<input type="text" id="CDsMotivoRechazado" class="form-control trackMotRech" name="CDsMotivoRechazado" value = "' + row.CDsMotivoRechazado + '" style="max-width: 160px;" autocomplete="off" />';
                    }
                },

            ],
            drawCallback: function () {

                $(".CDsAprobacion").on("change", function (row, data) {
                    //$("#tblParadas tbody").off().on("change", "tr", function (row, data) {

                    if ($(this).val() !== '') {

                        var $row = $(this).parents("tr");
                        var rowData = $('#tblParadas').DataTable().row($row).data();
                        rowData.CDsAprobacion = $(this).val();

                        if ($(this).val() !== 'R') {

                            var myJsonData = { NNuIdParadaMaquina: rowData.NNuIdParadaMaquina, CCeAprobacion: rowData.CDsAprobacion, CTxMotivoRechazo: '' };
                            UpdateEstadoParada(myJsonData);

                        }

                    }

                });

                $(".trackMotRech").on("change", function (row, data) {

                    var $row = $(this).parents("tr");
                    var rowData = $('#tblParadas').DataTable().row($row).data();

                    var CDsAprobacion = rowData.CDsAprobacion;
                    console.log(rowData);

                    if (CDsAprobacion === 'R') {
                        rowData.CDsMotivoRechazado = $(this).val();

                        var myJsonData = { NNuIdParadaMaquina: rowData.NNuIdParadaMaquina, CCeAprobacion: rowData.CDsAprobacion, CTxMotivoRechazo: rowData.CDsMotivoRechazado };
                        UpdateEstadoParada(myJsonData);
                    }

                });
            }


        });

    }

    function UpdateEstadoParada(myJsonData) {
        $.ajax({
            type: "POST",
            url: "/AprobacionParadas/UpdateEstado",
            data: JSON.stringify(myJsonData),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            beforeSend: function () {
                $("#loader").show();
                //console.log(1);
            },
            complete: function () {
                $("#loader").hide();
            },
            success: function (data) {

                if (data.bResultado) {
                    toastr.success('Parada actualizada correctamente', 'Aprobación de Paradas de Máquina');
                }
                else {
                    var msg = 'Error: ' + data.Message;
                    toastr.error(msg, 'Aprobación de Paradas de Máquina');
                }
            }

        });
    }


    function nuevo() {
        //Reset select2
        $("#txtSelectMaquina").select2("val", "");
        document.getElementById('txtMaquina').value = "";

        $("#txtSelectOFArt").select2("val", "");
        document.getElementById('txtOFArt').value = 0;

        //Destroy datatables
        $('#tblParadas, #tblParadasAprobadas').DataTable().clear().draw();
        $('#tblParadas').DataTable().destroy();
        $('#tblParadasAprobadas').DataTable().destroy();
    }


});
