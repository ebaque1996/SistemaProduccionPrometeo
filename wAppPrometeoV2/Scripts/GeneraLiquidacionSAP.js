    
$(document).ready(function () {
    GeneraConsultaLiquidacion();


    //$('#tblDetLiquidacionSAP').DataTable().on('select', function (e, dt, type, indexes) {
        

    //    if (type === 'row') {
    //        var table = $('#tblDetLiquidacionSAP').DataTable();

    //        var kod = table.rows(indexes).data()
    //        var data = table.rows(indexes).data().pluck('kod');


    //        kod[0].CSnCerrarOF = "";


    //        // kodorder = kod[0][0];
    //        alert('orders kod is::' + kodorder);
    //    }
    //});

    $('#btnGeneraLiquidacion').on('click', function () {

        /* Recupero el detalle de la devolución */
        var objDetLiq = new Array();
        var table = $('#tblDetLiquidacionSAP').DataTable();
        var data = table.rows('.selected').data();


        if (data.length == 0) {
            swal({
                title: "Liquidación",
                text: "No se han seleccionado datos a liquidar",
                type: "info"
            });
            return;
        }

        var tblDetLiquidacion = table.rows('.selected').data().toArray();

        $.each(tblDetLiquidacion, function (index, value) {
            var tblDetLiquidacion = {};

            tblDetLiquidacion.NNuIdLiquidacion = value.NNUNNuIdLiquidacion; 
            tblDetLiquidacion.NNuIdOF = value.NNuIdOF;
            tblDetLiquidacion.DocNum = value.DocNum; 
            tblDetLiquidacion.ItemCode = value.ItemCode; 
            tblDetLiquidacion.ItemName = value.ItemName;
            tblDetLiquidacion.NVtPesoNetoST = value.NVtPesoNetoST;
            tblDetLiquidacion.NVtPesoRealBuenas = value.NVtPesoRealBuenas; 
            tblDetLiquidacion.NNuPorVariacion = value.NNuPorVariacion;

            tblDetLiquidacion.CSnEstadoEP = value.CSnEstadoEP; 
            tblDetLiquidacion.CSnEstadoRP = value.CSnEstadoRP; 

            //tblDetLiquidacion.CSnCerrarOF = value.CSnCerrarOF;
            objDetLiq.push(tblDetLiquidacion);
           
        });
        
        var myJsonData = {
            DetLiquidacion: tblDetLiquidacion
        };
        var previousWindowKeyDown = window.onkeydown;
        
        swal({
            title: "Liquidación",
            text: "¿Desea generar la Liqudación hacia SAP?",
            type: "info",
            showCancelButton: true,
            closeOnConfirm: false,
            showLoaderOnConfirm: true
        }, function (isConfirm) {

            window.onkeydown = previousWindowKeyDown;
                
            if (isConfirm) {
                $.ajax({
                    url: "/Liquidacion/GeneraLiquidacion",
                    type: "POST",
                    data: JSON.stringify(myJsonData),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (data) {
                        if (data.bResultado) {
                            swal("Saved", data.Message, "success");
                            let baseurl = '/Liquidacion/LiquidacionSAP'
                            //nuevo();
                            window.setTimeout(function () {
                                //location.href = '@Url.Action("LiquidacionSAP", "Liquidacion")';
                                location.href = baseurl;
                            }, 1500); 
                        }
                        else {
                            swal("Cancelled", data.Message, "error");
                            GeneraConsultaLiquidacion();
                        }
                    }
                });
            }

        });
        
    });

 });


function GeneraConsultaLiquidacion()
 {
        let NNuIdOF = 0;


        //var table = $('#tblDetLiquidacionSAP').DataTable();

        $.ajax({
            type: "GET",
            url: "/Liquidacion/GetLiquidacionSAP",
            data: {
                NNuIdOF: NNuIdOF
            },
            dataType: "json",
            success: function (data) {

                if (data.bResultado) {


                    //if (data.liquidacionSAP.length > 0) {
                        //table.destroy();
                        $('#tblDetLiquidacionSAP').DataTable().destroy();

                        /*table =*/ $('#tblDetLiquidacionSAP').DataTable(
                            {
                                "autoWidth": true,
                                "scrollY": true,
                                "scrollX": true,
                                "scrollCollapse": true,
                                "paging": false,
                                "data": data.liquidacionSAP,
                                select: {
                                    style: 'multi', selector: 'td:first-child'
                                },
                                orderable: false,
                                "columns": [
                                    { "data": "NNuIdLiquidacion", "className": "NNuIdLiquidacion", "title": "Id Liquidacion" },
                                    {
                                        "title": "Id OF/ DocNumSAP",
                                        "render": function (data, type, row) {
                                            var sCad = '';
                                            sCad = row.NNuIdOF + ' / ' + row.DocNum;
                                            return sCad;
                                        }
                                    },
                                    { "data": "ItemCode", "className": "ItemCode", "title": "Código" },
                                    { "data": "ItemName", "className": "ItemName", "title": "Descripción" },
                                    { "data": "NVtPesoNetoST", "className": "NVtPesoNetoST", "title": "Peso Neto ST" },
                                    { "data": "NVtPesoRealBuenas", "className": "NVtPesoRealBuenas", "title": "Peso Bruto Real - Buenas" },
                                    { "data": "NNuPorVariacion", "className": "NNuPorVariacion", "title": "% Variación" },

                                    {
                                        "render": function (data, type, row) {
                                            if (row.CSnEstadoEP != "S") {

                                                var sCad = '';
                                                sCad = row.CSnEstadoEP;
                                                return sCad;

                                            } else {
                                                var sCad = '<i class="fa fas fa-check" aria - hidden="true" style="color:green"></i >';
                                                return sCad;

                                            }

                                        }
                                        , orderable: false, "width": "5%", "className": "text-center"

                                    },

                                    {
                                        "render": function (data, type, row) {
                                            if (row.CSnEstadoRP != "S") {

                                                var sCad = '';
                                                sCad = row.CSnEstadoRP;
                                                return sCad;

                                            } else {
                                                var sCad = '<i class="fa fas fa-check" aria - hidden="true" style="color:green"></i >';
                                                return sCad;

                                            }

                                        }
                                        , orderable: false, "width": "5%", "className": "text-center"

                                    },

                                    //Nueva columna de icono
                                    //{
                                    //    "render": function (data, type, row) {
                                    //        if (row.EsLiq < 0) {

                                    //            //var sCad = '<button type="button" class="btn btn-light btn-sm btnShowInfoReq"> ';
                                    //            var sCad = '<button type="button" class="btnShowInfoReq"> ';
                                    //            sCad = sCad + '<i class="fa fas fa-exclamation" aria - hidden="true" style="color:red" ></i >';
                                    //            sCad = sCad + '</button>';

                                    //            return sCad;
                                    //        } else {
                                    //            var sCad = '<i class="fa fas fa-check" aria - hidden="true" style="color:green"></i >';
                                    //            return sCad;
                                    //        }

                                    //    }
                                    //    , orderable: false, "width": "5%", "className": "text-center"

                                    //},

                                    //{
                                    //    title: "Cerrar OF", className: "dt-body-center",
                                    //    render: function (data, type, row) {
                                    //        var sCad = '' 
                                    //        sCad = ' <select id="e1" class="dt-select2">';
                                    //        // sCad = sCad + '<option selected value="NING"> Seleccione una Opción </option>'
                                    //        sCad = sCad + '<option value="S"> SI </option>'
                                    //        sCad = sCad + '<option  selected  value="N"> No </option>'
                                    //        sCad = sCad  + '</select>'
                                    //        return sCad; 
                                    //    }
                                    //}
                                ]
                                //, drawCallback: function () {
                                //    $('.dt-select2').select2({
                                //        width: "100%"
                                //    });

                                //    $(".dt-select2").on("change", function (row, data) {
                                //        var $row = $(this).parents("tr");
                                //        var rowData = $('#tblDetLiquidacionSAP').DataTable().row($row).data();
                                //        rowData.CSnCerrarOF = $(this).val();

                                //        // alert($(this).val());

                                //    });
                                //}

                            });
                    //}


                }
            }

        });
};
