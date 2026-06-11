
$(document).ready(function () {

    var CDsMaquinista;
    var CDsAyudante;
    var NNuIdOF;
    var date = new Date();
    date.setDate(date.getDate());
    $("#txtFechaIni").val(moment(date).format('YYYY-MM-DD'));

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

    $("#txtSelectCabMotivoParada").on("select2-selecting", function (e) {

        document.getElementById('txtCabMotivoParada').value = e.val;

    });

    $("#txtSelectDetMotivoParada").on("select2-selecting", function (e) {

        document.getElementById('txtDetMotivoParada').value = e.val;
        $("#txtCCiMotivoParada").val(e.object.CCiMotivoParada);
        $("#txtCDsMotivoParada").val(e.object.CDsMotivoParada);


        $('#txtSelectCabMotivoParada').select2('data', {
            id: e.object.CCiMotivoParada
            , text: e.object.CDsMotivoParada
        });

    });


    $('#txtSelectDetMotivoParada').on("change", function (e) {

        if (e.val == "") {
            $("#txtSelectDetMotivoParada").select2("val", "");
            document.getElementById('txtDetMotivoParada').value = null;

            $("#txtCCiMotivoParada").val("");
            $("#txtCDsMotivoParada").val("");

            $('#txtSelectCabMotivoParada').select2('data', null);
        }

    });

    $('#txtSelectDetMotivoParada').select2({
        width: '100%',
        allowClear: true,
        multiple: false,
        //minimumInputLength: 3,
        placeholder: "Seleccione Causa de Parada",

        ajax: {
            url: '/Produccion/GetDetMotivoParada',
            dataType: 'json',

            data: function (term, page) {

                var txtCabMotivoParada = $("#txtCabMotivoParada").val();

                return {
                    CCiMotivoParada: null, // $("#txtCabMotivoParada").val(),
                    CDsDetMotivoParada: term
                };
            },
            results: function (data, page) { // parse the results into the format expected by Select2.

                return { results: data.DetMotivoParada };

            },
            cache: true
        },
        dropdownCssClass: "bigdrop", // apply css that makes the dropdown taller
        escapeMarkup: function (m) { return m; } // we do not want to escape markup since we are displaying html in results
    });

    //$("#txtSelectDetMotivoParada").on("select2-selecting", function (e) {
    //    document.getElementById('txtDetMotivoParada').value = e.val;
        
    //});
    $('#txtSelectMaquina').on("change", function (e) {

        if (e.val == "") {
            $("#txtSelectMaquina").select2("val", "");
            document.getElementById('txtCCiMaquina').value = null;
        }

    });

    $('#txtSelectCabMotivoParada').on("change", function (e) {

        $('#txtSelectDetMotivoParada, #txtDetMotivoParada').select2('data', null);
        document.getElementById('txtDetMotivoParada').value = "";

        if (e.val == "") {
            $("#txtSelectCabMotivoParada").select2("val", "");
            document.getElementById('txtCabMotivoParada').value = null;
            $("#txtSelectDetMotivoParada").select2("val", "");
            document.getElementById('txtDetMotivoParada').value = null;
        }

    });

    //$('#txtSelectDetMotivoParada').on("change", function (e) {

    //    if (e.val == "") {
    //        $("#txtSelectDetMotivoParada").select2("val", "");
    //        document.getElementById('txtDetMotivoParada').value = null;
    //    }

    //});

    var CCiModTurno;
    var CCiDetModturno;

    $('#txtSelectTurno').on("change", (e)=> {
        var turno = e.added;
        if (e.val == "") {
            $("#txtSelectTurno").select2("val", "");
            document.getElementById('txtSelectTurno').value = null;
            $("#txtModTurno").val("");
        } else {
            CCiModTurno = turno.CCiModeloTurno;
            CCiDetModturno = turno.CCiDetModeloTurno;
            $("#txtModTurno").val(turno.id);
        }
    });

    $('#txtSelectTurno').select2({
        width: '100%',
        allowClear: true,
        multiple: false,
        //minimumInputLength: 3,
        placeholder: "Seleccione Turno",

        ajax: {
            url: '/Produccion/GetListaTurnos',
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

    $('#txtSelectMaquina').select2({
        width: '80%',
        allowClear: true,
        multiple: false,
        //minimumInputLength: 3,
        placeholder: "Seleccione Máquina",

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

    $('#txtSelectCabMotivoParada').select2({
        width: '100%',
        allowClear: true,
        multiple: false,
        //minimumInputLength: 3,
        placeholder: "Seleccione Motivo Parada de Máquina",

        ajax: {
            url: '/Produccion/GetCabMotivoParada',
            dataType: 'json',

            data: function (term, page) {
                return {
                    CCiMotivoParada: term, // search term
                };
            },
            results: function (data, page) { // parse the results into the format expected by Select2.

                return { results: data.CabMotivoParada };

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
        placeholder: "OF Sap",

        ajax: {
            url: '/Produccion/GetOFs',
            dataType: 'json',

            data: function (term, page) {

                return {
                    q: term, cerr: document.getElementById("cboxCons").checked // search term
                    , CCiMaquina: $('#txtSelectMaquina').val()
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

    //$('#txtSelectOFArt').select2({
    //    width: '100%',
    //    allowClear: true,
    //    minimumInputLength: 3,
    //    placeholder: "OF Sap",

    //    ajax: {
    //        url: '/Produccion/GetOFs',
    //        dataType: 'json',

    //        data: function (term, page) {
    //            //var CCiMaquina = $('#txtMaquina').val();
    //            return {
    //                q: term, cerr: document.getElementById("cboxCons").checked // search term
    //            };
    //        },
    //        results: function (data, page) { // parse the results into the format expected by Select2.
    //            // since we are using custom formatting functions we do not need to alter the remote JSON data
    //            return { results: data.items };
    //        },
    //        cache: true
    //    },
    //    dropdownCssClass: "bigdrop", // apply css that makes the dropdown taller
    //    escapeMarkup: function (m) { return m; } // we do not want to escape markup since we are displaying html in results
    //});

    $('#txtSelectOperador').select2({
        width: '100%',
        allowClear: true,
        // minimumInputLength: 3,
        placeholder: "Operador",

        ajax: {
            url: '/Produccion/GetMaquinistas',
            dataType: 'json',

            data: function (term, page) {
                return {
                    q: term, oper: null // search term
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

    $('#txtSelectOperador').on("change", function (e) {

        if (e.val === "") {
            $("#txtSelectAyudante").select2("val", "");
            $('#txtSelectAyudante').select2('disable');
        } else {
            let maquinista = $("#txtSelectOperador").select2('data').text;
            let NombreMaquinista = maquinista.split('|');
            CDsMaquinista = NombreMaquinista[2];

            $('#txtSelectAyudante').select2('enable');
            $("#txtSelectAyudante").select2("val", "");
        }

    });

    $('#txtSelectAyudante').on("change", function (e) {
        if (e.val !== "") {
            let ayudante = $("#txtSelectAyudante").select2('data').text;
            let Nombreayudante = ayudante.split('|');
            CDsAyudante = Nombreayudante[2];
        }        
    });

    $('#txtSelectAyudante').select2({
        width: '100%',
        allowClear: true,
        // minimumInputLength: 3,
        placeholder: "Ayudante",

        ajax: {
            url: '/Produccion/GetMaquinistas',
            dataType: 'json',

            data: function (term, page) {
                return {
                    q: term, oper: $('#txtSelectOperador').val() // search term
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

    $("#btnNuevo").click(() => {
        $("#txtSelectOFArt").select2("val", "");
        $('#txtSelectOFArt').select2('enable');
        $("#txtSelectCabMotivoParada").select2("val", "");
        $("#txtSelectDetMotivoParada").select2("val", "");
        $("#txtSelectOperador").select2("val", "");
        $("#txtSelectAyudante").select2("val", "");
        $('#txtSelectAyudante').select2('disable');
        $("#txtSelectTurno").select2("val", "");
        $("#txtModTurno").val("");
        $("#txtFechaIni").val("");
        $("#txtNNuIdParadaMaquina").val("");

        var date = new Date();
        date.setDate(date.getDate());
        $("#txtFechaIni").val(moment(date).format('YYYY-MM-DD'));
        $("#txtHoraIniPr").val("");
        $("#txtFechaFin").val("");
        $("#txtHoraFinPr").val("");
        $("#CTxObservaciones").val("");        
    })

    $('#btnConsultar').on('click', function () {

        $('#boxOFs').show();

        $("#txtSelectOFArt").select2("val", "");
        $("#txtSelectCabMotivoParada").select2("val", "");
        $("#txtSelectDetMotivoParada").select2("val", "");
        $("#txtSelectOperador").select2("val", "");
        $("#txtSelectAyudante").select2("val", "");
        $('#txtSelectAyudante').select2('disable');
        $("#txtSelectTurno").select2("val", "");
        $("#txtModTurno").val("");
        $("#txtFechaIni").val("");
        $("#txtHoraIniPr").val("");
        $("#txtFechaFin").val("");
        $("#txtHoraFinPr").val("");
        $("#CTxObservaciones").val("");

        $.ajax({
            type: "GET",
            //url: "/Produccion/GetDetOF",
            url: "/Produccion/GetDetParadaMaquina2",
            dataType: "json",
            data: { CCiMaquina: $('#txtMaquina').val() },
            success: function (data) {

                loadDetalleParadasMaquina(data.detParadaMaquina);

                //$("#txtNNuIdOF").val(temp.NNuIdOF);
                //$("#txtNNuIdParadaMaquina").val(data.iSecParadaMaquina);
                //$('#txtNNuIdParadaMaquina2').val(0);
                $("#txtNNuIdParadaMaquina").val(0);
                $("#txtFechaIni").val("");
                $("#txtHoraIniPr").val("");

                var date = new Date();
                date.setDate(date.getDate());
                $("#txtFechaIni").val(moment(date).format('YYYY-MM-DD'));

                //$("#txtFechaIni").prop("disabled", false);
                //$("#txtHoraIniPr").prop("disabled", false);
                $("#txtComentarios").val(data.detParadaMaquina.CTxObservaciones); 

                //console.log(data.DetOFs);

            }

        });

    });


    $('#tblDetOF').on('click', 'button', function ()
    {
       
        var temp = $('#tblDetOF').DataTable().row($(this).parents('tr')).data();
        $('#txtSelectCabMotivoParada, #txtCabMotivoParada').select2('data', null);
        $('#txtSelectDetMotivoParada, #txtDetMotivoParada').select2('data', null);
        document.getElementById('txtCabMotivoParada').value = "";
        document.getElementById('txtDetMotivoParada').value = "";
        $("#txtFechaIni").val("");
        $("#txtHoraIniPr").val("");        
        $("#txtFechaFin").val("");
        $("#txtHoraFinPr").val("");        

        $.ajax({
            type: "GET",
            url: "/Produccion/GetDetParadaMaquina",
            dataType: "json",
            data: { NNuIdOF: temp.NNuIdOF },
            success: function (data) {
                
                loadDetalleParadasMaquina(data.detParadaMaquina);

                //$("#txtNNuIdOF").val(temp.NNuIdOF);
                //$("#txtNNuIdParadaMaquina").val(data.iSecParadaMaquina);
                //$('#txtNNuIdParadaMaquina2').val(0);
                $("#txtNNuIdParadaMaquina").val(0);
                $("#txtFechaIni").val("");
                $("#txtHoraIniPr").val("");

                var date = new Date();
                date.setDate(date.getDate());
                $("#txtFechaIni").val(moment(date).format('YYYY-MM-DD'));

                $("#txtFechaIni").prop("disabled", false);
                $("#txtHoraIniPr").prop("disabled", false);
                $("#txtComentarios").val(data.detParadaMaquina.CTxObservaciones); 

                //$("#txtFechaFin").val("");
                //$("#txtHoraFinPr").val("");

                //$("#txtFechaFin").prop("disabled", true);
                //$("#txtHoraFinPr").prop("disabled", true);


            }
        });


    });

    $('#tblDetParadaMaquia').on('click', '.btnEdit', function () {
        
        var temp = $('#tblDetParadaMaquia').DataTable().row($(this).parents('tr')).data();
        NNuIdOF = temp.NNuIdOF;
        var CCiMaquina = $("#txtSelectMaquina").val();

            $.ajax({

                type: "GET",
                url: "/Produccion/ConsultaDetParadaMaquina",
                dataType: "json",
                data: {
                    NNuIdOF: temp.NNuIdOF,
                    NNuIdParadaMaquina: temp.NNuIdParadaMaquina,
                    CCiMaquina: CCiMaquina
                },
                success: function (data) {

                    $.each(data.DetParadaMaquina, function (index, value) {

                        //$("#txtNNuIdOF").val(value.NNuIdOF);
                        $('#txtNNuIdParadaMaquina').val(value.NNuIdParadaMaquina);
                        $('#txtNNuIdParadaMaquina2').val(value.NNuIdParadaMaquina);


                        $('#txtSelectCabMotivoParada').select2('data', {
                            id: value.CTpMotivoParada
                            , text: value.CDsMotivoParada
                        });

                        $("#txtCabMotivoParada").val(value.CTpMotivoParada);

                        $("#txtCCiMotivoParada").val(value.CTpMotivoParada);
                        $("#txtCDsMotivoParada").val(value.CDsMotivoParada);

                        $('#txtSelectDetMotivoParada').select2('data', {
                            id: value.CTpCausaParada
                            , text: value.CDsCausaParada
                        });

                        $("#txtDetMotivoParada").val(value.CTpCausaParada);

                        if (value.DocNum === null || value.DocNum === "") {
                            $("#txtSelectOFArt").select2("val", "");
                        } else {
                            $('#txtSelectOFArt').select2('data', {
                                id: value.NNuIdOF
                                , text: value.DocNum + '|' + value.ItemCode + '-' + value.ItemName
                            });
                        }

                        if (value.NNuIdMaquinista === null || value.NNuIdMaquinista === "" || value.NNuIdMaquinista === 0) {
                            $("#txtSelectOperador").select2("val", "");
                        } else {
                            $('#txtSelectOperador').select2('data', {
                                id: value.NNuIdMaquinista
                                , text: value.NNuIdMaquinista + '|' + value.CDsMaquinista
                            });
                        }
                        
                        if (value.NNuIdAyudante === null || value.NNuIdAyudante === "" || value.NNuIdAyudante === 0) {
                            $("#txtSelectAyudante").select2("val", "");
                        } else {
                            $('#txtSelectAyudante').select2('data', {
                                id: value.NNuIdAyudante
                                , text: value.NNuIdAyudante + '|' + value.CDsAyudante
                            });
                        }

                        if (value.CCiDetModeloTurno === "") {
                            $("#txtSelectTurno").select2("val", "");
                        } else {
                            $('#txtSelectTurno').select2('data', {
                                id: value.CCiDetModeloTurno
                                , text: value.CTxDetalleTurno
                            });
                        }

                        $("#txtModTurno").val(value.CCiDetModeloTurno);

                        $('#txtSelectAyudante').select2('enable');

                        var fechaIni = moment(value.DFxInicio).format('YYYY-MM-DD');
                        document.getElementById('txtFechaIni').value = fechaIni;

                        var horaIni = moment(value.DFxInicio).format('HH:mm');
                        document.getElementById('txtHoraIniPr').value = horaIni;

                        var fechaFin = moment(value.DFxFin).format('YYYY-MM-DD');
                        document.getElementById('txtFechaFin').value = fechaFin;

                        var horaFin = moment(value.DFxFin).format('HH:mm');
                        document.getElementById('txtHoraFinPr').value = horaFin;

                        $("#txtComentarios").val(value.CTxObservaciones);

                    });
                }
            });

    });

    $('#tblDetParadaMaquia').on('click', '.btnAnular', function () {
        var temp = $('#tblDetParadaMaquia').DataTable().row($(this).parents('tr')).data();
        var previousWindowKeyDown = window.onkeydown;
        var myJsonData = { NNuIdParadaMaquina: parseInt(temp.NNuIdParadaMaquina) };

        $(this).parents('tr').addClass('selected');
        if (temp.CCeParadaMaquina != "N") {

            swal({
                title: "Parada de Máquina",
                text: "¿Está seguro que desea anular la Parada de Máquina con Id: " + temp.NNuIdParadaMaquina + "?",
                type: "info",
                showCancelButton: true,
                closeOnConfirm: false,
                showLoaderOnConfirm: true
            }, function (isConfirm) {
                window.onkeydown = previousWindowKeyDown;

                if (isConfirm) {

                    $.ajax({
                        url: "/Produccion/AnulaRegParadaMaquina",
                        type: "POST",
                        data: JSON.stringify(myJsonData),
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (data) {
                            if (data.bResultado) {
                                swal("Saved", data.Message, "success");

                                loadDetalleParadasMaquina(data.Paradas);
                                $("#btnNuevo").click();
                                $("#txtNNuIdParadaMaquina").val(data.idCorte);
                                $('#txtNNuIdParadaMaquina2').val(0);

                                $("#txtFechaIni").val("");
                                $("#txtHoraIniPr").val("");
                                $("#txtFechaIni").prop("disabled", false);
                                $("#txtHoraIniPr").prop("disabled", false);
                                $("#txtComentarios").val("");

                            }
                        }
                    });
                }


            });

        }
       
    });

    $('#tblDetParadaMaquia').on('click', '.btnEnviarMensaje', function () {
        
        var temp = $('#tblDetParadaMaquia').DataTable().row($(this).parents('tr')).data();
        
        var model = {
            NNuIdParadaMaquina: temp.NNuIdParadaMaquina,
            NNuIdOF: temp.NNuIdOF
        };

        swal({
            title: "Parada de Máquina",
            text: "¿Está seguro que desea enviar esta registro al grupo?",
            type: "info",
            showCancelButton: true,
            closeOnConfirm: false,
            showLoaderOnConfirm: true
        }, function (isConfirm) {
            if (isConfirm) {
                $.ajax({
                    type: "POST",
                    url: "/Produccion/EnviarMensajeTelegram",
                    data: model,
                    //contentType: "application/json; charset=utf-8",
                    //dataType: "json",
                    success: function (data) {

                        if (data.bResultado === false) {
                            swal("error", data.Message, "error");
                            return;
                        }
                        swal("Exito", data.Message, "success");
                    },
                    error: function (xhr) {
                        swal("error", xhr.statusText, "error");
                    }
                });
            }

        });

    });

    $('#btnGenerar').on('click', function () {
       
        var objDetParadaMaquina = {};

        var txtCabMotivoParada = $("#txtCabMotivoParada").val();
        var txtDetMotivoParada = $("#txtDetMotivoParada").val();
        var txtSelectOFArt = $("#txtSelectOFArt").val();
        var maquinista = $("#txtSelectOperador").val();
        var ayudante = $("#txtSelectAyudante").val();
        var maquina = $("#txtSelectMaquina").val();
        var turno = $("#txtSelectTurno").val();

        if (maquinista !== "") {
            let maquinistaText = $("#txtSelectOperador").select2('data').text;
            let NombreMaquinista = maquinistaText.split('|');
            CDsMaquinista = NombreMaquinista[NombreMaquinista.length - 1];
        }

        if (ayudante !== "") {
            let ayudanteText = $("#txtSelectAyudante").select2('data').text;
            let NombreAyudante = ayudanteText.split('|');
            CDsAyudante = NombreAyudante[NombreAyudante.length - 1];
        } else {
            CDsAyudante = "";
        }
        
        objDetParadaMaquina.NNuIdParadaMaquina = $("#txtNNuIdParadaMaquina").val(); 
        objDetParadaMaquina.NNuIdOF = txtSelectOFArt;//NNuIdOFDet;
        
        var fechainiproduccion = new Date(jQuery('#txtFechaIni').val() + ' ' + jQuery('#txtHoraIniPr').val());
        objDetParadaMaquina.DFxInicio = fechainiproduccion;

        var fechaFinproduccion = new Date(jQuery('#txtFechaFin').val() + ' ' + jQuery('#txtHoraFinPr').val());
        objDetParadaMaquina.DFxFin = fechaFinproduccion;

        objDetParadaMaquina.CTpMotivoParada = $("#txtCCiMotivoParada").val();//txtCabMotivoParada;
        objDetParadaMaquina.CTpCausaParada = txtDetMotivoParada;
        objDetParadaMaquina.CTxObservaciones = $("#txtComentarios").val(); 
        objDetParadaMaquina.CCeParadaMaquina = 'I';
        objDetParadaMaquina.CCeAprobacion = 'P';
        objDetParadaMaquina.NNuIdMaquinista = maquinista;
        objDetParadaMaquina.CDsMaquinista = CDsMaquinista;
        objDetParadaMaquina.NNuIdAyudante = ayudante;
        objDetParadaMaquina.CDsAyudante = CDsAyudante;
        objDetParadaMaquina.CCiMaquina = maquina;
        objDetParadaMaquina.CCiModeloTurno = CCiModTurno;
        objDetParadaMaquina.CCiDetModeloTurno = CCiDetModturno;

        if (maquina === "") {
            swal({
                type: "error",
                title: 'Cancelled',
                text: "Debe seleccionar una Máquina",
                showConfirmButton: true
            });

            return;
        }

        if (turno === "") {
            swal({
                type: "error",
                title: 'Cancelled',
                text: "Debe seleccionar un Turno!!!",
                showConfirmButton: true
            });

            return;
        }

        if (txtDetMotivoParada == "") {
            swal({
                type: "error",
                title: 'Cancelled',
                text: "Causa Parada Máquina en blanco!",
                showConfirmButton: true
            });

            return;
        }

        if (maquinista === "") {
            swal({
                type: "error",
                title: 'Cancelled',
                text: "Debe seleccionar un Maquinista",
                showConfirmButton: true
            });

            return;
        }

        if ($("#txtHoraIniPr").val() === '') {
            swal({
                type: "error",
                title: 'Cancelled',
                text: "Hora de Fecha Inicio Incorrecta!!!",
                showConfirmButton: true
            });

            return;
        }

        var date = moment(objDetParadaMaquina.DFxInicio);

        if (!date.isValid()) {
            swal({
                type: "error",
                title: 'Cancelled',
                text: "Fecha Incorrecta!!!",
                showConfirmButton: true
            });

            return;
        }

        var dateFin = moment(objDetParadaMaquina.DFxFin);

        if (dateFin.isValid()) {
            if ($("#txtHoraFinPr").val() === '') {
                swal({
                    type: "error",
                    title: 'Cancelled',
                    text: "Hora de Fecha Fin Incorrecta!!!",
                    showConfirmButton: true
                });
                return;
            }

        }
        
        if (date.isValid() && dateFin.isValid()) {
            if (objDetParadaMaquina.DFxInicio > objDetParadaMaquina.DFxFin) {
                swal({
                    type: "error",
                    title: 'Cancelled',
                    text: "Fecha de Inicio de Proceso es Mayor a la Fecha de Fin de Proceso!!!",
                    showConfirmButton: true
                });

                return;
            }
        }

        if (objDetParadaMaquina.DFxInicio > objDetParadaMaquina.DFxFin) {
            if ($("#txtHoraIniPr").val() > $("#txtHoraFinPr").val()) {
                swal({
                    type: "error",
                    title: 'Cancelled',
                    text: "Hora de Inicio de Proceso es Mayor a la Fecha de Fin de Proceso!!!",
                    showConfirmButton: true
                });

                return;
            }
        }

        if (!dateFin.isValid()) {
            objDetParadaMaquina.DFxFin = "";
        }

        var myJsonData = {
            detParadas: objDetParadaMaquina,
        };

        var previousWindowKeyDown = window.onkeydown;
        var text = "¿Desea grabar la parada de máquina?";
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
                    url: "/Produccion/GeneraParadaMaquina",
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
                            var myUrl = '/Produccion/RegParadaMaquina'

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

    

    function loadDetalleParadasMaquina(detof)
    {
        $('#tblDetParadaMaquia').DataTable().destroy();

        $('#tblDetParadaMaquia').DataTable({
            "order": [[0, "desc"]],
            "lengthMenu": [[5, 10, 25, 50, -1], [5, 10, 25, 50, "Todos"]],
            orderable: false,
            retrieve: true,
            searching: true,
            fixedColumns: true,
            paging: true,
            "data": detof,
            "columns": [
                { "data": "NNuIdParadaMaquina", "className": 'NNuIdReciboCorte', "title": "Id Parada Maquina" },
                { "data": "NNuIdOF", "className": 'NNuIdReciboCorte', "title": "Id POF" },
                { "data": "DocNum", "className": 'NNuIdReciboCorte', "title": "DocNum" },
                {
                    "className": 'CDsMotivoParada', "title": "Motivo Parada",
                    "render": function (data, type, row) {
                        var sCadMotivoParada = row.CTpMotivoParada + '|' + row.CDsMotivoParada;
                        return sCadMotivoParada;
                    }
                },

                {
                    "className": 'CDsDetMotivoParada', "title": "Causa Parada",
                      "render": function (data, type, row) {
                          var sCadMotivoParada = row.CTpCausaParada + '|' + row.CDsDetMotivoParada;
                          return sCadMotivoParada;
                    }
                },
                {
                    "title": "F. Inicio", "render": function (data, type, row)
                    {
                        var sCad = "No Registrada";
                        if (row.DFxInicio != null) {
                            sCad = moment(row.DFxInicio).format('YYYY-MM-DD') + ' ' + moment(row.DFxInicio).format('HH:mm'); ;
                        }
                        return sCad
                    }
                },
                {
                    "title": "F. Fin ", "render": function (data, type, row) {
                        // moment(value.DFxFin).format('HH:mm'); 
                        var sCad = "No Registrada";

                        if (row.DFxFin != null)
                        {
                            sCad = moment(row.DFxFin).format('YYYY-MM-DD') + ' ' + moment(row.DFxFin).format('HH:mm');;

                        }
                        return sCad
                    }
                },

                {
                    "title": "Estado Parada", "render": function (data, type, row) {
                        var sCad = 'Aprobación: ' + row.CDsEstadoAprobacion; 
                        return sCad;
                    }
                },

                {
                    "data": "btnEdit", "className": 'btnEdit', "title": "", "width": "5%"
                    , "render": function (data, type, row) {
                        var sButton = '<button type="button" class="btn btn-info"><i class="fa fas fa-edit" aria - hidden="true" ></i ></button>';
                        
                        //if (row.CCeParadaMaquina == 'T')
                        //{
                        //    sButton = '<i class="fa fas fa-edit" aria - hidden="true" ></i >';
                        //}
                        //if (row.CCeParadaMaquina == "N") { sButton = ''; }

                        return sButton;
                    }
                },
                {
                    "data": "btnAnular", "className": 'btnAnular', "title": "", "width": "5%"
                    , "render": function (data, type, row) {
                        var sButton = '<button type="button" class="btn btn-danger"><i class="fa fas fa-remove" aria - hidden="true" ></i ></button>' ;



                        if (row.CCeParadaMaquina == "N") { sButton = ''; }

                        return sButton;
                    }
                },
                {
                    "data": "", "className": 'btnEnviarMensaje', "title": "", "width": "5%"
                    , "render": function (data, type, row) {
                        var sButton = `<button type="button" class="btn btn-info btnApruebaSobreTiempo" data-toggle="tooltip" data-placement="top" title="Enviar Mensaje a Grupo">`;
                        sButton = sButton + '<i class="glyphicon glyphicon-send" aria - hidden="true" ></i></button>';
                        return sButton;
                    }
                },

            ]
        });

    }

})

function count_it() {
    var el_t = document.getElementById('txtComentarios');
    var length = el_t.getAttribute("maxlength");
    var el_c = document.getElementById('count');
    el_c.innerHTML = length;

    el_t.onkeyup = function () {
        document.getElementById('count').innerHTML = (length - this.value.length);
    };
}