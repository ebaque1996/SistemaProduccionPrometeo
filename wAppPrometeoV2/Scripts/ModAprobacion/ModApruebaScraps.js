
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

    $('#btnConsultar').on('click', function () {

        var CCiMaquina = document.getElementById('txtMaquina').value;
        var NNuIdOF = document.getElementById('txtOFArt').value;
        consultarScraps(CCiMaquina, NNuIdOF);
    });

    $('#btnNuevo').on('click', function () {
        nuevo();
    });

    function consultarScraps(CCiMaquina, NNuIdOF) {

        if (CCiMaquina === '') {
            swal("Error", "Seleccione Máquina", "error");
            return;
        }

        if (NNuIdOF === '0' || NNuIdOF === '') {
            swal("Error", "Seleccione Orden de Fabricación", "error");
            return;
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
            CargaDatos(result.items);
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
            CargaDatosAprobados(result.items);
        });
    }

    $('#btnSelectTodo').click(function () {
        var table1 = $('#tblDetScrapsNoAprobados').DataTable();
        var data = table1.rows().data().toArray();
        for (var i = 0; i < data.length; i++) {
            table1.row(i).nodes().to$().addClass('selected');
        }
    });

    $('#btnBorrarSelec').click(function () {
        var table1 = $('#tblDetScrapsNoAprobados').DataTable();
        table1.rows().deselect();
    });

    $('#btnApruebaScraps').on('click', function () {
        var CCiMaquina = document.getElementById('txtMaquina').value;
        var NNuIdOFCab = document.getElementById('txtOFArt').value;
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
                                    consultarScraps(myJsonData.scraps[0].CCiMaquina, myJsonData.scraps[0].NNuIdOF);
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


    $("#tblDetScrapsNoAprobados").on('click', '.btnAnular', function () {
        var table = $('#tblDetScrapsNoAprobados').DataTable();
        var data = table.row($(this).parents('tr')).data();
        
        var NNuIdRecibo = data.NNuIdRecibo;
        var NNuIdOFCab = $('#txtOFArt').val(); // data.NNuIdOF;
        var NNuIdOFDet = data.NNuIdOF;
        var DocNum = data.DocNum;
        var NNuSecuencia = data.NNuSecuencia;
        var CCiMaquina = $('#txtMaquina').val();

       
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
        }, function (inputValue)
            {
               
                if (inputValue === false) return false;
                if (inputValue === "")
                {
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
                                CargaDatos(data.items);
                            });

                        }
                        else {
                            swal("Cancelled", data.Message, "error");
                        }

                    }
                });


                // swal("¡Bien!", "Escribiste:" + inputValue, "éxito");
        });
        
    });

    function CargaDatos(detScraps)
    {

        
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
                } ,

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

    $("#tblDetScrapsAprobados").on('click', '.btnAnularAprobado', function () {
        var table = $('#tblDetScrapsAprobados').DataTable();
        var data = table.row($(this).parents('tr')).data();

        var NNuIdRecibo = data.NNuIdRecibo;
        var NNuIdOFCab = $('#txtOFArt').val(); // data.NNuIdOF;
        var NNuIdOFDet = data.NNuIdOF;
        var DocNum = data.DocNum;
        var NNuSecuencia = data.NNuSecuencia;
        var CCiMaquina = $('#txtMaquina').val();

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
                                consultarScraps(CCiMaquina, NNuIdOFDet);
                                //CargaDatosAprobados(data.items);
                            });

                        }
                        else {
                            swal("Cancelled", data.Message, "error");
                        }

                    }
                });

                // swal("¡Bien!", "Escribiste:" + inputValue, "éxito");
            });

    });

    function CargaDatosAprobados(detScraps) {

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

    function nuevo() {
        //Reset select2
        $("#txtSelectMaquina").select2("val", "");
        document.getElementById('txtMaquina').value = "";

        $("#txtSelectOFArt").select2("val", "");
        document.getElementById('txtOFArt').value = 0;

        //Destroy datatables
        $('#tblDetScrapsNoAprobados, #tblDetScrapsAprobados').DataTable().clear().draw();
        $('#tblDetScrapsNoAprobados').DataTable().destroy();
        $('#tblDetScrapsAprobados').DataTable().destroy();
    }

});