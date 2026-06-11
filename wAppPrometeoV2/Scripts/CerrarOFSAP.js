$(document).ready(function () {

    //GeneraConsultaOF();

    $("#txtSelectMaquina").on("select2-selecting", function (e) {
        document.getElementById('txtMaquina').value = e.val;
    });

    $('#txtSelectMaquina').on("change", function (e) {

        //var table = $('#tblDetOF').DataTable();
        //$('#tblDetOF').clear().draw();

        

        if (e.val == "") {
            $("#txtSelectMaquina").select2("val", "");
            document.getElementById('txtMaquina').value = null;
            //document.getElementById('txtMaquina2').value = null;
            var table = $('#tblDetOF').DataTable();
            table.clear().draw();
        } else {
            $('#tblDetOF').DataTable().destroy();
            GeneraConsultaOF(document.getElementById('txtMaquina').value);
        }
    });

    $('#txtSelectMaquina').select2({
        width: '50%',
        allowClear: true,
        minimumInputLength: 3,
        placeholder: "Máquina",

        ajax: {
            //url: '/OrdenFabricacion/GetMaquinaCrearOF',
            url: '/OrdenFabricacion/GetMaquinaEditarOF',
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
    
    $('#btnCerrarOF').on('click', function () {

        /* Recupero el detalle de la devolución */
        var objDetLiq = new Array();
        var table = $('#tblDetOF').DataTable();
        var data = table.rows('.selected').data();


        if (data.length == 0) {
            swal({
                title: "Orden de Fabricación",
                text: "No se han seleccionado órdenes de fabricación a cerrar",
                type: "info"
            });
            return;
        }

        //var tblDetLiquidacion = table.rows('.selected').data().toArray();
        var tblDetOF = table.rows('.selected').data().toArray();

        //$.each(tblDetLiquidacion, function (index, value) {
        //    var tblDetLiquidacion = {};

        //    tblDetLiquidacion.NNuIdLiquidacion = value.NNUNNuIdLiquidacion;
        //    tblDetLiquidacion.NNuIdOF = value.NNuIdOF;
        //    tblDetLiquidacion.DocNum = value.DocNum;
        //    tblDetLiquidacion.ItemCode = value.ItemCode;
        //    tblDetLiquidacion.ItemName = value.ItemName;
        //    tblDetLiquidacion.NVtPesoNetoST = value.NVtPesoNetoST;
        //    tblDetLiquidacion.NVtPesoRealBuenas = value.NVtPesoRealBuenas;
        //    tblDetLiquidacion.NNuPorVariacion = value.NNuPorVariacion;
        //    //tblDetLiquidacion.CSnCerrarOF = value.CSnCerrarOF;
        //    objDetLiq.push(tblDetLiquidacion);

        //});

        var myJsonData = {
            DetOrdenFabricacion: tblDetOF
        };
        var previousWindowKeyDown = window.onkeydown;

        swal({
            title: "Orden de Fabricación",
            text: "¿Desea cerrar las órdenes de fabricación seleccionadas en Sap?",
            type: "info",
            showCancelButton: true,
            closeOnConfirm: false,
            showLoaderOnConfirm: true
        }, function (isConfirm) {

            window.onkeydown = previousWindowKeyDown;

            if (isConfirm) {
                $.ajax({
                    url: "/OrdenFabricacion/CerrarOFSap",
                    type: "POST",
                    data: JSON.stringify(myJsonData),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (data) {
                        if (data.bResultado) {
                            swal("Saved", data.Message, "success");
                            let baseurl = '/OrdenFabricacion/CerrarOrdenFabricacionSAP'
                            //nuevo();
                            window.setTimeout(function () {
                                //location.href = '@Url.Action("LiquidacionSAP", "Liquidacion")';
                                location.href = baseurl;
                            }, 1500);
                        }
                        else {
                            swal("Cancelled", data.Message, "error");
                            GeneraConsultaOF(document.getElementById('txtMaquina').value);
                        }
                    }
                });
            }

        });

    });

});

function GeneraConsultaOF(txtMaquina) {
    let NNuIdOF = 0;

    $.ajax({
        type: "GET",
        url: "/OrdenFabricacion/GetOFPorCerrar",
        data: {
            txtMaquina: txtMaquina
        },
        dataType: "json",
        success: function (data) {

            if (data.bResultado) {
                
                $('#tblDetOF').DataTable().destroy();

                $('#tblDetOF').DataTable(
                {
                    "autoWidth": true,
                    "scrollY": true,
                    "scrollX": true,
                    "scrollCollapse": true,
                    "paging": false,
                    "data": data.ofPorCerrar,
                    select: {
                        style: 'multi', selector: 'td:first-child'
                    },
                    orderable: false,
                        "columns": [
                        //{ "data": "DocEntry", "className": "DocEntry", "title": "DocEntry", "visible": false },
                        {
                            "title": "Id OF/ DocNumSAP",
                            "render": function (data, type, row) {
                                var sCad = '';
                                sCad = row.NNuIdOF + ' / ' + row.DocNum;
                                return sCad;
                            }
                        },
                            { "data": "CCiArticulo", "className": "CCiArticulo", "title": "Código" },
                            { "data": "CDsArticulo", "className": "CDsArticulo", "title": "Descripción" },
                            
                        //Nueva columna de icono
                        {
                            "render": function (data, type, row) {
                                if (row.EsCerr < 0) {
                                    var sCad = '<button type="button" class="btnShowInfoReq"> ';
                                    sCad = sCad + '<i class="fa fas fa-exclamation" aria - hidden="true" style="color:red" ></i >';
                                    sCad = sCad + '</button>';

                                    return sCad;
                                } else {
                                    var sCad = '<i class="fa fas fa-check" aria - hidden="true" style="color:green"></i >';
                                    return sCad;
                                }

                            }
                            , orderable: false, "width": "5%", "className": "text-center"

                        },
                        
                    ]
                   
                });

            }
        }

    });
};