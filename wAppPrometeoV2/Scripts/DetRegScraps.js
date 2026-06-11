
$(document).ready(function () {

    $('.int').inputmask({ 'alias': 'integer', rightAlign: false, 'groupSeparator': ',', 'autoGroup': true });
    $('.decimal').inputmask({ 'alias': 'decimal', rightAlign: false, 'groupSeparator': ',', 'autoGroup': true });

    $("#txtSelectMaquina").on("select2-selecting", function (e) {

        var sMaquinas = document.getElementById('txtMaquina').value;

        if (e.val == "TODAS") { sMaquinas = e.val; }
        else {
            if (sMaquinas == "") { sMaquinas = e.val; }
            else { sMaquinas = e.val; }
        }


        document.getElementById('txtMaquina').value = sMaquinas;
    });

    $('#txtSelectMaquina').on("change", function (e) {

        if (e.val == "") {
            $("#txtSelectMaquina").select2("val", "");
            document.getElementById('txtCCiMaquina').value = null;
        }

    });

    $('#txtSelectMaquina').select2({
        width: '80%',
        allowClear: true,
        multiple: false,
        //minimumInputLength: 3,
        placeholder: "Selccione Máquina",

        ajax: {
            url: '/Produccion/GetMaquina',
            dataType: 'json',

            data: function (term, page) {
                return {
                    q: term, // search term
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

    $("#txtSelectCabScrap").on("select2-selecting", function (e) {

        document.getElementById('txtCabScrap').value = e.val;

    });

    $('#txtSelectCabScrap').on("change", function (e) {

        if (e.val == "") {
            $("#txtSelectCabScrap").select2("val", "");
            document.getElementById('txtCabScrap').value = null;
        }

    });

    $('#txtSelectCabScrap').select2({
        width: '80%',
        allowClear: true,
        multiple: false,
        //minimumInputLength: 3,
        placeholder: "Selccione Motivo Scrap",

        ajax: {
            url: '/Produccion/GetCabMotivoScrap',
            dataType: 'json',

            data: function (term, page) {
                return {
                    CCiMotivoScrap: term, // search term
                };
            },
            results: function (data, page) { // parse the results into the format expected by Select2.

                return { results: data.CabMotivoScrap };

            },
            cache: true
        },
        dropdownCssClass: "bigdrop", // apply css that makes the dropdown taller
        escapeMarkup: function (m) { return m; } // we do not want to escape markup since we are displaying html in results
    });

    $("#txtSelectDetScrap").on("select2-selecting", function (e) {
        document.getElementById('txtDetScrap').value = e.val;

    });

    $('#txtSelectDetScrap').on("change", function (e) {

        if (e.val == "") {
            $("#txtSelectDetScrap").select2("val", "");
            document.getElementById('txtDetScrap').value = null;
        }

    });

    $('#txtSelectDetScrap').select2({
        width: '80%',
        allowClear: true,
        multiple: false,
        //minimumInputLength: 3,
        placeholder: "Selccione Causa Scrap",

        ajax: {
            url: '/Produccion/GetDetMotivoParada',
            dataType: 'json',

            data: function (term, page) {

                var txtCabScrap = $("#txtCabScrap").val();

                if (txtCabScrap == "") {
                    swal({
                        type: "error",
                        title: 'Cancelled',
                        text: "Debe seleccionar el Motivo de Scrap",
                        showConfirmButton: true
                    });
                    return;
                }

                return {
                    CCiMotivoScrap: $("#txtCabScrap").val(),
                    CCiDetMotivoScrap: term,
                };
            },
            results: function (data, page) { // parse the results into the format expected by Select2.

                return { results: data.DetMotivoScrap };

            },
            cache: true
        },
        dropdownCssClass: "bigdrop", // apply css that makes the dropdown taller
        escapeMarkup: function (m) { return m; } // we do not want to escape markup since we are displaying html in results
    });

    $('#btnGenerar').on('click', function () {
        var objDetMotivoScraps = {};


        var txtCabMotivoScrap = $("#txtCabScrap").val();
        var txtDetMotivoScrap = $("#txtDetScrap").val();

        if (txtCabMotivoScrap == "") {
            swal({
                type: "error",
                title: 'Cancelled',
                text: "Motivo de Scrap en blanco!",
                showConfirmButton: true
            });
        }

        objDetMotivoScraps.NNuIdScraps = $("#txtNNuSecuencia").val();
        objDetMotivoScraps.NNuIdOF = $("#txtNNuIdOF").val();
        objDetMotivoScraps.CTpMotivoScrap = txtCabMotivoScrap;
        objDetMotivoScraps.CTpCausaScrap = txtDetMotivoScrap;
        objDetMotivoScraps.NNuCantidad = $("#txtNNuCantidad").val();
        objDetMotivoScraps.NNuKilosUMalas = $("#txtNNuKilosUMalas").val();
        objDetMotivoScraps.NNuKilosRebaba = 0; 
        objDetMotivoScraps.NNuKilosScrab = 0;
        objDetMotivoScraps.CTxObservaciones = $("#txtComentarios").val();
        objDetMotivoScraps.CCeDetScrap = 'A';
        objDetMotivoScraps.CCeAprobacion = 'P'

        var myJsonData = {
            detScraps: objDetMotivoScraps,
            NNuIdOF: $("#txtNNuIdOF").val()
        };

        var previousWindowKeyDown = window.onkeydown;
        var text = "¿Desea grabar el Motivo de Unidad Mala / Scrap ?";
        var type = "info";


        swal({
            title: "Parada de Máquina ",
            text: text,
            type: type,
            showCancelButton: true,
            closeOnConfirm: false,
            showLoaderOnConfirm: true
        }, function (isConfirm) {
            window.onkeydown = previousWindowKeyDown;
            if (isConfirm) {

                $.ajax({
                    url: "/Produccion/GeneraMotivoScrap",
                    type: "POST",
                    data: JSON.stringify(myJsonData),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (data) {
                        if (data.bResultado) {
                            swal("Saved", data.Message, "success");
                            /* 
                             var myUrl = '@Url.Action("Solution","Partner")/' + myjavascriptID;
                            $.ajax.load(myUrl); // or whatever

                             */

                            // var myUrl = '@Url.Action("RegParadaMaquina","Produccion")';
                            // var myUrl = @Html.Hidden("RedirectTo", Url.Action("RegParadaMaquina", "Produccion"));
                            var myUrl = '/Produccion/RegDetScraps'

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


    $('#btnConsultar').on('click', function () {

        var sMaquinas = document.getElementById('txtMaquina').value;
        $('#boxOFs').show();


        $.ajax({
            type: "GET",
            url: "/Produccion/GetDetOF",
            dataType: "json",
            data: { CCiMaquina: $('#txtMaquina').val() },
            success: function (data) {
                console.log(data.DetOFs);

                if (data.DetOFs.length > 0)
                {
                    $('#tblDetOF').DataTable().destroy();

                    $('#tblDetOF').DataTable({
                        orderable: false,
                        retrieve: true,
                        searching: true,
                        scrollY: true,
                        scrollX: true,
                        scrollCollapse: false,
                        fixedColumns: true,
                        paging: false,
                        scrollY: "484px",
                        "data": data.DetOFs,
                        "columns": [

                            { "data": "NNuPrioridad", "className": 'NNuPrioridad', "title": "Pri", "visible": true },
                            { "data": "DocNum", "className": 'DocNum', "title": "OF Sap" },
                            { "data": "NNuIdOF", "className": 'NNuIdOF', "title": "NNuIdOF", "visible": true },
                            { "data": "ItemCode", "className": 'ItemCode', "title": "ItemCode" },
                            { "data": "ItemName", "className": 'ProdName', "title": "ItemName" },
                            {
                                "data": "btnEdit", "className": 'btnEdit', "title": "", "width": "5%"
                                , "render": function (data, type, row) {
                                    return '<button type="button" class="btn btn-info btn-sm"><i class="fa fas fa-plus" aria - hidden="true" ></i ></button>';
                                }
                            },
                        ]
                    });
                }

                else
                {
                    swal({
                        title: "Registro Scraps",
                        text: "No existen registros",
                        type: "danger"
                    });

                }

            }

        });




    });

    $('#tblDetOF').on('click', 'button', function () {
        var temp = $('#tblDetOF').DataTable().row($(this).parents('tr')).data();


        $.ajax({
            type: "GET",
            url: "/Produccion/GetDetUnidadesMalas",
            dataType: "json",
            data: { NNuIdOF: temp.NNuIdOF },
            success: function (data) {
                $("#boxDetScraps").show();
          
             
                loadDetalleScraps(data.ListDetaUnidadesMalas);

                $("#txtNNuSecuenicaId").val(data.iSecUnidadesMalas);
                $("#txtNNuSecuencia").val(0); 
                $("#txtNNuIdOF").val(temp.NNuIdOF);
           
            }
        });

    });

    $('#tblDetScraps').on('click', '.btnEdit', function () {
        var temp = $('#tblDetScraps').DataTable().row($(this).parents('tr')).data();

        //if (temp.CCeDetScrap == 'A') {

        //}


        $.ajax({


            type: "GET",
            url: "/Produccion/ConsultaDetMotivosScraps",
            dataType: "json",
            data: {
                NNuIdOF: temp.NNuIdOF,
                NNuIdScraps: temp.NNuIdScraps
            },
            success: function (data) {

                $.each(data.ListDetaUnidadesMalas, function (index, value) {


                    $("#txtNNuSecuenicaId").val(value.NNuIdScraps);
                    $("#txtNNuSecuencia").val(value.NNuIdScraps);

                    $("#txtNNuIdOF").val(value.NNuIdOF);

                    $('#txtSelectCabScrap').select2('data', {
                        id: value.CCiMotivo
                        , text: value.CDsMotivoScrap
                    });

                    $('#txtSelectDetScrap').select2('data', {
                        id: value.CTpCausa
                        , text: value.CDsDetMotivoScrap
                    });

                    $("#txtCabScrap").val(value.CCiMotivo);
                    $("#txtDetScrap").val(value.CTpCausa);

                    $("#txtNNuCantidad").val(value.NNuCantidad);
                    $("#txtNNuKilosUMalas").val(value.NNuKilosUMalas);
                    $("#txtComentarios").val(value.CTxObservaciones);


                });
               



            }


        });


    });

    function count_it() {
        var el_t = document.getElementById('txtComentarios');
        var length = el_t.getAttribute("maxlength");
        var el_c = document.getElementById('count');
        el_c.innerHTML = length;

        el_t.onkeyup = function () {
            document.getElementById('count').innerHTML = (length - this.value.length);
        };
    }

    function loadDetalleScraps(detScraps)
    {
        $('#tblDetScraps').DataTable().destroy();

        $('#tblDetScraps').DataTable({
            "order": [[0, "desc"]],
            orderable: false,
            retrieve: true,
            searching: true,
            fixedColumns: true,
            paging: false,
            "data": detScraps, 
            "columns": [
                {
                    "title": "Id Scrap | Id OF ",
                    "render": function (data, type, row) {
                        var sCad = "";
                        sCad = row.NNuIdScraps + '|' + row.NNuIdOF 
                        return sCad;
                    }
                },

                { "data": "CDsMotivoScrap", "className": 'CDsMotivoScrap', "title": "Causa Scrap" },
                { "data": "CDsDetMotivoScrap", "className": 'CDsDetMotivoParada', "title": "Motivo Scrap" },
                { "data": "NNuCantidad", "className": 'NNuCantidad', "title": "Unidades" },
                { "data": "NNuKilosUMalas", "className": 'NNuKilosUMalas', "title": "Peso (Kg)" },
                {
                    "data": "CCeDetScrap", "className": 'CCeDetScrap', "title": "Estado Registro"
                 
                },

                {
                    "data": "btnEdit", "className": 'btnEdit', "title": "", "width": "5%"
                    , "render": function (data, type, row) {
                        var sButton = '<button type="button" class="btn btn-info btn-sm"><i class="fa fas fa-edit" aria - hidden="true" ></i ></button>';

                        if (row.CCeParadaMaquina == 'T') {
                            sButton = '<i class="fa fas fa-edit" aria - hidden="true" ></i >';
                        }
                        if (row.CCeParadaMaquina == "N") { sButton = ''; }

                        return sButton;
                    }
                },
                {
                    "data": "btnAnular", "className": 'btnAnular', "title": "", "width": "5%"
                    , "render": function (data, type, row) {
                        var sButton = '<button type="button" class="btn btn-danger btn-sm"><i class="fa fas fa-remove" aria - hidden="true" ></i ></button>';

                        if (row.CCeParadaMaquina == "N") { sButton = ''; }

                        return sButton;
                    }
                },


            ]
        });



    }

});