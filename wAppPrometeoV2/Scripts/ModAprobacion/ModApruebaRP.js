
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
                    , CCiMaquina: CCiMaquina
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
        var myJsonData = { detOrdens: newData };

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
                            CargaDatosRecibos(data.DetRecibos);
                        }
                        else {
                            swal("Cancelled", data.Message, "error");
                        }
              
                        

                        // $('#tblDetRPNoAprobados').data.ajax.reload();// table1.ajax.reload;


                    }
                });
            }
        });

    });

    
    $('#btnApruebaRecibos').on('click', function () {
        var CCiMaquina = document.getElementById('txtMaquina').value;
        var NNuIdOFCab = document.getElementById('txtOFArt').value;
        var table = $('#tblDetRPNoAprobados').DataTable();
        var dataSelected = table.rows(".selected").data().toArray();

        if (dataSelected.length === 0) { swal("Cancelled", "No existen registros seleccionados", "error"); return; }

        if (dataSelected.length <= 100)
        {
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
                title: "Ordenes de Fabricación ",
                text: "Desea actualizar los registros seleccionados?",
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
                                    ConsultaRecibosProduccion(myJsonData.recibos[0].CCiMaquina, myJsonData.recibos[0].NNuIdOF);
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

    $('#btnConsultar').on('click', function () {
        var CCiMaquina = document.getElementById('txtMaquina').value;
        var NNuIdOF = document.getElementById('txtOFArt').value;
        ConsultaRecibosProduccion(CCiMaquina, NNuIdOF);
    });

    $('#btnNuevo').on('click', function () {
        nuevo();
    });

    function ConsultaRecibosProduccion(CCiMaquina, NNuIdOF)
    {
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

    $('#btnSelectTodo').click(function () {
        var table1 = $('#tblDetRPNoAprobados').DataTable();
        var data = table1.rows().data().toArray();
        for (var i = 0; i < data.length; i++) {
            table1.row(i).nodes().to$().addClass('selected');
        }
    });

    $('#btnBorrarSelec').click(function () {
        var table1 = $('#tblDetRPNoAprobados').DataTable();
        table1.rows().deselect();
    });


    function CargaDatosRecibos(detRecibos)
    {

        var table1 = $("#tblDetRPNoAprobados").dataTable();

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
                { "data": "CCiMaquina", "className": 'CCiMaquina', "title": "Máquina", "width": "5%" },
                { "data": "NNuIdOF", "className": 'NNuIdOF', "title": "Id OF", "width": "5%" },
                { "data": "DocNum", "className": 'DocNum', "title": "DocNum", "width": "5%" },
                { "data": "NNuIdRecibo", "className": 'NNuIdRecibo', "title": "Id Recibo", "width": "5%" },
                { "data": "NNuCantBuenas", "className": 'NNuCantBuenas', "title": "Unid Buenas", "width": "5%" },
                {
                    "render": function (data, type, row) {
                        var sTurno = row.CDsModeloTurno + '|' + row.CDsDetModeloTurno;
                        return sTurno;
                    }
                },
                { "data": "CDsMaquinista", "className": 'CDsMaquinista', "title": "Operador" },
                { "data": "CDsAyudante", "className": 'CDsAyudante', "title": "Ayudante" },
                {
                    "title": "F. Registro", "width": "5%", "render": function (data, type, row) {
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

    $("#tblDetRPAprobados").on('click', '.btnAnularAprobado', function () {
        var table = $('#tblDetRPAprobados').DataTable();
        var data = table.row($(this).parents('tr')).data();
        var newData = new Array();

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
                            ConsultaRecibosProduccion(CCiMaquina, NNuIdOFDet);
                        }
                        else {
                            swal("Cancelled", data.Message, "error");
                        }
                    }
                });
            }
        });
    });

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
                { "data": "CCiMaquina", "className": 'CCiMaquina', "title": "Máquina", "width": "5%" },
                { "data": "NNuIdOF", "className": 'NNuIdOF', "title": "Id OF", "width": "5%" },
                { "data": "DocNum", "className": 'DocNum', "title": "DocNum", "width": "5%" },
                { "data": "NNuIdRecibo", "className": 'NNuIdRecibo', "title": "Id Recibo", "width": "5%" },
                { "data": "NNuCantBuenas", "className": 'NNuCantBuenas', "title": "Unid Buenas", "width": "5%"  },
                {
                    "render": function (data, type, row) {
                        var sTurno = row.CDsModeloTurno + '|' + row.CDsDetModeloTurno;
                        return sTurno;
                    }
                },
                { "data": "CDsMaquinista", "className": 'CDsMaquinista', "title": "Operador" },
                { "data": "CDsAyudante", "className": 'CDsAyudante', "title": "Ayudante" },
                {
                    "title": "F. Registro", "width": "5%", "render": function (data, type, row) {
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

    function nuevo() {
        //Reset select2
        $("#txtSelectMaquina").select2("val", "");
        document.getElementById('txtMaquina').value = "";

        $("#txtSelectOFArt").select2("val", "");
        document.getElementById('txtOFArt').value = 0;

        //Destroy datatables
        $('#tblDetRPNoAprobados, #tblDetRPAprobados').DataTable().clear().draw();
        $('#tblDetRPNoAprobados').DataTable().destroy();
        $('#tblDetRPAprobados').DataTable().destroy();
    }
   
});