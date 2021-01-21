// var table = $('#tblPrDetMotivoParada').DataTable({});


$(document).ready(function () {
    let selectIniFin = false;

    const date = new Date();
    // Function which returns a minimum of two digits in case the value is less than 10
    const getTwoDigits = (value) => value < 10 ? `0${value}` : value;

    const formatDate = (date) => {
        const day = getTwoDigits(date.getDate());
        const month = getTwoDigits(date.getMonth() + 1); // add 1 since getMonth returns 0-11 for the months
        const year = date.getFullYear();

        return `${year}-${month}-${day}`;
    }
    const formatTime = (date) => {
        const hours = getTwoDigits(date.getHours());
        const mins = getTwoDigits(date.getMinutes());

        return `${hours}:${mins}`;
    }


    document.getElementById('txtFechaRegistro').value = formatDate(date);
    document.getElementById('txtHora').value = formatTime(date);

   
    let data2 = [
        {
            id: "ACT",
            text: 'Actividad'
        }
    ];


    let idSecActividades = 1;
    let TipoRegistro = "NING";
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
 

   // enableDisable(true);

    //Select de Tipo Registro
    $('#txtSelectTipoRegistro').select2({
        width: '100%',
        allowClear: true,
        placeholder: "Seleccione Tipo Registro",
        data: data2
    });


    $("#txtSelectTipoRegistro").on("select2-selecting", function (e) {
        document.getElementById('txtTipoRegistro').value = e.val;
    });
    $('#txtSelectTipoRegistro').on("change", function (e) {
        if (e.val == "") {
            $("#txtSelectTipoRegistro ").select2("val", "");
            document.getElementById('txtTipoRegistro').value = null;
        }
    });

    //Select de Tipo Registro
    $('#txtSelectArea').select2({
        width: '100%',
        allowClear: true,
        // minimumInputLength: 3,
        placeholder: "Seleccione Area",

        ajax: {
            url: '/Produccion/GetArea',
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
        formatNoMatches: function () {
            return "No Results Found";
        },
        dropdownCssClass: "bigdrop", // apply css that makes the dropdown taller
        escapeMarkup: function (m) { return m; } // we do not want to escape markup since we are displaying html in results
    })
    $("#txtSelectArea").on("select2-selecting", function (e) {
        document.getElementById('txtArea').value = e.val;




    });
    $('#txtSelectArea').on("change", function (e) {
        if (e.val == "") {
            $("#txtSelectArea ").select2("val", "");
            document.getElementById('txtArea').value = null;
        }
    });

    //Select de Actividades
    $('#txtSelectActividad').select2({
        width: '100%',
        allowClear: true,
        // minimumInputLength: 3,
        placeholder: "Seleccione Actividades",

        ajax: {
            url: '/Produccion/GetDepartamento',
            dataType: 'json',

            data: function (term, page) {
                return {
                    CCiArea: document.getElementById('txtArea').value,
                    CDsDpto: term, // search term 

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
    $("#txtSelectActividad").on("select2-selecting", function (e) {
        var split = e.val.split("-");

        document.getElementById('txtActividad').value = e.val;
    });
    $('#txtSelectActividad').on("change", function (e) {
        if (e.val == "") {
            $("#txtSelectActividad ").select2("val", "");
            document.getElementById('txtActividad').value = null;
        }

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
    $("#txtSelectMaquinista").on("select2-selecting", function (e)
    {
        let NNuIdMaquinista = e.val;
        var split = e.object.text.split("|");

        let IdContrato = split[0];
        let CCiDocumento = split[1];
        let CDsMaquinista = split[2];

        document.getElementById('txtMaquinista').value = NNuIdMaquinista;
        document.getElementById('txtCCiDocumento').value = CCiDocumento;
        document.getElementById('txtCDsMaquinista').value = CDsMaquinista;
        document.getElementById('txtIdContrato').value = IdContrato;
       
    });   
    $('#txtSelectMaquinista').on("change", function (e) {
        if (e.val == "") {
            $("#txtSelectMaquinista").select2("val", "");
            document.getElementById('txtMaquinista').value = null;
        }
    });


    $('#txtSelectActProdEmpl').select2({
        width: '100%',
        allowClear: true,
        // minimumInputLength: 3,
        placeholder: "Id Activdad | Empleado | F.Inicio | Hora Inicio - F. Fin | Hora Fin",

        ajax: {
            url: '/Produccion/GetRegActividad',
            dataType: 'json',

            data: function (term, page) {
                var idMaquinista = document.getElementById('txtMaquinista').value;
                var txtFecha = new Date(jQuery('#txtFechaRegistro').val() + ' ' + jQuery('#txtHora').val());

                if (idMaquinista == "") { idMaquinista = 0; }






                return {
                    NNuIdMaquinista: idMaquinista
                    , DFxRegistroAct: txtFecha.toISOString() // search term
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
    $("#txtSelectActProdEmpl").on("select2-selecting", function (e) {
        let NNuIdRegActProduccion = 0;
        let IdEmpleado = 0; 
        let CCiDocumentoEmpl = "";
        let CDsEmpleado = "";

        if (e.object.text.split("|")[1] == "NuevoRegistro") {
            NNuIdRegActProduccion = e.val;
            IdEmpleado = document.getElementById('txtIdContrato').value
            CCiDocumentoEmpl = document.getElementById('txtCCiDocumento').value
            CDsEmpleado = document.getElementById('txtCDsMaquinista').value
        }
        else {
            var split = e.object.text.split("|");
            let splitEmpleado = split[1].split("-");

            IdEmpleado = splitEmpleado[0];
            CCiDocumentoEmpl = splitEmpleado[1];
            CDsEmpleado = splitEmpleado[2];
            
            NNuIdRegActProduccion = split[0];

            let splitFecha = split[2].split("=");
            let DFxRegistrada = splitFecha[0];
            let HrxRegistrada = splitFecha[1];


            if (splitFecha[0] == "FF") {
                $("#btnInicio").prop("disabled", true);
                $("#btnFin").prop("disabled", false);
            }

            if (splitFecha[0] == "FI") {
                $("#btnInicio").prop("disabled", false);
                $("#btnFin").prop("disabled", true);
            }

            selectIniFin = true;

            document.getElementById('DFxRegistrada').value = DFxRegistrada;
            document.getElementById('HrxRegistrada').value = HrxRegistrada;
        }
        
        document.getElementById('NNuIdRegActProduccion').value = NNuIdRegActProduccion;
        document.getElementById('IdEmpleado').value = IdEmpleado;
        document.getElementById('txtCCiDocumentoEmpl').value = IdEmpleado;
        document.getElementById('txtCCiDocumentoEmpl').value = CCiDocumentoEmpl;
        document.getElementById('CDsEmpleado').value = CDsEmpleado;
        
      
    });
    $('#txtSelectActProdEmpl').on("change", function (e) {
        if (e.val == "") {
            $("#txtSelectActProdEmpl").select2("val", "");
            document.getElementById('txtSelectActProdEmpl').value = null;
        }
    });


    $('#btnRegistro , #btnRegistro2').on('click', function () {
        let TipoRegistro = "I";
        let NNuIdRegActProduccion = (document.getElementById("NNuIdRegActProduccion").value == "" ? 0 : document.getElementById("NNuIdRegActProduccion").value);
        let Area = (document.getElementById("txtArea").value == "" ? "" : document.getElementById("txtArea").value);
        let Actividad = (document.getElementById("txtActividad").value == "" ? "" : document.getElementById("txtActividad").value);
        let IdEmpleado = (document.getElementById("txtIdContrato").value == "" ? 0 : document.getElementById("txtIdContrato").value);
        let CCiEmpleado = (document.getElementById("txtCCiDocumento").value == "" ? "" : document.getElementById("txtCCiDocumento").value);
        let CDsEmpleado = (document.getElementById("txtCDsMaquinista").value == "" ? "" : document.getElementById("txtCDsMaquinista").value);
        let CTxObservcacion = (document.getElementById("txtCDsObservacion").value == "" ? "" : document.getElementById("txtCDsObservacion").value);

        let DFxRegistro = "";
        var btnInicio = document.getElementById("btnInicio");
        var btnFin = document.getElementById("btnFin");
        let CTxInicioFin = "";

        DFxRegistro = new Date(jQuery('#txtFechaRegistro').val() + ' ' + jQuery('#txtHora').val());
        

        if (selectIniFin == false) {
            swal("Cancelled", "Debe elejir una opción (Inicio/Fin)", "error");
            return;
        }

        if (NNuIdRegActProduccion == 0) {
            swal("Cancelled", "Debe de Selccionar un id de Actividad", "error");
            return;
        }

        
        var TblPrRegActProduccion = {};
        TblPrRegActProduccion.NNuIdRegActProduccion = NNuIdRegActProduccion;
        TblPrRegActProduccion.CTpRegistro = "ACT";
        TblPrRegActProduccion.CCiActividad = Actividad.trim();
        TblPrRegActProduccion.CCiArea = Area.trim();
        TblPrRegActProduccion.CCiDepartamento = "";
        TblPrRegActProduccion.NNuIdOF = 0;
        TblPrRegActProduccion.DocNum = 0;
        TblPrRegActProduccion.CCiMaquina = 0;
        TblPrRegActProduccion.NNuIdMaquinista = IdEmpleado;
        TblPrRegActProduccion.CCiDocumentoMaq = CCiEmpleado;
        TblPrRegActProduccion.CDsMaquinista = CDsEmpleado;
        TblPrRegActProduccion.NNuIdAyudante = 0;
        TblPrRegActProduccion.CCiDocumentoAyudante = "";
        TblPrRegActProduccion.CDsAyudante = "";

        if (btnInicio.disabled == true) {
            CTxInicioFin = "FI";
            TblPrRegActProduccion.DFxIniActividad = DFxRegistro;
        }
         
        if (btnFin.disabled == true) {
            CTxInicioFin = "FF";
            TblPrRegActProduccion.DFxFinActividad = DFxRegistro;
            TipoRegistro = "U";
        }
        
        TblPrRegActProduccion.CTxObservacion = CTxObservcacion;

        var myJsonData = {
            cabe: TblPrRegActProduccion
            , CTpRegistro : TipoRegistro
        };

        var previousWindowKeyDown = window.onkeydown;
        var text = "¿Desea realizar el registro de esta Actividad?";
        var type = "info";

        swal({
            title: "Reg. Actividades Producción - Empl ",
            text: text,
            type: type,
            showCancelButton: true,
            closeOnConfirm: false,
            showLoaderOnConfirm: true
        }, function (isConfirm) {
            window.onkeydown = previousWindowKeyDown;
                if (isConfirm) {
                    $.ajax({
                        url: "/Produccion/GrabaActividades",
                        type: "POST",
                        data: JSON.stringify(myJsonData),
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (data) {
                            if (data.bResultado) {
                                swal("Saved", data.Message, "success");

                                window.setTimeout(function () {
                                    location.href = '/Produccion/RegActProduccion';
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


    $('#btnInicio').on('click', function () {
        $("#btnInicio").prop("disabled", true);
        $("#btnFin").prop("disabled", false);

        selectIniFin = true;
    });

    $('#btnFin').on('click', function () {
        $("#btnInicio").prop("disabled", false);
        $("#btnFin").prop("disabled", true);

        selectIniFin = true;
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


    function enableDisable(bValor) {

        $("#txtSelectTipoRegistro").prop("disabled", bValor);
        $("#txtSelectArea").prop("disabled", bValor);
        $("#txtSelectActividad").prop("disabled", bValor);
        $("#txtSelectMaquinista").prop("disabled", bValor);

        // $("#btnInicio").prop("disabled", bValor);
        // $("#btnFin").prop("disabled", bValor);


        $("#txtCDsObservacion").prop("disabled", bValor);
        
    }
})

