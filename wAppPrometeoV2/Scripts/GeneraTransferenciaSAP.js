$(document).ready(function () {
    GeneraConsultaTransferencia();

    $('#btnGeneraTransferencia').on('click', function () {
        GeneraTransferencia();
    });
});

function GeneraConsultaTransferencia() {
    let NNuIdOF = 0;
    
    $.ajax({
        type: "GET",
        url: "/TransferenciaProduccion/GetTransfProd",
        //data: {
        //    NNuIdOF: NNuIdOF
        //},
        dataType: "json",
        success: function (data) {

            if (data.bResultado) {

                $('#tblDetLiquidaciones').DataTable().destroy();

                $('#tblDetLiquidaciones').DataTable({
                    "autoWidth": true,
                    "scrollY": true,
                    "scrollX": true,
                    "scrollCollapse": true,
                    "ordering": false,
                    "searching": false,
                    "paging": false,
                    "data": data.listTrans,
                    select: {
                        style: 'multi', selector: 'td:first-child'
                    },
                    orderable: false,
                    "columns": [
                        { "data": "NNuIdLiquidacion", "className": "NNuIdLiquidacion", "title": "Id Liquidación" },
                        {
                            "title": "Id OF / DocNumSAP",
                            "render": function (data, type, row) {
                                var sCad = '';
                                sCad = row.NNuIdOF + ' / ' + row.DocNum;
                                //sCad = row.NNuIdOF + ' / ' + row.DocNumOF;
                                return sCad;
                            }
                        },
                        {
                            "data": "FechaLiquidacion", "className": 'text-center', "title": "Fecha Liq.", "orderable": false,
                            "render": function (data, type, row) {
                                return moment(row.FechaLiquidacion).format('YYYY-MM-DD');
                            }
                        },
                        { "data": "ItemCode", "className": "ItemCode", "title": "Código" },
                        { "data": "ItemName", "className": "ItemName", "title": "Descripción" },
                        //{ "data": "ItemCodeOF", "className": "ItemCodeOF", "title": "Código" },
                        //{ "data": "ItemNameOF", "className": "ItemNameOF", "title": "Descripción" },
                        //{ "data": "NNSaldosUnidades", "className": "text-center", "title": "Saldo Uni." },
                        { "data": "NVtUnidadesLiquidadas", "className": "text-center", "title": "Unid Liq" },
                        { "data": "NNuUnidadesPendientes", "className": "text-center", "title": "Unid Pend." },
                        { "data": "NVtUnidadesTransferidas", "className": "text-center", "title": "Unid Trans" },
                        { "data": "NNSaldosUnidades", "className": "text-center", "title": "Saldo Uni." },
                        {
                            "data": "NNuTotal", "className": 'text-center', "title": "Unid a Trans", "orderable": false
                            , "render": function (data, type, row) {
                                $('.int').inputmask({ 'alias': 'integer', rightAlign: false, 'groupSeparator': ',', 'autoGroup': true });

                                return '<input type="text" id="NNuTotal" class="form-control trackInput int" name="NNuTotal" value = "' + row.NNuTotal + '" style="max-width: 50;" autocomplete="off" />';
                            }
                        },                        
                        //{ "data": "FechaLiquidacion", "className": "FechaLiquidacion", "title": "Fecha Liq." },
                        //{ "data": "FechaLiquidacion", "className": "FechaLiquidacion", "title": "Fecha Últ Transf." },
                        //Nueva columna de icono
                        //{
                        //    "render": function (data, type, row) {
                        //        //if (row.EsLiq < 0) {
                        //        if (row.EsCerr < 0) {
                                    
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
                        //        sCad = sCad + '<option value="S"> Si </option>'
                        //        sCad = sCad + '<option  selected  value="N"> No </option>'
                        //        sCad = sCad + '</select>'
                        //        return sCad;
                        //    }
                        //}
                    ], drawCallback: function () {
                        //$('.dt-select2').select2({
                        //    width: "100%"
                        //});

                        //$(".dt-select2").on("change", function (row, data) {
                        //    var $row = $(this).parents("tr");
                        //    var rowData = $('#tblDetLiquidaciones').DataTable().row($row).data();
                        //    //rowData.CSnCerrarOF = $(this).val();
                        //    rowData.CSnCierraOF = $(this).val();
                        //});

                        $(".trackInput").on("change", function (row, data) {

                            var $row = $(this).parents("tr");
                            var rowData = $('#tblDetLiquidaciones').DataTable().row($row).data();

                            if (rowData != undefined) {
                                rowData.NNuTotal = $(this).val();
                                //var index = $('#tblDetLiquidaciones').DataTable().row($row).index();
                                //$('#tblDetLiquidaciones').DataTable().row(index).data(rowData).draw();
                            }
                        });
                    }

                });
      
            }
        }

    });
};

function GeneraTransferencia() {
    /* Recupero el detalle de la devolución */

    var listDetTrans = new Array();
    var table = $('#tblDetLiquidaciones').DataTable();
    var data = table.rows('.selected').data();
    
    if (data.length == 0) {
        swal({
            title: "Transferencia Producción",
            text: "No se han seleccionado datos a transferir",
            type: "info"
        });
        return;
    }

    var tblDetLiquidacion = table.rows('.selected').data().toArray();

    $.each(tblDetLiquidacion, function (index, value) {
        var objTrans = {};

        objTrans.NNuIdLiquidacion = value.NNuIdLiquidacion;
        objTrans.NNuIdOF = value.NNuIdOF;
        //objTrans.DocNumOF = value.DocNumOF;
        //objTrans.ItemCodeOF = value.ItemCodeOF;
        objTrans.DocNum = value.DocNum;
        objTrans.ItemCode = value.ItemCode;
        objTrans.ItemName = value.ItemName;
        objTrans.CTxObservacion = "";
        objTrans.CTxRemarks = "";
        objTrans.CCeLiquidaProduccion = "A";
        //objTrans.NNuCantTrans = value.NNuTotal;
        objTrans.NNuCantTrans = (value.NNuTotal.toString()).split(',').join('');
        //objTrans.CSnCierraOF = value.CSnCierraOF;
        objTrans.FechaLiquidacion = moment(value.FechaLiquidacion).format('YYYY-MM-DD');// value.FechaLiquidacion;
        listDetTrans.push(objTrans);

    });

    var myJsonData = {
        DetTransferencia: listDetTrans
    };
    var previousWindowKeyDown = window.onkeydown;

    swal({
        title: "Transferencia Producción",
        text: "¿Desea generar la(s) Transferencia(s) hacia SAP?",
        type: "info",
        showCancelButton: true,
        closeOnConfirm: false,
        showLoaderOnConfirm: true
    }, function (isConfirm) {

        window.onkeydown = previousWindowKeyDown;

        if (isConfirm) {
            $.ajax({
                url: "/TransferenciaProduccion/GeneraTransferencia",
                type: "POST",
                data: JSON.stringify(myJsonData),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    if (data.bResultado) {
                        swal("Saved", data.Message, "success");
                        let baseurl = '/TransferenciaProduccion/Index'
                        //nuevo();
                        window.setTimeout(function () {
                            //location.href = '@Url.Action("LiquidacionSAP", "Liquidacion")';
                            location.href = baseurl;
                        }, 1500);
                    }
                    else {
                        swal("Cancelled", data.Message, "error");
                        //GeneraConsultaTransferencia();
                    }
                }
            });
        }

    });
}

