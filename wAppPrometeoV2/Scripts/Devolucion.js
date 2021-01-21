


$(document).ready(function () {

    $('.int').inputmask({ 'alias': 'integer', rightAlign: false, 'groupSeparator': ',', 'autoGroup': true });
    $('.decimal').inputmask({ 'alias': 'decimal', rightAlign: false, 'groupSeparator': ',', 'autoGroup': true });

    //$('#txtSelectOFArt').select2('disable');
    bloquear();

  

    $("#txtSelectOFArt").on("select2-selecting", function (e) { document.getElementById('txtOFArt').value = e.val; });
    $("#txtSelectTipoDev").on("select2-selecting", function (e) { document.getElementById('txtTipoDev').value = e.val; });

    $('#txtSelectOFArt').on("change", function (e) { loadResumDetalleDev(); });
    $('#txtSelectTipoDev').on("change", function (e) { loadResumDetalleDev(); });

    toastr.options = {
        "closeButton": false,
        "debug": false,
        "newestOnTop": false,
        "positionClass": "toast-top-right",
        "preventDuplicates": false,
        "onclick": null,
        "showDuration": "300",
        "hideDuration": "1000",
        "timeOut": "10000",
        "extendedTimeOut": "1000",
        "showEasing": "swing",
        "hideEasing": "linear",
        "showMethod": "fadeIn",
        "hideMethod": "fadeOut"
    };
    var Characters = $("#txtComentarios").val().replace(/(<([^>]+)>)/ig, "").length
    $("#count").text("Characters left: " + (50 - Characters));

    var Characters2 = $("#txtRemarks").val().replace(/(<([^>]+)>)/ig, "").length
    $("#count2").text("Characters left: " + (254 - Characters2));

    $('#txtSelectOFArt').select2({
        width: '100%',
        allowClear: true,
        minimumInputLength: 3,
        placeholder: "OF Sap | Artículo",

        ajax: {
            url: '/Devolucion/GetOFs',
            dataType: 'json',

            data: function (term, page) {
                return {
                    q: term, cerr: document.getElementById("cboxCons").checked // search term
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
    $('#txtSelectTipoDev').select2({
        width: '100%',
        allowClear: true,
        // minimumInputLength: 3,
        placeholder: "Tipo Devolución",

        ajax: {
            url: '/Devolucion/GetTiposDev',
            dataType: 'json',

            data: function (term, page) {
                return {
                    q: term // search term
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

    $('#btnImportDetReq').on('click', function () {

        $.ajax({
            type: 'GET',
            url: "/Devolucion/GetReqModal",
            //data: { NNuIdOF: document.getElementById("txtOFArt").value },
            data: { NNuIdOF: document.getElementById("txtOFArt").value },
            dataType: 'html',

        }).done(function (response) {
            $('.table-Requiscion').html(response);
            $('#lista_RequisicionModal').modal('show');
        });

    });

    $('#btnImportDetCorte').on('click', function () {
        $.ajax({
            type: 'GET',
            url: "/Devolucion/GetReciboCorteModal",
            //data: { NNuIdOF: document.getElementById("txtOFArt").value },
            data: { NNuIdOF: document.getElementById("txtOFArt").value },
            dataType: 'html',

        }).done(function (response) {
            $('.table-ReciboCorte').html(response);
            $('#lista_ReciboCorteModal').modal('show');
        }
        ).fail(function () {
            alert("error");
        });
    });

    $('#btnNuevo').on('click', function () {
        nuevo();
    });
    $('#btTblErase').on('click', function () {
        LimpiaTabla();
    });

    $('#btnGenerar, #btnGenerar2').on('click', function () {
     
        var tblDetCorteRequisicion = $('#tblPrDetCorteRequisicion').DataTable().rows().data().toArray();
        
        let NVtDevolucion = 0; let iRow = 1; let iRow2 = 1;
        var bGraba = true;

        let CTpTransDev = '';
        let NVtPigmentado = 0.0;



        //var objCabDev = {};
        //objCabDev.NNuIdDevolucion = $('#txtIdDev2').val();
        //objCabDev.NNuIdOF = $('#txtOFArt').val();
        //objCabDev.CTpDevolucion = $('#txtTipoDev').val();
        //objCabDev.CTpTransDev = CTpTransDev;
        //objCabDev.WhsCodeOrigen = $('#txtWHOrCab').val();
        //objCabDev.WhsCodeDestino = $('#txtWHDesCab').val();
        //objCabDev.NVtDevolucion = NVtDevolucion;
        //objCabDev.DFxDevolucion = $('#txtFechaDevolucion').val();
        //objCabDev.DFxContabilizacion = $('#txtFechaContab').val();
        //objCabDev.CTxComentarios = $('#txtComentarios').val();
        //objCabDev.Remarks = $('#txtRemarks').val();
        //objCabDev.CCeDetDevolucion = "A";


        ////TIpo de Transferencia Devolucion
        //if ($('#CTpTransDev').val() == "")
        //{
        //    if (NVtDevolucion > 0 && objCabDev.NVtKgPigmento > 0) {
        //        CTpTransDev = 'DEV_RC1';
        //    }
        //    else if (objCabDev.NVtKgPigmento == 0 && NVtDevolucion > 0) {
        //        CTpTransDev = 'DEV_RC2';
        //    }
        //    else if (NVtDevolucion == 0 && objCabDev.NVtKgPigmento > 0) {
        //    }

        //    if ($('#CTpTransDev').val() == "DEV_REQ") {
        //        CTpTransDev = "DEV_REQ";
        //    }
        //    else {
        //        if (NVtDevolucion > 0 && objCabDev.NVtKgPigmento > 0) {
        //            CTpTransDev = 'DEV_RC1';
        //        }
        //        else if (objCabDev.NVtKgPigmento == 0 && NVtDevolucion > 0) {
        //            CTpTransDev = 'DEV_RC2';
        //        }
        //        else if (objCabDev.NVtKgPigmento > 0 && NVtDevolucion == 0) {
        //            CTpTransDev = 'DEV_RC3';
        //        }
        //    }
        //} else {
        //    CTpTransDev = $('#CTpTransDev').val();
        //}

        /* Recupero el detalle de la devolución */
        var objDetDev = new Array();
        var tblDetDevolucion = $('#tblDetDevolucion').DataTable().rows().data().toArray();
        //Recupero el detalle de la devolucion
        $.each(tblDetDevolucion, function (index, value) {

            var objDet = {};
            objDet.NNuIdDevolucion = 0;
            objDet.NNuSecuencia = iRow2;
            objDet.CTpRegistro = "NING";
            objDet.ItemCode = value.ItemCode;
            objDet.ItemName = value.ItemName;
            objDet.NNuPorDevolucion = value.NNuPorDistribucion;
            //objDet.NVtCantDevolucion = value.NVtCantDevolucion
            objDet.NVtCantDevolucion = value.NNuCantDevolucion
            //objDet.NVtKgCorteDev = value.NVtKgCorteDev;
            objDet.NVtKgCorteDev = value.NNuKgCorte;
            //objDet.NVtDevolucion = value.NVtTotalLine;
            objDet.NVtTotalLine = value.NVtCantDevolucion;
            objDet.CCeDetDevolucion = "A";
            objDet.NNuCantBase = 0;
            objDet.NNuCantRequerida = 0; 

            objDet.LineNumReqRef = value.LineNumReqRef;
            //objDet.NNuIdReqRef = value.NNuIdReqRef;
            objDet.NNuIdReqRef = value.NNuIdRequisicion;
            objDet.LineNumReciboCorteRef = value.LineNumReciboCorteRef;
            objDet.NNuIdReciboCorteRef = value.NNuIdReciboCorteRef;

            NVtDevolucion += parseFloat(value.NVtCantDevolucion.toFixed(4));

            objDetDev.push(objDet);
            iRow2++;
        });


        var objCabDev = {};
        objCabDev.NNuIdDevolucion = $('#txtIdDev2').val();
        objCabDev.NNuIdOF = $('#txtOFArt').val();
        objCabDev.CTpDevolucion = $('#txtTipoDev').val();
        objCabDev.CTpTransDev = CTpTransDev;
        objCabDev.WhsCodeOrigen = $('#txtWHOrCab').val();
        objCabDev.WhsCodeDestino = $('#txtWHDesCab').val();
        objCabDev.NVtDevolucion = NVtDevolucion;
        objCabDev.DFxDevolucion = $('#txtFechaDevolucion').val();
        objCabDev.DFxContabilizacion = $('#txtFechaContab').val();
        objCabDev.CTxComentarios = $('#txtComentarios').val();
        objCabDev.Remarks = $('#txtRemarks').val();
        objCabDev.CCeDetDevolucion = "A";


        //TIpo de Transferencia Devolucion
        if ($('#CTpTransDev').val() == "") {
            if (NVtDevolucion > 0 && objCabDev.NVtKgPigmento > 0) {
                CTpTransDev = 'DEV_RC1';
            }
            else if (objCabDev.NVtKgPigmento == 0 && NVtDevolucion > 0) {
                CTpTransDev = 'DEV_RC2';
            }
            else if (NVtDevolucion == 0 && objCabDev.NVtKgPigmento > 0) {
            }

            if ($('#CTpTransDev').val() == "DEV_REQ") {
                CTpTransDev = "DEV_REQ";
            }
            else {
                if (NVtDevolucion > 0 && objCabDev.NVtKgPigmento > 0) {
                    CTpTransDev = 'DEV_RC1';
                }
                else if (objCabDev.NVtKgPigmento == 0 && NVtDevolucion > 0) {
                    CTpTransDev = 'DEV_RC2';
                }
                else if (objCabDev.NVtKgPigmento > 0 && NVtDevolucion == 0) {
                    CTpTransDev = 'DEV_RC3';
                }
            }
        } else {
            CTpTransDev = $('#CTpTransDev').val();
        }



        let NVtKgPigmentado = 0;
        var objDetCorteDev = new Array();
        var btlDetCorteReq = $('#tblPrDetCorteRequisicion').DataTable().rows().data().toArray();
        $.each(btlDetCorteReq, function (index, value) {
            var objDet = {};
            objDet.NNuIdReciboCorte = value.NNuIdReciboCorte;
            objDet.NNuIdRequisicion = value.NNuIdRequisicion;
            objDet.CTpPigmento = value.CTpPigmento;
            objDet.NVtKgPigmentado = value.NVtKgPigmentado;
            objDet.NVtDevPigmentado = 0;
            objDet.NNuIdOF = $('#txtOFArt').val();
            NVtKgPigmentado += parseFloat(value.NVtKgPigmentado);
            objDetCorteDev.push(objDet);
        });


       ////Recupero el contenido del ReciboCorte -> Requisicion
       // // TblPrDetDevCorteRequisicion
       // $.each(tblDetCorteRequisicion, function (index, value) {
       //     var objDetCorteReq = {};
       //     objDetCorteReq.NNuIdDevolucion = $('#txtIdDev2').val();
       //     objDetCorteReq.NNuIdReciboCorte = value.NNuIdReciboCorte;
       //     objDetCorteReq.NNuIdRequisicion = value.NNuIdRequisicion;
       //     objDetCorteReq.NNuIdOF = $('#txtOFArt').val();
       //     objDetCorteReq.NNusecuencia = value.NNuSecuencia;
       //     objDetCorteReq.CTpPigmento = value.CTpPigmento;
       //     objDetCorteReq.NVtKgPigmentado = value.NVtKgPigmentado;
       //     objDetCorteReq.NVtKgTolva = value.NVtKgTolva;
       //     objDetCorteReq.NVtKgReciboCorte = value.NVtKgReciboCorte;
       //     objDetCorteReq.NVtSacos = 0;

       //     objDetDev.push(objDet);
       // });


       


        
        var myJsonData = {
              corteRequisicion: objDetCorteDev
            , cabDevolucion: objCabDev
            , detDevolucion: objDetDev
            , totCantDev: NVtDevolucion
            , CTpTransDev: CTpTransDev

        };

        console.log(myJsonData);

        var previousWindowKeyDown = window.onkeydown;

        if (bGraba) {
            swal({
                title: "Devolución de Materia Prima ",
                text: "¿Desea grabar la Devolución de materia prima",
                type: "info",
                showCancelButton: true,
                closeOnConfirm: false,
                showLoaderOnConfirm: true
            }, function (isConfirm) {
                window.onkeydown = previousWindowKeyDown;

                if (isConfirm) {

                    $.ajax({
                        url: "/Devolucion/GeneraDevolucion",
                        type: "POST",
                        data: JSON.stringify(myJsonData),
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (data) {
                            if (data.bResultado) {
                                swal("Saved", data.Message, "success");
                                nuevo();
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

    $('#tblDetResumDevolucion').on('click', 'button', function () {
        var temp = $('#tblDetResumDevolucion').DataTable().row($(this).parents('tr')).data();

        $.ajax({
            url: "/Devolucion/GetDevolucion"
            , type: "GET"
            , dataType: "json",
            data: { NNuIdDevolucion: temp.NNuIdDevolucion },
            success: function (data) {

                //Se verifica si la transferencia esta autorizada o no una vez mas
                // consEstadoTrans(temp.DocEntry/*, data.estadoTrans*/);
                $('#txtIdDev, #txtIdDev2').val(temp.NNuIdDevolucion);

                //llenarDatosProd(data);
                $("#txtOFSAP").val(data.cabdev.DocNumOF);
                $("#txtItemCode").val(data.cabdev.ItemCode);
                $("#txtDescArt").val(data.cabdev.ItemName);
                $("#txtArticulo").val(data.cabdev.ItemName);
                $("#txtMaquina").val(data.cabdev.CCiMaquina);
                $("#txtIdCorte").text(data.cabdev.NNuIdReciboCorte);
                $("#txtIdRequisicion").text(data.cabdev.NNuIdRequisicion);
                $("#txtCTxPigmento").text(data.cabdev.CTpPigmento);
                $("#txtWHOrCab").text(data.cabdev.WhsCodeOrigen);
                $("#txtWHDesCab").text(data.cabdev.WhsCodeDestino);
                $("#txtComentarios").text(data.cabdev.CTxComentarios);
                $("#txtRemarks").text(data.cabdev.Remarks);

                $('#CTpTransDev').val(data.cabdev.CTpTransDev);

                var fechaDev = moment(data.cabdev.DFxDevolucion).format('YYYY-MM-DD');
                document.getElementById('txtFechaDevolucion').value = fechaDev;
                var fechaCont = moment(data.cabdev.DFxContabilizacion).format('YYYY-MM-DD');
                document.getElementById("txtFechaContab").value = fechaCont;

                var table = $('#tblDetDevolucion').DataTable();
                table.clear().draw();

                $.each(data.detDev, function (index, value) {
                    table.row.add({
                        "ItemCode": value.ItemCodeDet,
                        "ItemName": value.ItemNameDet,
                        "NNuCantBase": value.NNuCantBaseDet,
                        "NNuCantRequerida": value.NNuCantRequeridaDet,
                        "NNuPorDistribucion": value.NNuPorDevolucionDet,
                        "Kg": value.NVtDevolucionDet,

                        "NNuIdRequisicion": value.NNuIdRequisicion,
                        "NNuSecuencia": value.NNuSecuenciaDet,
                        "NNuCantDevolucion": value.NVtDevolucionDet,
                        "NNuKgCorte": value.NVtKgCorteDevDet,
                        "NVtCantDevolucion": value.NVtTotalLineDet,
                        "LineNumReqRef": value.LineNumReqRef, 
                        "LineNumReciboCorteRef": value.LineNumReciboCorteRef, 
                        "NNuIdReciboCorteRef": value.NNuIdReciboCorteRef, 

                    }).draw(false);
                });

                var table2 = $('#tblPrDetCorteRequisicion').DataTable();
                table2.clear().draw();

                $.each(data.DetCorteReq, function (index, value) {
                    table2.row.add({
                        "NNuSecuencia": value.NNuSecuencia,
                        "NNuIdReciboCorte": value.NNuIdReciboCorte,
                        "NNuIdRequisicion": value.NNuIdRequisicion,
                        "CTpPigmento": value.CTpPigmento,
                        "NVtKgPigmentado": value.NVtDevPigmentado,

                    }).draw(false);
                });




                //{ "data": "NNuSecuencia", "className": 'NNuSecuencia', "title": "No. Pos CorteReq" },
                //{ "data": "NNuIdReciboCorte", "className": 'NNuIdReciboCorte', "title": "Id. ReciboCorte" },
                //{ "data": "NNuIdRequisicion", "className": 'NNuIdRequisicion', "title": "Id. Requisicion" },
                //{ "data": "CTpPigmento", "className": 'CTpPigmento  th.dt-center, td.dt-center', "title": "Tipo Pigmento" },
                //{
                //    "data": "NVtKgPigmentado", "className": 'NVtKgPigmentado', "title": "Kg Pigmentado"
                //        , "render": function (data, type, row) {
                //            $('.int').inputmask({ 'alias': 'integer', rightAlign: false, 'groupSeparator': ',', 'autoGroup': true });
                //            $('.decimal').inputmask({ 'alias': 'decimal', rightAlign: false, 'groupSeparator': ',', 'autoGroup': true });

                //            return '<input type="text" id="NVtKgPigmentado" class="form-control trackInputDetCorteReq decimal" name="NVtKgPigmentado" value = "' +
                //                row.NVtKgPigmentado + '" style="max-width: 50;" autocomplete="off" />';
                //        }
                //}


            }
        });
    });
});

function consEstadoTrans(docEntry) {
    $.ajax({
        type: "GET",
        url: "/Requisicion/GetEstadoTransJSON",
        dataType: "json",
        data: { DocEntry: docEntry },
        success: function (data) {
            //if (data.estadoTrans == "Autorizado" || data.estadoTrans == "Generado") {
            //    bloquear();
            //} else {
            //    habilitar($('#txtTipoReq').val());
            //}
        }
    });
}

//Contador de texto de comentarios
function count_it() {
    //var text_max = 254;

    var el_t = document.getElementById('txtComentarios');
    var length = el_t.getAttribute("maxlength");
    var el_c = document.getElementById('count');
    el_c.innerHTML = length;

    el_t.onkeyup = function () {
        document.getElementById('count').innerHTML = (length - this.value.length);
    };
}

//Contador de texto Remark
function count_it2() {
    //var text_max = 254;

    var el_t = document.getElementById('txtRemarks');
    var length = el_t.getAttribute("maxlength");
    var el_c = document.getElementById('count2');
    el_c.innerHTML = length;

    el_t.onkeyup = function () {
        document.getElementById('count2').innerHTML = (length - this.value.length);
    };
}


function bloquear() {
    //Bloqueo todos los elementos de las cajas
    $('#boxCab').find('input, textarea').attr('disabled', 'disabled');
    // $('#boxDet').find('input, button, select').attr('disabled', 'disabled');

    $('#txtKgSacos').attr('disabled', 'disabled');
    $('#txtKgTolvaTornillo').attr('disabled', 'disabled');
    $('#txtKgPigmento').attr('disabled', 'disabled');

    //$('#txtSelectOFArt, #txtSelectTipoDev').select2('disable');
    //$('#txtSelectOFArt').select2('enable', false);

    $('#btnCollapseCab, #btnCollapseDet, #btnCollapseDetCorteReq').hide();
}

function nuevo() {
    //Bloqueo todos los elementos, encero los campos y activo el select2 se consultar
    $('.clsBoxCab, .clsBoxDet, .clsBoxDetCorteReq').hide(100);
    bloquear();
    encerar();

  
    //Borrado tabla consulta
    var table = $('#tblDetResumDevolucion').DataTable();
    table.clear().draw();

    $('#txtSelectOFArt, #txtSelectTipoDev').select2('enable');
    //$("#txtSelectOFArt").prop("disabled", false);
   

}

function encerar() {
    $('#boxCab').find('input, textarea').not('.btn').val("");
    $('#boxDet').find('input').not('.btn').val("");
    $('#tblDetDevolucion').DataTable().clear().draw();

    $('#txtSelectOFArt, #txtSelectTipoDev').select2('data', null);
    $('#txtIdDev, #txtIdDev2').val(0);
    $('#txtTotCantDev').val(0);
    $('#txtTotCantBase').val(0);
    $('#txtTotCantReq').val(0);
    $('#txtKgTolvaTornillo').val(0);
    $('#txtKgSacos').val(0);
    $('#txtOFArt').val(0);
    $('#tblDetResumDevolucion, #tblDetDevolucion').DataTable().clear().draw();
}

function habilitar() {
    $('#boxPar').find('input').attr('disabled', false);
    $('#boxDet').find('input, button, select').attr('disabled', false);
    $('#txtComentarios, #txtRemarks').attr('disabled', false);
    $('#txtSelectOFArt, #txtSelectTipoDev').select2('disable');
    $('.clsBoxCab, .clsBoxDet, .clsBoxDetCorteReq').show(100);
    $('#btnCollapseCab, #btnCollapseDet, #btnCollapseDetCorteReq').show();

    $('#txtFechaDevolucion, #txtFechaContab').attr('disabled', false);

   
}


function loadResumDetalleDev() {
    if ($(txtSelectOFArt).select2('data') != null && $(txtSelectTipoDev).select2('data') != null) {

   
        //recupera los datos generales 
        $.ajax({
            type: "GET",
            url: "/Devolucion/GetCortesAndReq",
            data: {
                NNuIdOF: document.getElementById('txtOFArt').value,
                NNuIdRequisicion: 0,
                CTpDevolucion: document.getElementById('txtTipoDev').value,
                CTpRegistro:"DEV-RCORTE"
            },
            dataType: "json",
            success: function (data) {

                if (data.bResultado)
                {
                     habilitar();

                    $("#txtKgSacos, #txtKgTolvaTornillo, #txtKgPigmento, #txtIdRequisicion").val(0);
                    $("#txtIdDev").val(data.iSecDevolucion);
                    $('#txtIdDev2').val(0);

                    $("#txtMaquina").val(data.detalleOF[0].CCiMaquina);
                    $("#txtOFSAP").val(data.detalleOF[0].DocNum);
                    $("#txtArticulo").val(data.detalleOF[0].ItemName);

                    $("#txtWHOrCab").val(data.detallerecibocorte.WhsOrigen);
                    $("#txtWHDesCab").val(data.detallerecibocorte.WhsDestino);

                    var today = moment().format('YYYY-MM-DD');

                    $("#txtFechaDevolucion").val(today);
                    $("#txtFechaContab").val(today);
                    $("#txtIdRequisicion").val(data.detallerecibocorte.NNuIdRequisicion);
                    $("#txtIdCorte").val(data.detallerecibocorte.NNuIdReciboCorte);
                    
                    $("#txtCTpPigmento").val(data.detallerecibocorte.CTpPigmento);
                    $("#txtCTxPigmento").val(data.detallerecibocorte.CDsPigmento);
                    $("#txtCTxItemCodeEM").val(data.detallerecibocorte.ItemCodeEM);
                    $("#txtCTxCuentaEM").val(data.detallerecibocorte.CTxCtaItemCodeEM);

                    $("#txtKgPigmento").val(data.detallerecibocorte.NVtPigmentado);
                    $("#txtKgSacos").val(data.detallerecibocorte.NVtSacos);
                    $("#txtKgTolvaTornillo").val(data.detallerecibocorte.NVtTolva);

                    //$('#btnImportDetCorte').prop('disabled', true);

                    //if (data.detallerecibocorte.NVtPigmentado > 0) {
                    //    $('#btnImportDetCorte').prop('disabled', false);
                    //}

                    $("#txtComentarios").val('');
                    $("#txtRemarks").val('Devolucion OF:' + data.detallerecibocorte.DocNum + '; maquina: ' + data.detallerecibocorte.CCiMaquina + '');

                    count_it();
                    count_it2();
                    
                    let CTpTransDev = '';

                    $("#DEV_REQ").css("display", "none");
                    $("#DEV_RC1").css("display", "none");
                    $("#DEV_RC2").css("display", "none");
                    $("#DEV_RC3").css("display", "none");

                    CTpTransDev = $('#CTpTransDev').val();

                    if (CTpTransDev == "DEV_REQ") { CTpTransDev = 'DEV_REQ' }

                    if (data.detallerecibocorte.NVtSacos > 0 && data.detallerecibocorte.NVtPigmentado > 0) {
                        CTpTransDev = 'DEV_RC1';
                        $("#DEV_RC1").css("display", "");
                    }
                    else if (data.detallerecibocorte.NVtSacos == 0 && data.detallerecibocorte.NVtPigmentado > 0) {
                        CTpTransDev = 'DEV_RC3';
                        $("#DEV_RC3").css("display", "");
                    }
                    else if (data.detallerecibocorte.NVtSacos > 0 && data.detallerecibocorte.NVtPigmentado == 0) {
                        CTpTransDev = 'DEV_RC2';
                        $("#DEV_RC2").css("display", "");
                    }

                    $('#CTpTransDev').val(CTpTransDev); 


                    ////Resumen devolución
                    if (data.devoluciones.length > 0)
                    {
                        $('#tblDetResumDevolucion').DataTable().destroy();
                        $('#tblDetResumDevolucion').DataTable({
                            "autoWidth": true,
                            "scrollY": true,
                            "scrollX": true,
                            "scrollCollapse": true,
                            "paging": false,
                            "data": data.devoluciones,
                            "columns": [
                                { "data": "NNuIdDevolucion", "className": 'NNuIdDevolucion', "title": "Id Dev" },

                                { "data": "DocType", "className": 'DocType', "title": "Tipo Doc" },
                                { "data": "DocEntryBorr", "className": 'DocEnBorr', "title": "Id Borr" },
                                { "data": "DocNumProd", "className": 'DocNumProd', "title": "DocNum Prod" },
                                { "data": "Estado", "className": 'Estado', "title": "Estado" },

                                {
                                    "data": "DFxDevolucion", "className": 'DFxDevolucion', "title": "Fecha Dev",
                                    "render": function (data, type, row) {
                                        return moment(row.DFxDevolucion).format('YYYY-MM-DD');
                                        //return '<input type="text" id="CantBase" class="form-control trackInput decimal" name="CantBase" value = "' + row.CantBase + '" style="max-width: 50;" />';
                                    }
                                },
                                {
                                    "data": "DFxContabilizacion", "className": 'DFxContabilizacion'
                                    , "title": "Fecha Cont",
                                    "render": function (data, type, row) {
                                        return moment(row.DFxContabilizacion).format('YYYY-MM-DD');
                                        //return '<input type="text" id="CantBase" class="form-control trackInput decimal" name="CantBase" value = "' + row.CantBase + '" style="max-width: 50;" />';
                                    }
                                },
                                { "data": "NVtDevolucion", "className": 'NVtDevolucion', "title": "Kg Dev" },
                                //{ "data": "NVtKgTolva", "className": 'KgTolva', "title": "Kg Sacos" },
                                //{ "data": "NVtDevolucion", "className": 'TotalDev', "title": "Kg Dev" },
                                {
                                    "data": "btnEdit", "className": 'btnEdit', "title": "", "width": "5%"
                                    , "render": function (data, type, row) {
                                        //return '<button type="button" class="btn btn-danger btn-sm"><i class="fa fas fa-trash" aria - hidden="true" ></i ></button>';
                                        return '<button type="button" class="btn btn-info btn-sm"><i class="fa fas fa-edit" aria - hidden="true" ></i ></button>';
                                    }
                                },
                            ]
                        });
                    }


                    //Detalle de los recibos de corte, relacionados con la OF
                    if (data.DetCorteReq.length > 0)
                    {
                        $('#tblPrDetCorteRequisicion').DataTable().destroy();

                        $('#tblPrDetCorteRequisicion').DataTable({
                            "autoWidth": false,
                            "orderable": false,
                            "rowReorder": false,
                            "paging": false,
                            "data": data.DetCorteReq,
                            "columns": [
                                { "data": "NNuSecuencia", "className": 'NNuSecuencia', "title": "No. Pos CorteReq" },
                                { "data": "NNuIdReciboCorte", "className": 'NNuIdReciboCorte', "title": "Id. ReciboCorte" },
                                { "data": "NNuIdRequisicion", "className": 'NNuIdRequisicion', "title": "Id. Requisicion" },
                                { "data": "CTpPigmento", "className": 'CTpPigmento  th.dt-center, td.dt-center', "title": "Tipo Pigmento" },
                                {
                                    "data": "NVtKgPigmentado", "className": 'NVtKgPigmentado', "title": "Kg Pigmentado"
                                    , "render": function (data, type, row) {
                                        $('.int').inputmask({ 'alias': 'integer', rightAlign: false, 'groupSeparator': ',', 'autoGroup': true });
                                        $('.decimal').inputmask({ 'alias': 'decimal', rightAlign: false, 'groupSeparator': ',', 'autoGroup': true });

                                        return '<input type="text" id="NVtKgPigmentado" class="form-control trackInputDetCorteReq decimal" name="NVtKgPigmentado" value = "' +
                                                row.NVtKgPigmentado + '" style="max-width: 50;" autocomplete="off" />';
                                    }
                                }
                            ]
                            , "drawCallback": function (row, data) {
                                $(".trackInputDetCorteReq").on("change", function (row, data) {
                                    let NNuIdRequisicion = 0;
                                    var $row = $(this).parents("tr");
                                    var rowData = $('#tblPrDetCorteRequisicion').DataTable().row($row).data();
                                    let NvtPigmento = 0.0;

                                    if (rowData != undefined) {
                                        rowData.NVtKgPigmentado = $(this).val();
                                        NNuIdRequisicion = rowData.NNuIdRequisicion;

                                        RecalculaDetalleDevolucion(NNuIdRequisicion, rowData.NVtKgPigmentado);

                                        var index = $('#tblPrDetCorteRequisicion').DataTable().row($row).index();
                                        $('#tblPrDetCorteRequisicion').DataTable().row(index).data(rowData).draw();
                                    }
                                });
                            }

                            , "footerCallback": function (row, data, start, end, display) {
                                var api = this.api(), data;

                                // Remove the formatting to get integer data for summation
                                var intVal = function (i) {

                                    return typeof i === 'string' ?
                                        i.replace(/[\$,]/g, '') * 1 :
                                        typeof i === 'number' ?
                                            i : 0;
                                };

                                // Total over all pages
                                totalPig = api.column(4).data().reduce(function (a, b) {
                                    return intVal(a) + intVal(b);
                                }, 0);

                                //totalTolva = api.column(5).data().reduce(function (a, b) {
                                //    return intVal(a) + intVal(b);
                                //}, 0);

                                //totalKgRC = api.column(6).data().reduce(function (a, b) {
                                //    return intVal(a) + intVal(b);
                                //}, 0);

                                let sCad1 = "Total Pigmenado (kg): " + (totalPig).toFixed(2);
                                //let sCad2 = "Total Tolva (kg): " + (totalTolva).toFixed(2);
                                //let sCad3 = "Total RC (kg): " + (totalKgRC).toFixed(2);

                                $('#txtKgPigmento').val(totalPig); 
                                //$('#txtKgTolvaTornillo').val(totalTolva);
                                //$('#txtKgPigmentadoDist').val(totalPig); 
                               
                                // Update footer
                                $(api.column(4).footer()).html(sCad1);
                                //$(api.column(5).footer()).html(sCad2);
                                //$(api.column(6).footer()).html(sCad3);
                                
                            }

                        });
                    }

                  
                    //Detalle de la devolucion
                    if (data.detsOF.length > 0) {
                        $('#tblDetDevolucion').DataTable().destroy();

                        $('#tblDetDevolucion').DataTable({
                            "autoWidth": false,
                            "orderable": false,
                            "rowReorder": false,
                            "paging": false,
                            "data": data.detsOF,
                            "columns": [
                                { "data": "NNuIdRequisicion", "className": 'NNuIdRequisicion', "title": "Id Requisicion" },
                                { "data": "NNuSecuencia", "className": 'NNuSecuencia', "title": "No. " },
                                { "data": "ItemCode", "className": 'ItemCode', "title": "ItemCode" },
                                { "data": "ItemName", "className": 'ItemName', "title": "ItemName" },
                                {
                                    "data": "NNuPorDistribucion", "className": "NNuPorDist", "title": "% Dist"
                                    , "render": function (data, type, row) {
                                        return row.NNuPorDistribucion;
                                    }
                                },
                               // { "data": "Kg", "className": "CantDev", "title": "Cant. Dev (Kg)" },
                                
                                { "data": "NNuCantDevolucion", "className": 'NNuCantDevolucion', "title": "Cant Distribuida" },

                                {
                                    "data": "NNuKgCorte", "className": 'NNuKgCorte', "title": "Cant. Kg Corte"
                                    , "render": function (data, type, row) {
                                        $('.int').inputmask({ 'alias': 'integer', rightAlign: false, 'groupSeparator': ',', 'autoGroup': true });
                                        $('.decimal').inputmask({ 'alias': 'decimal', rightAlign: false, 'groupSeparator': ',', 'autoGroup': true });

                                        var sCad = '';
                                        sCad = sCad + '<input type="number" id="NNuKgCorte" ';
                                        sCad = sCad + '  class="form-control trackInput decimal" name="NNuKgCorte" value = "' + row.NNuKgCorte + '" style="max-width: 50;" />';
                                        return sCad;
                                    }

                                },
                                
                                {
                                    "data": "NVtCantDevolucion", "className": "NVtCantDevolucion", "title": "TotalLine (Kg)"
                                    , render: function (data, type, row) {
                                        $('.int').inputmask({ 'alias': 'integer', rightAlign: false, 'groupSeparator': ',', 'autoGroup': true });
                                        $('.decimal').inputmask({ 'alias': 'decimal', rightAlign: false, 'groupSeparator': ',', 'autoGroup': true });

                                        var TotalLine = parseFloat(row.NNuKgCorte) + parseFloat(row.NNuCantDevolucion);
                                        return TotalLine;
                                    }
                                },

                                { "data": "LineNumReqRef", "class": "LineNumReqRef", "title": "LineNumReqRef" },
                                { "data": "LineNumReciboCorteRef", "class": "LineNumReciboCorteRef", "title": "LineNumReciboCorteRef" },
                                { "data": "NNuIdReciboCorteRef", "class": "NNuIdReciboCorteRef", "title": "NNuIdReciboCorteRef" }


                            ],
                            //"columnDefs": [{
                            //    "targets": [8,9,10], "visible": false
                            //}],
                            "drawCallback": function (row, data) {
                                $(".trackInput").on("change", function (row, data) {
                                        
                                    var $row = $(this).parents("tr");
                                    var rowData = $('#tblDetDevolucion').DataTable().row($row).data();
                                    let NNuKgCorte = 0; 
                                    let NNuCantDevolucion = 0; 
                                    
                                    if (rowData != undefined) {
                                        if (rowData.NNuKgCorte != undefined) {
                                            rowData.NNuKgCorte = $(this).val();

                                            NNuKgCorte = parseFloat(rowData.NNuKgCorte).toFixed(4);
                                            NNuCantDevolucion = parseFloat(rowData.NNuCantDevolucion).toFixed(4);

                                            rowData.NVtCantDevolucion = parseFloat(NNuKgCorte) + parseFloat(NNuCantDevolucion);
                                        }
                                        
                                        // TotalLine = rowData.Kg;
                                        var index = $('#tblDetDevolucion').DataTable().row($row).index();
                                        $('#tblDetDevolucion').DataTable().row(index).data(rowData).draw();

                                    }
                                });
                            },
                            "footerCallback": function (row, data, start, end, display) {
                                var api = this.api(), data;

                                // Remove the formatting to get integer data for summation
                                 var intVal = function (i) {

                                     return typeof i === 'string' ?
                                         i.replace(/[\$,]/g, '') * 1 :
                                         typeof i === 'number' ?
                                             i : 0;
                                 };

                                 let iRowCantDistribucion = 5;
                                 let iRowCantCorte = 6;
                                 let iRowTotalLine = 7;
                              
                                 let NVtCantDistribucion = 0;
                                 let NVtCantCorte = 0;
                                 let TotalLine = 0;

                               
                                 NVtCantDistribucion = api.column(iRowCantDistribucion).data().reduce(function (a, b) {
                                     return intVal(a) + intVal(b);
                                 }, 0);
                                 let sCad1 = "Total Distribución (kg): " + (NVtCantDistribucion).toFixed(2);
                                 $(api.column(iRowCantDistribucion).footer()).html(sCad1);


                                 NVtCantCorte = api.column(iRowCantCorte).data().reduce(function (a, b) {
                                     return intVal(a) + intVal(b);
                                 }, 0);

                                 let sCad2 = "Total Dev (kg): " + (NVtCantCorte).toFixed(2);
                                 $(api.column(iRowCantCorte).footer()).html("Total Dev (kg): " + (NVtCantCorte).toFixed(2));

                                
                                 TotalLine = api.column(iRowTotalLine).data().reduce(function (a, b) {
                                     return intVal(a) + intVal(b);
                                 }, 0);

                                 
                                 $('#txtNVtDevolucion').val(TotalLine.toFixed(2));

                                 let sCad3 = "TotalLine  (kg): " + (TotalLine).toFixed(2);
                                 $(api.column(iRowTotalLine).footer()).html("TotalLine (kg): " + (TotalLine).toFixed(2));
                                
                            }
                           
                        }).draw();

                    }

                }
                
            }
        });

       
    
    }
}



function RecalculaDetalleDevolucion(IdRequisicion, NVtPigmentado)
{
    var table = $('#tblDetDevolucion').DataTable();
    var ee = table.rows().data().toArray();
   
    var NVtDevolucion = 0;

    $.each(ee, function (index, value) {
        var rowData = $('#tblDetDevolucion').DataTable().row(index).data();

        // recalcularSacKilDet(index, value);
        if (value.NNuIdRequisicion == IdRequisicion)
        {
            if (rowData.NNuCantDevolucion > 0)
            {
                rowData.NNuCantDevolucion = ((value.NNuPorDistribucion / 100) * NVtPigmentado).toFixed(4);
                rowData.NVtCantDevolucion = parseFloat(rowData.NNuKgCorte) + parseFloat(rowData.NNuCantDevolucion);

                NVtDevolucion += rowData.NVtCantDevolucion;
            }
        }
       //  console.log(rowData.NNuCantDevolucion);
        $('#txtNVtDevolucion').val(NVtDevolucion);
        $('#tblDetDevolucion').DataTable().row(index).data(rowData).draw();
    });

}



function LimpiaTabla()
{
    var rowData = $('#tblDetDevolucion').DataTable().data();
    let iSecMax = rowData.length;

    var data = $('#tblDetDevolucion').DataTable().rows().data();
    data.each(function (value, index) {
        var rowData = $('#tblDetDevolucion').DataTable().row(index).data();
        rowData.CantDevPig = 0;
        $('#tblDetDevolucion').DataTable().row(index).data(rowData).draw();
    });


}