// var table = $('#tblPrDetMotivoParada').DataTable({});


$(document).ready(function () {
    var iRow;
    var rowIndexSelected;
    var data
    var date = new Date();
    var startDate = new Date();
    var endDate = new Date();
    var idSecActividades = 1;

    var TipoRegistro = "NING";

    toastr.options = {
        "closeButton": false,
        "debug": false,
        "newestOnTop": false,
        "positionClass": "toast-top-right",
        "preventDuplicates": false,
        "onclick": null,
        "showDuration": "300",
        "hideDuration": "1000",
        "timeOut": "5000",
        "extendedTimeOut": "1000",
        "showEasing": "swing",
        "hideEasing": "linear",
        "showMethod": "fadeIn",
        "hideMethod": "fadeOut"
    };

    table = $("#tblDetAsignaciones").DataTable({});

  
    //Detalle
    $('input[name="daterange"]').daterangepicker({
        "startDate": moment().startOf('isoWeek'),
        "endDate": new Date(date.getFullYear(), date.getMonth(), date.getDate() - date.getDay() + 7),
        locale: { format: 'DD/MM/YYYY' }
    });

    document.getElementById('txtFechaInicio').value = startDate;
    document.getElementById('txtFechaFin').value = endDate;

    
    $("#txtSelectIdActividades").on("select2-selecting", function (e) {
        document.getElementById('txtIdActivdades').value = e.val;
    });
    $('#txtSelectIdActividades').on("change", function (e) {
        if (e.val == "") {
            $("#txtSelectIdActividades ").select2("val", "");
            document.getElementById('txtIdActivdades').value = null;
        }

    });


    $("#txtSelectMaquinaDet").on("select2-selecting", function (e) {
        document.getElementById('txtMaquinaDet').value = e.val;
        
        TipoRegistro = "MAQ"; console.log("Valor TipoRegistro:" + TipoRegistro);
    });

    $('#txtSelectMaquinaDet').on("change", function (e) {

        $('#txtSelectActividades').select2('enable', false);

        if (e.val == "") {
            $('#txtSelectActividades').select2('enable', true);

            $("#txtSelectMaquinaDet ").select2("val", "");
            document.getElementById('txtMaquinaDet').value = null;

            TipoRegistro = "NING"; console.log("Valor TipoRegistro:" + TipoRegistro);
        }

    });

    $("#txtSelectActividades").on("select2-selecting", function (e) {
        document.getElementById('txtCCiActividades').value = e.val;
        TipoRegistro = "ACT"; console.log("Valor TipoRegistro:" + TipoRegistro);
    });
    $('#txtSelectActividades').on("change", function (e) {

        $('#txtSelectMaquinaDet').select2('enable', false);

        if (e.val == "") {
            $('#txtSelectMaquinaDet').select2('enable', true);

            $("#txtSelectActividades ").select2("val", "");
            document.getElementById('txtCCiActividades').value = null;
            TipoRegistro = "NING"; console.log("Valor TipoRegistro:" + TipoRegistro);
        }
    });

    $("#txtSelectMaquinista").on("select2-selecting", function (e)
    { document.getElementById('txtMaquinista').value = e.val; });   
    $('#txtSelectMaquinista').on("change", function (e) {
        if (e.val == "") {
            $("#txtSelectMaquinista").select2("val", "");
            document.getElementById('txtMaquinista').value = null;
        }
    });

    $("#txtSelectAyudante").on("select2-selecting", function (e)
    {
        document.getElementById('txtAyudante').value = e.val;
    });

    $('#txtSelectAyudante').on("change", function (e) {
        if (e.val == "") {
            $("#txtSelectAyudante").select2("val", "");
            document.getElementById('txtAyudante').value = null;
        }
    });


    $("#txtSelectModTurno").on("select2-selecting", function (e) {
        document.getElementById('txtModTurno').value = e.val;
    });
    $('#txtSelectModTurno').on("change", function (e) {
        if (e.val == "") {

            $("#txtSelectTurno").select2("val", "");
            document.getElementById('txtTurno').value = null;

            document.getElementById('txtModTurno').value = null;
        }
    });

    $("#txtSelectTurno").on("select2-selecting", function (e) { document.getElementById('txtTurno').value = e.val; });
    $('#txtSelectTurno').on("change", function (e) {
        if (e.val == "") {
            $("#txtSelectTurno").select2("val", "");
            document.getElementById('txtTurno').value = null;
        }
    });

    $("#txtSelectIdOF").on("select2-selecting", function (e)
    { document.getElementById('txtDocNum').value = e.val; });
    $('#txtSelectIdOF').on("change", function (e) {
        if (e.val == "") {
            $("#txtSelectIdOF").select2("val", "");
            document.getElementById('txtDocNum').value = null;
        }
    });

    //consultas a controlador

    $('#txtSelectIdActividades').select2({
        width: '100%',
        allowClear: true,
        // minimumInputLength: 3,
        placeholder: "Seleccione Id de Actividades",

        ajax: {
            url: '/Produccion/GetCabActividades',
            dataType: 'json',

            data: function (term, page) {
                return {
                    id: term, // search term
                };
            },
            results: function (data, page) { // parse the results into the format expected by Select2.
                // since we are using custom formatting functions we do not need to alter the remote JSON data
                return { results: data.items };
            },
            cache: true
        },
        formatNoMatches: function () {
            return "No Results Found";
        },
        dropdownCssClass: "bigdrop", // apply css that makes the dropdown taller
        escapeMarkup: function (m) { return m; } // we do not want to escape markup since we are displaying html in results
    });

    $('#txtSelectMaquina').select2({
        width: '100%',
        allowClear: true,
        // minimumInputLength: 3,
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
                // since we are using custom formatting functions we do not need to alter the remote JSON data
                return { results: data.items };
            },
            cache: true
        },
        dropdownCssClass: "bigdrop", // apply css that makes the dropdown taller
        escapeMarkup: function (m) { return m; } // we do not want to escape markup since we are displaying html in results
    });
    $('#txtSelectMaquinaDet').select2({
        width: '100%',
        allowClear: true,
        // minimumInputLength: 3,
        placeholder: "Seleccione Máquina (opcional)",

        ajax: {
            url: '/Produccion/GetMaquina',
            dataType: 'json',

            data: function (term, page) {
                return {
                    q: term, // search term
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

    $('#txtSelectMaquinista').select2({
        width: '100%',
        allowClear: true,
        // minimumInputLength: 3,
        placeholder: "Seleccione Maquinista",

        ajax: {
            url: '/Produccion/GetMaquinistas',
            dataType: 'json',

            data: function (term, page) {
                return {
                    q: term
                    , oper: null // search term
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

    $('#txtSelectAyudante').select2({
        width: '100%',
        allowClear: true,
        // minimumInputLength: 3,
        placeholder: "Seleccione Ayudante",

        ajax: {
            url: '/Produccion/GetMaquinistas',
            dataType: 'json',

            data: function (term, page) {
                return {
                    q: term
                    , oper: $('#txtSelectMaquinista').val() // search term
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

    $('#txtSelectActividades').select2({
        width: '100%',
        allowClear: true,
        // minimumInputLength: 3,
        placeholder: "Seleccione Actividad",

        ajax: {
            url: '/Produccion/GetActividadesProduccion',
            dataType: 'json',

            data: function (term, page) {
                return {
                    CCiBusqueda: term, // search term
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
    $('#txtSelectModTurno').select2({
        width: '100%', allowClear: true,
        placeholder: "Seleccione Modelo Turno",
        ajax: {
            url: '/Produccion/GetModelosTurnos',
            dataType: 'json',

            data: function (term, page) {
                
                return {
                    q: term, // search term
                };
            },
            results: function (data, page) { // parse the results into the format expected by Select2.
                // since we are using custom formatting functions we do not need to alter the remote JSON data
                return { results: data.items };
            },
        },
        dropdownCssClass: "bigdrop", // apply css that makes the dropdown taller
        escapeMarkup: function (m) { return m; } // we do not want to escape markup since we are displaying html in results
    });
    $('#txtSelectTurno').select2({
        width: '100%', allowClear: true,
        placeholder: "Seleccione Turno",
        ajax: {
            url: '/Produccion/GetTurnos',
            dataType: 'json',

            data: function (term, page) {
                var CCiModeloTurno = document.getElementById("txtModTurno").value;
                
                if (CCiModeloTurno == "") {
                    
                    toastr.options.progressBar = true;
                    toastr.error("Debe de seleccionar el modelo de turno", 'Plapasa - Prometeo');

                    return;
                }
                return {
                    CCiModTurno : CCiModeloTurno,
                    CDsDetModeloTurno: term, // search term
                };
            },
            results: function (data, page) { // parse the results into the format expected by Select2.
                // since we are using custom formatting functions we do not need to alter the remote JSON data
                return { results: data.items };
            },
        },
        dropdownCssClass: "bigdrop", // apply css that makes the dropdown taller
        escapeMarkup: function (m) { return m; } // we do not want to escape markup since we are displaying html in results
    });
    $('#txtSelectIdOF').select2({
        width: '100%', allowClear: true,
        placeholder: "Seleccione OF SAP (Opcional)",
        ajax: {
            url: '/Produccion/GetOF',
            dataType: 'json',
            data: function (term, page) {
                return {
                    CDsArticulo: term,
                };
            },
            results: function (data, page) { // parse the results into the format expected by Select2.
                // since we are using custom formatting functions we do not need to alter the remote JSON data
                return { results: data.items };
            },
        },
        dropdownCssClass: "bigdrop", // apply css that makes the dropdown taller
        escapeMarkup: function (m) { return m; } // we do not want to escape markup since we are displaying html in results
    });

 
    $('#txtDFxRangeFilter').on('apply.daterangepicker', function (ev, picker)
    {
       
        startDate = $('#txtDFxRangeFilter').data('daterangepicker').startDate.format("DD/MM/YYYY");
        endDate = $('#txtDFxRangeFilter').data('daterangepicker').endDate.format("DD/MM/YYYY");

        document.getElementById('txtFechaInicio').value = startDate;
        document.getElementById('txtFechaFin').value = endDate;

    });
    $('#txtDFxRangeFilter').on('cancel.daterangepicker', function (ev, picker) {
        document.getElementById('txtFechaInicio').value = null;
        document.getElementById('txtFechaFin').value = null;

        $("#txtDFxRangeFilter").datepicker('setDate', '');

    });

    $('#btnAgregaActvidad').on('click', function () {

        $('#txtSelectMaquinaDet').select2("enable", false);
        $('#txtSelectActividades').select2("enable", false);
        $('#txtSelectModTurno').select2("enable", false);
        $('#txtSelectTurno').select2("enable", false);
        
        var counter = table.rows().count();
        counter = counter + 1;

        var txtMaquinaDet = document.getElementById('txtMaquinaDet').value;
        var txtCCiActividades = document.getElementById('txtCCiActividades').value;
        var txtModTurno = document.getElementById('txtModTurno').value;
        var txtTurno = document.getElementById('txtTurno').value;
        var txtMaquinista = document.getElementById('txtMaquinista').value;
        var txtAyudante = document.getElementById('txtAyudante').value;
        var txtDocNum = document.getElementById('txtDocNum').value;
        var txtCDsObservacion = document.getElementById('txtCDsObservacion2').value;
        var strMsgError = "";
        var boolError = false;


        if (txtDocNum == "") { txtDocNum = 0; }

        switch (TipoRegistro) {
            case "MAQ":
                if (txtMaquinaDet == "") {
                    strMsgError = "Debe de elegir una Máquina";
                    boolError = true;
                }
                break;
            case "ACT":
                //Si la máquina esta vacia, deberá de registrar una actividad
                if (txtCCiActividades == "") {
                    if (txtMaquinaDet == "") {
                        strMsgError = "Debe de Elegir una Actividad"
                        //toastr.error(strMsgError, 'Plapasa - Prometeo');
                        boolError = true;
                        return;
                    }
                }
                break;
            case "NING":
                strMsgError = "Debe de Elegir una Máquina / Actividad"
                boolError = true;
                break;
        }
        if (boolError) {
            toastr.error(strMsgError, 'Plapasa - Prometeo');
            return;
        }
        
        // Si el modelo de turno o turno se encuentrab vacios
        if (txtModTurno == "" || txtTurno == "") {
            strMsgError = "Debe de elegir el Modelo de Turno / Turno";
            toastr.error(strMsgError, 'Plapasa - Prometeo');
            return;
        }

        if (txtMaquinista == "") {
            strMsgError = "Debe de seleccionar un Maquinista";
            toastr.error(strMsgError, 'Plapasa - Prometeo');
            return;
        }

        if (boolError) {
            //presentarToast(strMsgError);
            toastr.error(strMsgError, 'Plapasa - Prometeo');
            return;
        }

        var IdContratoMaquinista = $('#txtSelectMaquinista').select2('data').text.split("|")[0]
        var CCiDocumentoMaquinista = $('#txtSelectMaquinista').select2('data').text.split("|")[1]
        var CDsMaquinista = $('#txtSelectMaquinista').select2('data').text.split("|")[2]

        var IdContratoAyudante = "";
        var CCiDocumentoAyudante = ""; 
        var CDsAyudante = "";

        if ($('#txtSelectAyudante').select2('data') != null) {
            IdContratoAyudante = $('#txtSelectAyudante').select2('data').text.split("|")[0]
            CCiDocumentoAyudante = $('#txtSelectAyudante').select2('data').text.split("|")[1]
            CDsAyudante = $('#txtSelectAyudante').select2('data').text.split("|")[2]
        }

        

        var MaqActividad = "";
        
        var txtFechaInicio = $('#txtDFxRangeFilter').data('daterangepicker').startDate.format("DD/MM/YYYY");
        var txtFechaFin = $('#txtDFxRangeFilter').data('daterangepicker').endDate.format("DD/MM/YYYY");


        MaqActividad = txtCCiActividades == "" ? txtMaquinaDet : txtCCiActividades;
        

        var table1 = $('#tblDetAsignaciones').DataTable();
        var ff = table1.rows().data().toArray();

        if (IdContratoAyudante == "") { IdContratoAyudante = 0;}
        if (CCiDocumentoAyudante == "") { CCiDocumentoAyudante = ""; }
        if (CDsAyudante == "") { CDsAyudante = ""; }


        table1.row.add([
           
            TipoRegistro,
            MaqActividad,
            IdContratoMaquinista,
            CCiDocumentoMaquinista,
            CDsMaquinista,

            IdContratoAyudante,
            CCiDocumentoAyudante,
            CDsAyudante,

            txtFechaInicio,
            txtFechaFin,
            txtModTurno + "/" + txtTurno,
            txtDocNum,
            txtCDsObservacion, 
            '<button type="button"  class="btn btn-danger btn-sm btnDeleteRow"><i class="fa fas fa-trash" aria - hidden="true" ></i ></button>'

        ]).draw(false);


        table1


        $('#txtSelectMaquinista').select2('data', null);
        $('#txtSelectMaquinista').select2("enable", true);

        $('#txtSelectAyudante').select2('data', null);
        $('#txtSelectAyudante').select2("enable", true);

        $('#txtSelectIdOF').select2('data', null);
        $('#txtSelectIdOF').select2("enable", true);

     
        document.getElementById('txtMaquinista').value = "";
        document.getElementById('txtAyudante').value = "";
        document.getElementById('txtDocNum').value = "";
    });

    $('#btnRegistro , #btnRegistro2').on('click', function () {

        /* Genero nuevamete la secuencia en caso de que hayan realizado registro
         en otra ubicacion
         */
        recuperaSecuencia(0);

        var NNuIdActProduccion = document.getElementById("txtIdActivdades").value;

        var TblPrCabRegActProduccion = {};
        var txtFechaInicio = $('#txtDFxRangeFilter').data('daterangepicker').startDate.format("YYYY-MM-DD");
        var txtFechaFin = $('#txtDFxRangeFilter').data('daterangepicker').endDate.format("YYYY-MM-DD");
        
        var data = new Array();
        var tblRegActividades = $('#tblDetAsignaciones').DataTable();
        var tblRegActArray = tblRegActividades.rows().data().toArray();
        var iCont = 1;

        var txtCDsObservacion = document.getElementById('txtCDsObservacion').value;
        if (txtCDsObservacion == null) { txtCDsObservacion = ""; }

        var CCiMaquina =  document.getElementById('txtMaquinaDet').value;
       
        TblPrCabRegActProduccion.NNuIdActProduccion = NNuIdActProduccion;

        
        if (CCiMaquina != "") {
            TblPrCabRegActProduccion.CTpRegistro = "MAQ"
            TblPrCabRegActProduccion.CCiMaquina  = document.getElementById('txtMaquinaDet').value;
        }
        else {
            TblPrCabRegActProduccion.CTpRegistro = "ACT"
            TblPrCabRegActProduccion.CCiActividad = document.getElementById('txtCCiActividades').value;
        }

        TblPrCabRegActProduccion.DFxInicio = moment(txtFechaInicio);
        TblPrCabRegActProduccion.DFxFin = moment(txtFechaFin);
        TblPrCabRegActProduccion.CCiModTurno = document.getElementById('txtModTurno').value;
        TblPrCabRegActProduccion.CCiTurno = document.getElementById('txtTurno').value;
        TblPrCabRegActProduccion.CTxObservacion = txtCDsObservacion;
        TblPrCabRegActProduccion.CCeActproduccion = "A";
        
       
        //Datos del detalle
        $.each(tblRegActArray, function (index, value) {

            var RegActividades =  {};
            RegActividades.NNuIdActProduccion = NNuIdActProduccion;
            RegActividades.NNuSecuencia = iCont;
            RegActividades.NNuIdMaquinista = value[2]; // NNuIdContrato
            RegActividades.CCiDocumentoMaq = value[3]; // CCiDocumento
            RegActividades.CDsMaquinista = value[4]; // CDsEmpleado

            RegActividades.NNuIdAyudante = value[5]; // NNuIdContrato
            RegActividades.CCiDocumentoAyudante = value[6]; // CCiDocumento
            RegActividades.CDsAyudante = value[7]; // CDsEmpleado

            RegActividades.DocNum = value[11];
            RegActividades.CTxDetObservacion = value[12];
            
            RegActividades.CCeDetActproduccion = "A";

            iCont = iCont + 1;
            data.push(RegActividades);
        });
        
        var myJsonData = {
            cabe: TblPrCabRegActProduccion,
            deta: data
        };

        var text = "¿Desea grabar la actividades?";
        var type = "info";
        var urlReturn = '@Url.Action("RegActProduccion","Produccion")';
        var urlSave = '@Url.Action("GrabaActividades","Produccion")';
        swal({
            title: "Registro de Actividades Produccion ",
            text: text,
            type: type,
            showCancelButton: true,
            closeOnConfirm: false,
            showLoaderOnConfirm: true
        }, function (isConfirm) {
            
            if (isConfirm) {

                $.ajax({
                     url: "/Produccion/GrabaActividades",
                    //url: urlSave,
                    type: "POST",
                    data: JSON.stringify(myJsonData),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (data) {
                       
                        if (data.bResultado) {
                            swal("Saved", data.Message, "success");
                            // location.href = '@Url.Action("RegActProduccion", "Produccion")';
                            //Produccion/RegActProduccion
                            window.setTimeout(function () {
                                location.href = "/Produccion/RegActProduccion";
                            }, 1500);
                        }
                        else {
                            swal("Cancelled", data.Message, "error");
                        }
                    }
                });
            }
        });

        console.log("Detalle" + tblRegActArray + "; Cabecera: " + TblPrCabRegActProduccion);
    });

    $('#btnNuevo , #btnNuevo2').on('click', function () {

        recuperaSecuencia(0);
      
        var date = new Date();

        $('input[name="daterange"]').daterangepicker({
            "startDate": moment().startOf('isoWeek'),
            "endDate": new Date(date.getFullYear(), date.getMonth(), date.getDate() - date.getDay() + 7),
            locale: { format: 'DD/MM/YYYY' }
        });

        // $('#txtDFxRangeFilter').attr('disabled', 'disabled');
       
        $('#txtSelectIdActividades').select2('data', null);
        $('#txtSelectIdActividades').select2("enable", false);
        document.getElementById("txtIdActivdades").value = "";


        $('#txtSelectMaquinaDet').select2('data', null);
        $('#txtSelectMaquinaDet').select2("enable", true);
        document.getElementById("txtMaquinaDet").value = "";

        $('#txtSelectActividades').select2('data', null);
        $('#txtSelectActividades').select2("enable", true);


        $('#txtSelectModTurno').select2('data', null);
        $('#txtSelectModTurno').select2("enable", true);

        $('#txtSelectTurno').select2('data', null);
        $('#txtSelectTurno').select2("enable", true);

        $('#txtSelectMaquinista').select2('data', null);
        $('#txtSelectMaquinista').select2("enable", true);

        $('#txtSelectAyudante').select2('data', null);
        $('#txtSelectAyudante').select2("enable", true);


        $('#txtSelectIdOF').select2('data', null);
        $('#txtSelectIdOF').select2("enable", true);

        
        document.getElementById("txtCDsObservacion").disabled = false;
        document.getElementById("txtCDsObservacion2").disabled = false;

    });
   
    $("txtCDsObservacion2").keyup(function () {
        var characterCount = $(this).val().length,
            current = $('#current'),
            maximum = $('#maximum'),
            theCount = $('#the-count');

        current.text(characterCount);

        /*This isn't entirely necessary, just playin around*/
        if (characterCount < 70) {
            current.css('color', '#666');
        }
        if (characterCount > 70 && characterCount < 90) {
            current.css('color', '#6d5555');
        }
        if (characterCount > 90 && characterCount < 100) {
            current.css('color', '#793535');
        }
        if (characterCount > 100 && characterCount < 120) {
            current.css('color', '#841c1c');
        }
        if (characterCount > 120 && characterCount < 139) {
            current.css('color', '#8f0001');
        }

        if (characterCount >= 140) {
            maximum.css('color', '#8f0001');
            current.css('color', '#8f0001');
            theCount.css('font-weight', 'bold');
        } else {
            maximum.css('color', '#666');
            theCount.css('font-weight', 'normal');
        }
    });

    $("txtCDsObservacion").keyup(function () {
        var characterCount = $(this).val().length,
            current = $('#current'),
            maximum = $('#maximum'),
            theCount = $('#the-count');

        current.text(characterCount);

        /*This isn't entirely necessary, just playin around*/
        if (characterCount < 70) {
            current.css('color', '#666');
        }
        if (characterCount > 70 && characterCount < 90) {
            current.css('color', '#6d5555');
        }
        if (characterCount > 90 && characterCount < 100) {
            current.css('color', '#793535');
        }
        if (characterCount > 100 && characterCount < 120) {
            current.css('color', '#841c1c');
        }
        if (characterCount > 120 && characterCount < 139) {
            current.css('color', '#8f0001');
        }

        if (characterCount >= 140) {
            maximum.css('color', '#8f0001');
            current.css('color', '#8f0001');
            theCount.css('font-weight', 'bold');
        } else {
            maximum.css('color', '#666');
            theCount.css('font-weight', 'normal');
        }
    });

    table.on('click', '.btnDeleteRow', function () {
        var table = $('#tblDetAsignaciones').DataTable();
        data = table.row($(this).parents('tr')).data();

        var row = $(this).parents('tr');

        if ($(row).hasClass('child')) {
            table.row($(row).prev('tr')).remove().draw();
        } else {
            table.row($(this).parents('tr')).remove().draw();
        }

    });
    


    function recuperaSecuencia(idActivdades) {
        $(document).ready(function () {

            $.ajax({
                method: "GET",
                url: "/Produccion/RecuperaSecuenciaActividades/",
                data: {
                    NNuIdActProduccion: idActivdades
                }
            }).done(function (data) {
                var sec = parseInt(data.SecMax) + 1;

                $('#txtSelectIdActividades').select2('data', { id: sec, text: sec });
                document.getElementById('txtIdActivdades').value = sec;

            });

        });

    }


    function consultadatos(id)
    { 
        var table = $('#tblDetAsignaciones').DataTable();
        table.clear().draw();


        $.ajax({
            url: "/Produccion/GetDetalleActividades"
            , type: "GET"
            , dataType: "json",
            data: { id: id },
            success: function (data) {
                var date = new Date();
                date.setDate(date.getDate());

                document.getElementById('txtFechaFin').value = null;
                
               // table.fnDestroy();

                table = $('#tblDetAsignaciones').dataTable({
                    orderable: false,
                    rowReorder: true,
                    retrieve: true,
                    searching: true,
                    scrollY: true,
                    scrollX: true,
                    scrollCollapse: false,
                    fixedColumns: true,
                    paging: false,
                    select: { style: 'single' },
                    data: data.deta,
                    language: { "decimal": ".", "thousands": "," },
                    responsive: true,
                    "columns": [
                        {
                            "data": "NNuSecuencia",
                            "className": 'NNuSecuencia',
                            "title": "No"
                        },

                        {
                            "data": "NNuIdActProduccion",
                            "className": 'NNuIdActProduccion',
                            "title": "Id "
                        },
                        {
                            "data": "NNuIdContrato",
                            "className": 'NNuIdContrato',
                            "title": "Id Contrato"
                        },

                        {
                            "data": "CCiDocumento",
                            "className": 'CCiDocumento',
                            "title": "Cedula"
                        },
                        {
                            "data": "CDsEmpleado",
                            "className": 'CDsEmpleado',
                            "title": "Empleado"
                        },
                        {
                            "data": "CTxDetObservacion",
                            "className": 'CTxDetObservacion',
                            "title": "Observacion"
                        },
                        {
                            "data": "DocNum",
                            "className": 'DocNum',
                            "title": "DocNum"
                        }, {
                            "data": "CCeDetActProduccion",
                            "className": 'CCeDetActProduccion',
                            "title": "DocNum"
                        },


                    ]
                });
                
                //$("#reportrange").data('daterangepicker').setStartDate(startDate);
                //$("#reportrange").data('daterangepicker').setEndDate(endDate);




            }
        });



    }
    function presentarSwal(msg2) {
        swal({
            type: "error",
            title: 'Cancelled',
            text: msg2,
            showConfirmButton: true
        });
    }
    function GuardarRegistro()
    {
      

    }
    
})

