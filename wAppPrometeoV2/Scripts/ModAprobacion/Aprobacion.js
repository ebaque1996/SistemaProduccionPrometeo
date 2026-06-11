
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
        var CCiMaquina = document.getElementById('txtMaquina').value;
        var NNuIdOF = document.getElementById('txtOFArt').value;

        if (e.val === "") {
            $("#txtSelectOFArt").select2("val", "");
            //document.getElementById('txtOFArt').value = null;
            document.getElementById('txtOFArt').value = 0;
            consultarScraps(CCiMaquina, 0);
            ConsultaRecibosProduccion(CCiMaquina, 0);
            consultarParadaMaquinas(CCiMaquina, 0);
        } else {
            consultarScraps(CCiMaquina, NNuIdOF);
            ConsultaRecibosProduccion(CCiMaquina, NNuIdOF);
            consultarParadaMaquinas(CCiMaquina, NNuIdOF);
        }

    });

    $('#txtSelectMaquina').on("change", function (e) {
        var CCiMaquina = document.getElementById('txtMaquina').value;
        var NNuIdOF = document.getElementById('txtOFArt').value;

        if (e.val === "") {
            //$("#txtSelectMaquina").select2("val", "0");
            //document.getElementById('txtMaquina').value = "0";

            $("#txtSelectMaquina").select2("val", "");
            document.getElementById('txtMaquina').value = "";

            $("#txtSelectOFArt").select2("val", "");
            document.getElementById('txtOFArt').value = 0;

            consultarScraps("", 0);
            ConsultaRecibosProduccion("", 0);
            consultarParadaMaquinas("", 0);

        } else {
            consultarScraps(CCiMaquina, NNuIdOF);
            ConsultaRecibosProduccion(CCiMaquina, NNuIdOF);
            consultarParadaMaquinas(CCiMaquina, NNuIdOF);
        }

    });

    $('#btnNuevo').on('click', function () {
        nuevo();
    });

    //#region ReciboProducción    
    //$('#btnConsultar').on('click', function () {
    //    var CCiMaquina = document.getElementById('txtMaquina').value;
    //    var NNuIdOF = document.getElementById('txtOFArt').value;

    //    ConsultaRecibosProduccion(CCiMaquina, NNuIdOF);
    //});

    $("#btnReciboProduccion").click(() => {
        var CCiMaquina = document.getElementById('txtMaquina').value;
        var NNuIdOF = document.getElementById('txtOFArt').value;
        ConsultaRecibosProduccion(CCiMaquina, NNuIdOF);
    });

    function ConsultaRecibosProduccion(CCiMaquina, NNuIdOF) {
       
        if (NNuIdOF === "") {
            NNuIdOF = 0;
        }

        var jsonCad = "{'CCiMaquina':'" + CCiMaquina + "'"
        jsonCad = jsonCad + ", 'NNuIdOF': " + NNuIdOF
        jsonCad = jsonCad + "}";

        $.ajax({
            type: "POST",
            url: "/ModAprobacion/ConsultaRecibos",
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
            CargaDatosRecibos(result.items);
        });

        //Aprobados
        $.ajax({
            type: "POST",
            url: "/ModAprobacion/ConsultaRecibosAprobados",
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
            CargaDatosRecibosAprobados(result.items);
        });
    }

    function CargaDatosRecibos(detRecibos) {

        $('#tblDetRPNoAprobados').DataTable().destroy();

        $('#tblDetRPNoAprobados').DataTable({

            "order": [[0, "desc"]],
            orderable: false,
            retrieve: true,
            searching: true,
            fixedColumns: true,
            paging: true,

            select: { style: 'multi', selector: 'td:first-child' },
            "data": detRecibos,

            "buttons": [
                'selectAll',
                'selectNone'
            ],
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
                { "data": "CCiMaquina", "className": 'CCiMaquina', "title": "Máquina" },
                { "data": "NNuIdOF", "className": 'NNuIdOF', "title": "Id OF" },
                { "data": "DocNum", "className": 'DocNum', "title": "DocNum" },
                { "data": "NNuIdRecibo", "className": 'NNuIdRecibo', "title": "Id Recibo" },
                { "data": "NNuCantBuenas", "className": 'NNuCantBuenas', "title": "Unidades Buenas" },
                {
                    "render": function (data, type, row) {
                        var sTurno = row.CDsModeloTurno + '|' + row.CDsDetModeloTurno;
                        return sTurno;
                    }
                },
                { "data": "CDsMaquinista", "className": 'CDsMaquinista', "title": "Operador" },
                { "data": "CDsAyudante", "className": 'CDsAyudante', "title": "Ayudante" },
                {
                    "title": "F. Registro", "render": function (data, type, row) {
                        var sCad = "No Registrada";
                        if (row.DFxFechaProduccion !== null) {
                            sCad = moment(row.DFxFechaProduccion).format('YYYY-MM-DD');
                        }
                        return sCad;
                    }
                },

                {
                    "data": "btnAnular", "className": 'btnAnular', "title": "", "width": "5%"
                    , "render": function (data, type, row) {
                        var sButton = '<button type="button" class="btn btn-danger btn-sm"><i class="fa fas fa-remove" aria - hidden="true" ></i ></button>';
                        return sButton;
                    }
                },



            ]
        });
    }

    function CargaDatosRecibosAprobados(detRecibos) {

        $('#tblDetRPAprobados').DataTable().destroy();

        $('#tblDetRPAprobados').DataTable({

            "order": [[0, "desc"]],
            orderable: false,
            retrieve: true,
            searching: true,
            fixedColumns: true,
            paging: true,

            //select: { style: 'multi', selector: 'td:first-child' },
            "data": detRecibos,

            "buttons": [
                'selectAll',
                'selectNone'
            ],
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
                { "data": "CCiMaquina", "className": 'CCiMaquina', "title": "Máquina" },
                { "data": "NNuIdOF", "className": 'NNuIdOF', "title": "Id OF" },
                { "data": "DocNum", "className": 'DocNum', "title": "DocNum" },
                { "data": "NNuIdRecibo", "className": 'NNuIdRecibo', "title": "Id Recibo" },
                { "data": "NNuCantBuenas", "className": 'NNuCantBuenas', "title": "Unidades Buenas" },
                {
                    "render": function (data, type, row) {
                        var sTurno = row.CDsModeloTurno + '|' + row.CDsDetModeloTurno;
                        return sTurno;
                    }
                },
                { "data": "CDsMaquinista", "className": 'CDsMaquinista', "title": "Operador" },
                { "data": "CDsAyudante", "className": 'CDsAyudante', "title": "Ayudante" },
                {
                    "title": "F. Registro", "render": function (data, type, row) {
                        var sCad = "No Registrada";
                        if (row.DFxFechaProduccion !== null) {
                            sCad = moment(row.DFxFechaProduccion).format('YYYY-MM-DD');
                        }
                        return sCad;
                    }
                },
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

    $('#btnApruebaRecibos').on('click', function () {
        var CCiMaquina = document.getElementById('txtMaquina').value;
        var NNuIdOFCab = document.getElementById('txtSelectOFArt').value;
        var table = $('#tblDetRPNoAprobados').DataTable();
        var dataSelected = table.rows(".selected").data().toArray();

        if (dataSelected.length === 0) { swal("Cancelled", "No existen registros seleccionados", "error"); return; }

        if (dataSelected.length <= 100) {
            newData = new Array();
            $.each(dataSelected, function (index, value) {
                var rp = {};
                rp.NNuIdRecibo = value.NNuIdRecibo;
                rp.NNuIdOF = value.NNuIdOF;
                rp.CCiMaquina = value.CCiMaquina;

                newData.push(rp);
            });

            var myJsonData = { recibos: newData };


            swal({
                title: "Recibo de Producción",
                text: "Desea aprobar los registros seleccionados?",
                type: "info",
                showCancelButton: true,
                closeOnConfirm: false,
                showLoaderOnConfirm: true
            }, function (isConfirm) {
                if (isConfirm) {
                    $.ajax(
                        {
                            type: "POST",
                            url: "/ModAprobacion/ApruebaRecibo",
                            data: JSON.stringify(myJsonData),
                            contentType: "application/json; charset=utf-8",
                            dataType: "json",
                            success: function (data) {
                                if (data.bResultado) {
                                    swal("Saved", data.Message, "success");
                                    ConsultaRecibosProduccion(myJsonData.recibos[0].CCiMaquina, NNuIdOFCab);
                                }
                                else {
                                    swal("Cancelled", data.Message, "error");

                                    if (!data.login) {
                                        window.setTimeout(function () {
                                            // location.href = '@Url.Action("Login", "Account")';
                                            location.href = '/Account/Login';
                                        }, 1500);
                                    }

                                    var table1 = $("#tblDetRPNoAprobados").dataTable();
                                    table1.fnDestroy();
                                }

                            }
                        });
                }
            });
        }

    });

    $("#tblDetRPAprobados").on('click', '.btnAnularAprobado', function () {
        var table = $('#tblDetRPAprobados').DataTable();
        var data = table.row($(this).parents('tr')).data();

        var NNuIdRecibo = data.NNuIdRecibo;
        var NNuIdOFCab = $('#txtOFArt').val(); // data.NNuIdOF;
        var NNuIdOFDet = data.NNuIdOF;
        var DocNum = data.DocNum;
        var CCiMaquina = $('#txtMaquina').val();

        var jsonCad = "{'NNuIdRecibo':'" + NNuIdRecibo + "'"
        jsonCad = jsonCad + ", 'NNuIdOFCab':'" + NNuIdOFCab + "'"
        jsonCad = jsonCad + ", 'NNuIdOFDet':'" + NNuIdOFDet + "'"
        jsonCad = jsonCad + ", 'CCiMaquina':'" + CCiMaquina + "'"
        jsonCad = jsonCad + "}";

        var sText = 'Esta seguro que desea rechazar el registro de la OF:' + DocNum;
        sText = sText + ';  Recibo: ' + NNuIdRecibo;

        swal({
            title: "Rechazo Recibos Producción",
            text: sText,
            type: "input",
            showCancelButton: true,
            closeOnConfirm: false,
            showLoaderOnConfirm: true,
            animation: "slide-from-top",
            inputPlaceholder: "Recibo Producción"
        }, function (inputValue) {

            if (inputValue === false) return false;
            if (inputValue === "") {
                swal.showInputError("¡Necesitas escribir motivo de Rechazo/Anulación !");
                return false;
            }

            var jsonCad = "{'NNuIdRecibo':'" + NNuIdRecibo + "'"
            jsonCad = jsonCad + ", 'NNuIdOFCab':'" + NNuIdOFCab + "'"
            jsonCad = jsonCad + ", 'NNuIdOFDet':'" + NNuIdOFDet + "'"
            jsonCad = jsonCad + ", 'CCiMaquina':'" + CCiMaquina + "'"
            jsonCad = jsonCad + ", 'CTxObservacion':'" + inputValue + "'"
            jsonCad = jsonCad + "}";

            if (inputValue) {
                $.ajax({
                    type: "POST",
                    url: "/ModAprobacion/RechazaAprobRecibo/",
                    data: jsonCad,
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    error: function (xhr, result, status) {
                        //alert('pilas ' + xhr.statusText + ' ' + xhr.responseText + ' ' + xhr.status);
                        swal("error", xhr.statusText, "error");
                    }, success: function (data) {

                        if (data.bResultado) {
                            swal("Saved", "El recibo fue rechazado correctamente", "success");
                            ConsultaRecibosProduccion(CCiMaquina, NNuIdOFCab);
                        }
                        else {
                            swal("Cancelled", data.Message, "error");
                        }
                    }
                });
            }
        });
    });

    $("#tblDetRPNoAprobados").on('click', '.btnAnular', function () {
        var table = $('#tblDetRPNoAprobados').DataTable();
        var data = table.row($(this).parents('tr')).data();
        var newData = new Array();

        var NNuIdRecibo = data.NNuIdRecibo;
        var NNuIdOFCab = $('#txtOFArt').val(); // data.NNuIdOF;
        var NNuIdOFDet = data.NNuIdOF;
        var DocNum = data.DocNum;
        var CCiMaquina = $('#txtMaquina').val();

        newData.push(data);

        var sText = 'Esta seguro que desea rechazar el registro de la OF:' + DocNum;
        sText = sText + ';  Recibo: ' + NNuIdRecibo;

        swal({
            title: "Rechazo Recibos Producción",
            text: sText,
            type: "input",
            showCancelButton: true,
            closeOnConfirm: false,
            showLoaderOnConfirm: true,
            animation: "slide-from-top",
            inputPlaceholder: "Recibo Producción"
        }, function (inputValue) {

            if (inputValue === false) return false;
            if (inputValue === "") {
                swal.showInputError("¡Necesitas escribir motivo de Rechazo/Anulación !");
                return false;
            }

            var jsonCad = "{'NNuIdRecibo':'" + NNuIdRecibo + "'"
            jsonCad = jsonCad + ", 'NNuIdOFCab':'" + NNuIdOFCab + "'"
            jsonCad = jsonCad + ", 'NNuIdOFDet':'" + NNuIdOFDet + "'"
            jsonCad = jsonCad + ", 'CCiMaquina':'" + CCiMaquina + "'"
            jsonCad = jsonCad + ", 'CTxObservacion':'" + inputValue + "'"
            jsonCad = jsonCad + "}";

            if (inputValue) {
                $.ajax({
                    type: "POST",
                    url: "/ModAprobacion/RechazaAprobRecibo/",
                    data: jsonCad,
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    error: function (xhr, result, status) {
                        //alert('pilas ' + xhr.statusText + ' ' + xhr.responseText + ' ' + xhr.status);
                        swal("error", xhr.statusText, "error");
                    }, success: function (data) {

                        if (data.bResultado) {
                            swal("Saved", "El recibo fue rechazado correctamente", "success");
                            ConsultaRecibosProduccion(CCiMaquina, NNuIdOFCab);
                        }
                        else {
                            swal("Cancelled", data.Message, "error");
                        }
                    }
                });
            }
        });
    });

    $('#btnSelectTodoReciboProduccion').click(function () {
        var table1 = $('#tblDetRPNoAprobados').DataTable();
        var data = table1.rows().data().toArray();
        for (var i = 0; i < data.length; i++) {
            table1.row(i).nodes().to$().addClass('selected');
        }
    });

    $('#btnBorrarSelecReciboProduccion').click(function () {
        var table1 = $('#tblDetRPNoAprobados').DataTable();
        table1.rows().deselect();
    });

    //#endregion

    //#region Scraps    
    $("#btnScraps").click(() => {
        var CCiMaquina = document.getElementById('txtMaquina').value;
        var NNuIdOF = document.getElementById('txtOFArt').value;
        consultarScraps(CCiMaquina, NNuIdOF);
    });

    function consultarScraps(CCiMaquina, NNuIdOF) {

        //if (CCiMaquina === '') {
        //    swal("Error", "Seleccione Máquina", "error");
        //    return;
        //}

        //if (NNuIdOF === '0' || NNuIdOF === '') {
        //    swal("Error", "Seleccione Orden de Fabricación", "error");
        //    return;
        //}

        if (NNuIdOF === "") {
            NNuIdOF = 0;
        }

        var jsonCad = "{'CCiMaquina':'" + CCiMaquina + "'"
        jsonCad = jsonCad + ", 'NNuIdOF': " + NNuIdOF
        jsonCad = jsonCad + "}";

        $.ajax({
            type: "POST",
            url: "/ModAprobacion/ConsultaUnidadesScraps",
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
            CargaDatosScraps(result.items);
        });

        //Aprobados
        $.ajax({
            type: "POST",
            url: "/ModAprobacion/ConsultaUnidadesScrapsAprobados",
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
            CargaDatosScrapsAprobados(result.items);
        });
    }

    function CargaDatosScraps(detScraps) {

        var table1 = $("#tblDetScrapsNoAprobados").dataTable();
        $('#tblDetScrapsNoAprobados').DataTable().destroy();

        $('#tblDetScrapsNoAprobados').DataTable({

            "order": [[0, "desc"]],
            orderable: false,
            retrieve: true,
            searching: true,
            fixedColumns: true,
            paging: true,

            select: { style: 'multi', selector: 'td:first-child' },
            "data": detScraps,

            "buttons": [
                'selectAll',
                'selectNone'
            ],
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

                { "data": "NNuIdOF", "className": 'NNuIdOF', "title": "Id OF" },
                { "data": "DocNum", "className": 'DocNum', "title": "DocNum" },
                { "data": "NNuIdRecibo", "className": 'NNuIdRecibo', "title": "Id Recibo" },
                { "data": "NNuSecuencia", "className": 'NNuSecuencia', "title": "Sec." },

                {
                    "title": "Motivo Scrap",
                    "render": function (data, type, row) {
                        var sMotivo = row.CTpMotivoScrap + ' |' + row.CDsMotivoScrap
                        return sMotivo;
                    }
                },


                {
                    "title": "Causa Scrap",
                    "render": function (data, type, row) {
                        var sCausa = row.CTpCausaScrap + ' |' + row.CDsDetMotivoScrap
                        return sCausa;
                    }
                },

                { "data": "NNuCantidad", "className": 'NNuCantidad', "title": "Cantidad" },
                { "data": "NNuKilosUMalas", "className": 'NNuKilosUMalas', "title": "Kg UM" },
                { "data": "CDsDetModeloTurno", "className": 'text-center', "title": "Turno" },
                {
                    "title": "F. Registro", "render": function (data, type, row) {
                        var sCad = "No Registrada";
                        if (row.DFxRegistro !== null) {
                            sCad = moment(row.DFxRegistro).format('YYYY-MM-DD');
                        }
                        return sCad;
                    }
                },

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

    function CargaDatosScrapsAprobados(detScraps) {

        $('#tblDetScrapsAprobados').DataTable().destroy();

        $('#tblDetScrapsAprobados').DataTable({

            "order": [[0, "desc"]],
            orderable: false,
            retrieve: true,
            searching: true,
            fixedColumns: true,
            paging: true,

            //select: { style: 'multi', selector: 'td:first-child' },
            "data": detScraps,

            "buttons": [
                'selectAll',
                'selectNone'
            ],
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

                { "data": "NNuIdOF", "className": 'NNuIdOF', "title": "Id OF" },
                { "data": "DocNum", "className": 'DocNum', "title": "DocNum" },
                { "data": "NNuIdRecibo", "className": 'NNuIdRecibo', "title": "Id Recibo" },
                { "data": "NNuSecuencia", "className": 'NNuSecuencia', "title": "Sec." },
                {
                    "title": "Motivo Scrap",
                    "render": function (data, type, row) {
                        var sMotivo = row.CTpMotivoScrap + ' |' + row.CDsMotivoScrap
                        return sMotivo;
                    }
                },

                {
                    "title": "Causa Scrap",
                    "render": function (data, type, row) {
                        var sCausa = row.CTpCausaScrap + ' |' + row.CDsDetMotivoScrap;
                        return sCausa;
                    }
                },
                { "data": "NNuCantidad", "className": 'NNuCantidad', "title": "Cantidad" },
                { "data": "NNuKilosUMalas", "className": 'NNuKilosUMalas', "title": "Kg UM" },
                { "data": "CDsDetModeloTurno", "className": 'text-center', "title": "Turno" },
                {
                    "title": "F. Registro", "render": function (data, type, row) {
                        var sCad = "No Registrada";
                        if (row.DFxRegistro !== null) {
                            sCad = moment(row.DFxRegistro).format('YYYY-MM-DD');
                        }
                        return sCad;
                    }
                },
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

    $('#btnApruebaScraps').on('click', function () {
        var CCiMaquina = document.getElementById('txtMaquina').value;
        var NNuIdOFCab = document.getElementById('txtSelectOFArt').value;
        var table = $('#tblDetScrapsNoAprobados').DataTable();
        var dataSelected = table.rows(".selected").data().toArray();

        if (dataSelected.length === 0) { swal("Cancelled", "No existen registros seleccionados", "error"); return; }

        if (dataSelected.length <= 100) {
            newData = new Array();
            $.each(dataSelected, function (index, value) {
                var rp = {};
                rp.NNuIdRecibo = value.NNuIdRecibo;
                rp.NNuIdOF = value.NNuIdOF;
                rp.NNuSecuencia = value.NNuSecuencia;
                rp.CCiMaquina = value.CCiMaquina;
                newData.push(rp);
            });

            var myJsonData = { scraps: newData };

            swal({
                title: "Unidades Malas / Scraps",
                text: "Desea actualizar aprobar los registros seleccionados?",
                type: "info",
                showCancelButton: true,
                closeOnConfirm: false,
                showLoaderOnConfirm: true
            }, function (isConfirm) {
                if (isConfirm) {
                    $.ajax(
                        {
                            type: "POST",
                            url: "/ModAprobacion/ApruebaScraps",
                            data: JSON.stringify(myJsonData),
                            contentType: "application/json; charset=utf-8",
                            dataType: "json",
                            success: function (data) {
                                if (data.bResultado) {
                                    consultarScraps(myJsonData.scraps[0].CCiMaquina, NNuIdOFCab);
                                    swal("Saved", data.Message, "success");
                                }
                                else {
                                    swal("Cancelled", data.Message, "error");

                                    if (!data.login) {
                                        window.setTimeout(function () {
                                            // location.href = '@Url.Action("Login", "Account")';
                                            location.href = '/Account/Login';
                                        }, 1500);
                                    }

                                    var table1 = $("#tblDetScrapsNoAprobados").dataTable();
                                    table1.fnDestroy();
                                }
                            }
                        });
                }
            });
        }
    });

    $("#tblDetScrapsAprobados").on('click', '.btnAnularAprobado', function () {
        var table = $('#tblDetScrapsAprobados').DataTable();
        var data = table.row($(this).parents('tr')).data();
        
        var NNuIdRecibo = data.NNuIdRecibo;
        var NNuIdOFCab = $('#txtSelectOFArt').val(); // data.NNuIdOF;
        var NNuIdOFDet = data.NNuIdOF;
        var DocNum = data.DocNum;
        var NNuSecuencia = data.NNuSecuencia;
        var CCiMaquina = $('#txtMaquina').val();

        if (NNuIdOFCab === "") {
            NNuIdOFCab = 0;
        }

        var sText = 'Esta seguro que desea rechazar el registro de Scarps de la OF ' + DocNum;
        sText = sText + ';  Recibo: ' + NNuIdRecibo + '; Secuencia:  ' + NNuSecuencia;

        swal({
            title: "Rechazo Unidades Malas / Scraps",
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
            
            var jsonCad = "{'NNuIdRecibo':'" + NNuIdRecibo + "'"
            jsonCad = jsonCad + ", 'NNuIdOFCab':'" + NNuIdOFCab + "'"
            jsonCad = jsonCad + ", 'NNuIdOFDet':'" + NNuIdOFDet + "'"
            jsonCad = jsonCad + ", 'CCiMaquina':'" + CCiMaquina + "'"
            jsonCad = jsonCad + ", 'NNuSecuencia':'" + NNuSecuencia + "'"
            jsonCad = jsonCad + ", 'CTxMotivoRechazo':'" + inputValue + "'"
            jsonCad = jsonCad + "}";

            $.ajax({
                type: "POST",
                url: "/ModAprobacion/RechazasScrap/",
                data: jsonCad,
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                error: function (xhr, result, status) {
                    swal("error", xhr.statusText, "error");
                }, success: function (data) {

                    if (data.bResultado) {
                        swal({
                            title: "Saved!",
                            text: "El recibo fue rechazado correctamente",
                            type: "success"
                        }, function () {
                            consultarScraps(CCiMaquina, NNuIdOFCab);
                            //CargaDatosAprobados(data.items);
                        });

                    }
                    else {
                        swal("Cancelled", data.Message, "error");
                    }

                }
            });
        });
    });

    $("#tblDetScrapsNoAprobados").on('click', '.btnAnular', function () {
        var table = $('#tblDetScrapsNoAprobados').DataTable();
        var data = table.row($(this).parents('tr')).data();

        var NNuIdRecibo = data.NNuIdRecibo;
        var NNuIdOFCab = $('#txtSelectOFArt').val(); // data.NNuIdOF;
        var NNuIdOFDet = data.NNuIdOF;
        var DocNum = data.DocNum;
        var NNuSecuencia = data.NNuSecuencia;
        var CCiMaquina = $('#txtMaquina').val();

        if (NNuIdOFCab === "") {
            NNuIdOFCab = 0;
        }

        var sText = 'Esta seguro que desea rechazar el registro de Scarps de la OF ' + DocNum;
        sText = sText + ';  Recibo: ' + NNuIdRecibo + '; Secuencia:  ' + NNuSecuencia;

        swal({
            title: "Rechazo Unidades Malas / Scraps",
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

            var jsonCad = "{'NNuIdRecibo':'" + NNuIdRecibo + "'"
            jsonCad = jsonCad + ", 'NNuIdOFCab':'" + NNuIdOFCab + "'"
            jsonCad = jsonCad + ", 'NNuIdOFDet':'" + NNuIdOFDet + "'"
            jsonCad = jsonCad + ", 'CCiMaquina':'" + CCiMaquina + "'"
            jsonCad = jsonCad + ", 'NNuSecuencia':'" + NNuSecuencia + "'"
            jsonCad = jsonCad + ", 'CTxMotivoRechazo':'" + inputValue + "'"
            jsonCad = jsonCad + "}";

            $.ajax({
                type: "POST",
                url: "/ModAprobacion/RechazasScrap/",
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
                            consultarScraps(CCiMaquina, NNuIdOFCab);
                        });

                    }
                    else {
                        swal("Cancelled", data.Message, "error");
                    }

                }
            });
        });
    });

    $('#btnSelectTodoScraps').click(function () {
        var table1 = $('#tblDetScrapsNoAprobados').DataTable();
        var data = table1.rows().data().toArray();
        for (var i = 0; i < data.length; i++) {
            table1.row(i).nodes().to$().addClass('selected');
        }
    });

    $('#btnBorrarSelecScraps').click(function () {
        var table1 = $('#tblDetScrapsNoAprobados').DataTable();
        table1.rows().deselect();
    });

    //#endregion

    //#region ParadaMaquina
    $("#btnParadaMaquina").click(() => {
        var CCiMaquina = document.getElementById('txtMaquina').value;
        var NNuIdOF = document.getElementById('txtOFArt').value;
        consultarParadaMaquinas(CCiMaquina, NNuIdOF);
    })

    function consultarParadaMaquinas(CCiMaquina, NNuIdOF) {
      
        if (NNuIdOF === "") {
            NNuIdOF = 0;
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
            CargaDatosParadaMaquina(result.items);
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
            CargaDatosAprobadosParadaMaquina(result.items);
        });
    }

    function CargaDatosParadaMaquina(detParametros) {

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
                { "data": "CDsMotivoParada", "className": 'CDsMotivoParada', "title": "Motivo Parada", "orderable": false },

                { "data": "CTpCausaParada", "className": 'CTpCausaParada', "title": "Cód Causa Parada", "orderable": false },

                { "data": "CDsCausaParada", "className": 'CDsCausaParada', "title": "Desc Causa Parada", "orderable": false },
                {
                    "data": "DFxInicio", "className": 'DFxInicio', "title": "Fecha Inicio", "orderable": false,
                    "render": function (data, type, row) {
                        return moment(row.DFxInicio).format('YYYY-MM-DD HH:mm:ss');
                    }
                },
                {
                    "data": "DFxFin", "className": 'DFxFin', "title": "Fecha Fin", "orderable": false,
                    "render": function (data, type, row) {

                        if (row.DFxFin === null) {
                            return "";
                        }
                        return moment(row.DFxFin).format('YYYY-MM-DD HH:mm:ss');
                    }
                },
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

    function CargaDatosAprobadosParadaMaquina(detParametros) {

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
                { "data": "CDsMotivoParada", "className": 'CDsMotivoParada', "title": "Motivo Parada", "orderable": false },
                { "data": "CTpCausaParada", "className": 'CTpCausaParada', "title": "Cód Causa Parada", "orderable": false },
                { "data": "CDsCausaParada", "className": 'CDsCausaParada', "title": "Desc Causa Parada", "orderable": false },
                {
                    "data": "DFxInicio", "className": 'DFxInicio', "title": "Fecha Inicio", "orderable": false,
                    "render": function (data, type, row) {
                        return moment(row.DFxInicio).format('YYYY-MM-DD HH:mm:ss');
                    }
                },
                {
                    "data": "DFxFin", "className": 'DFxFin', "title": "Fecha Fin", "orderable": false,
                    "render": function (data, type, row) {
                        if (row.DFxFin === null) {
                            return "";
                        }
                        return moment(row.DFxFin).format('YYYY-MM-DD HH:mm:ss');
                    }
                },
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

    $('#btnApruebaParadaMaquina').on('click', function () {

        var CCiMaquina = document.getElementById('txtMaquina').value;
        var NNuIdOFCab = document.getElementById('txtSelectOFArt').value;
        var table = $('#tblParadas').DataTable();
        var dataSelected = table.rows(".selected").data().toArray();

        if (dataSelected.length === 0) { swal("Cancelled", "No existen registros seleccionados", "error"); return; }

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
                                    //consultarParadaMaquinas(myJsonData.paradaMaq[0].CCiMaquina, NNuIdOFCab);
                                    consultarParadaMaquinas(CCiMaquina, NNuIdOFCab);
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

    $("#tblParadasAprobadas").on('click', '.btnAnularAprobado', function () {
        var table = $('#tblParadasAprobadas').DataTable();
        var data = table.row($(this).parents('tr')).data();

        var NNuIdParadaMaquina = data.NNuIdParadaMaquina;
        var CTpCausaParada = data.CTpCausaParada;
        var NNuIdOFDet = data.NNuIdOF;
        var CCiMaquina = $('#txtMaquina').val();
        var NNuIdOF = $('#txtSelectOFArt').val();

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

    $("#tblParadas").on('click', '.btnAnular', function () {

        var table = $('#tblParadas').DataTable();
        var data = table.row($(this).parents('tr')).data();

        var NNuIdParadaMaquina = data.NNuIdParadaMaquina;
        var CTpCausaParada = data.CTpCausaParada;
        var NNuIdOFDet = data.NNuIdOF;
        var CCiMaquina = $('#txtMaquina').val();
        var NNuIdOF = $('#txtSelectOFArt').val();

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
                            //CargaDatosAprobadosParadaMaquina(data.ListParametros);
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

    $('#btnSelectTodoParadaMaquina').click(function () {
        var table1 = $('#tblParadas').DataTable();
        var data = table1.rows().data().toArray();
        for (var i = 0; i < data.length; i++) {
            table1.row(i).nodes().to$().addClass('selected');
        }
    });

    $('#btnBorrarSelecParadaMaquina').click(function () {
        var table1 = $('#tblParadas').DataTable();
        table1.rows().deselect();
    });

    //#endregion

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

    function nuevo() {
        //Reset select2
        $("#txtSelectMaquina").select2("val", "");
        document.getElementById('txtMaquina').value = "";

        $("#txtSelectOFArt").select2("val", "");
        document.getElementById('txtOFArt').value = 0;

        //Destroy datatables Parada Máquina
        $('#tblParadas, #tblParadasAprobadas').DataTable().clear().draw();
        ////Destroy datatables Scraps
        $('#tblDetScrapsAprobados, #tblDetScrapsNoAprobados').DataTable().clear().draw();
        ////Destroy datatables Recibo Producción
        $('#tblDetRPAprobados, #tblDetRPNoAprobados').DataTable().clear().draw();
    }
});