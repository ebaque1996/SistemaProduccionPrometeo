var idCabTipoFamilia;
var descCabTipoFamilia;

$('#txtSelectTipoFamilia').change(function () {
    var dato = $('#txtSelectTipoFamilia').val();

    if (dato == null) {
        $('#txtSelectTipoFamilia').select2('val', '');
        $('#txtSelectTipoFamilia').select2('data', null);
    }

    if (dato != null && dato != "NEW") {
        var txtSelectTipoFamilia = document.getElementById("txtSelectTipoFamilia").value;

        if (txtSelectTipoFamilia != "" /*|| txtSelectTipoEmpaque != "NEW"*/) {
            GeneraDetConsulta(txtSelectTipoFamilia);
        }

    }
});

//$("#txtSelectTipoFamilia").on("select2:select", function (e) {
$("#txtSelectTipoFamilia").on("select2-selecting", function (e) {

    //if (e.params.data.id == "NEW") {
    if (e.val == "NEW") {
        var Edit = $.ajax({
            type: 'GET',
            url: "/TipoFamilia/AgregarCabeceraTipoFamilia",
            dataType: 'html',
        });

        Edit.done(function (response) {
            $('.table-placeholder5').html(response);
            $('#AddCabTipoFamilia').modal('show');
        });
    } else {
        //idCabTipoFamilia = e.params.data.id;
        //descCabTipoFamilia = e.params.data.text;
        idCabTipoFamilia = e.val;
        descCabTipoFamilia = e.object.text;
    }

});

//$('#txtSelectTipoFamilia').select2({

//    width: '80%',
//    allowClear: true,
//    placeholder: "Seleccione un registro",

//    ajax: {
//        url: '/TipoFamilia/GetTipoFamilia',
//        dataType: 'json',
//        data: function (params) {
//            var query = {
//                search: params.term,
//            }
//            return query;
//        },
//        processResults: function (data) {
//            // Transforms the top-level key of the response object from 'items' to 'results'
//            return {
//                results: data.items
//            };
//        },
//        cache: true
//    },
//    dropdownCssClass: "bigdrop", // apply css that makes the dropdown taller
//    escapeMarkup: function (m) { return m; } // we do not want to escape markup since we are displaying html in results
//});

$('#txtSelectTipoFamilia').select2({
    width: '80%', allowClear: true,
    // minimumInputLength: 3,
    placeholder: "Seleccione un registro",

    ajax: {
        url: '/TipoFamilia/GetTipoFamilia',
        dataType: 'json',

        data: function (term, page) {
            return {
                search: term, // search term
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

$('#btnAgregarDetalleTipoFamilia').on('click', function () {

    if (idCabTipoFamilia == "" || idCabTipoFamilia == null || idCabTipoFamilia == "NEW") {
        swal(
            'Error',
            "Seleccione Código de Cabecera",
            'error'
        );
        return;
    }

    var Edit = $.ajax({
        type: 'GET',
        url: "/TipoFamilia/AgregarDetalleTipoFamilia",
        data: { NNuIdTipoFamilia: idCabTipoFamilia, descCabTipoFamilia: descCabTipoFamilia },
        dataType: 'html',
    });

    Edit.done(function (response) {
        $('.table-placeholder3').html(response);
        $('#AddDetTipoFamilia').modal('show');
    });
});

$('#btnEditarCabeceraTipoFamilia').on('click', function () {

    //$("#divEditModeloEtiqueta").show();

    var NNuIdTipoFamilia = $("#txtSelectTipoFamilia").val();

    if (NNuIdTipoFamilia == "" || NNuIdTipoFamilia == null || NNuIdTipoFamilia == "NEW") {
        swal(
            'Error',
            "Seleccione Código de Cabecera",
            'error'
        );
        return;
    }

    var Edit = $.ajax({
        type: 'GET',
        url: "/TipoFamilia/EditarCabeceraTipoFamilia",
        data: { NNuIdTipoFamilia: NNuIdTipoFamilia },
        dataType: 'html'
    });

    Edit.done(function (response) {
        $('.table-placeholder6').html(response);
        $('#EditCabTipoFamilia').modal('show');
    });
});


$('#tblTipoFamilia').on('click', '.btnEditDetTipoFamilia', function () {

    var table = $('#tblTipoFamilia').DataTable();
    data = table.row($(this).parents('tr')).data();

    var NNuSecuencia = data.NNuSecuencia;

    if (idCabTipoFamilia == "" || idCabTipoFamilia == null || idCabTipoFamilia == "NEW") {
        swal(
            'Error',
            "Seleccione Código de Cabecera",
            'error'
        );
        return;
    }

    var Edit = $.ajax({
        type: 'GET',
        url: "/TipoFamilia/EditarDetalleTipoFamilia",
        data: { NNuIdTipoFamilia: idCabTipoFamilia, descCabTipoFamilia: descCabTipoFamilia, NNuSecuencia: NNuSecuencia },
        dataType: 'html',
    });

    Edit.done(function (response) {
        $('.table-placeholder4').html(response);
        $('#EditDetTipoFamilia').modal('show');
    });
});

function GeneraDetConsulta(NNuIdTipoFamilia) {

    var jsonCad = "{'NNuIdTipoFamilia':'" + NNuIdTipoFamilia + "'";
    jsonCad = jsonCad + "}";

    $.ajax({
        type: "POST",
        url: "/TipoFamilia/ConsultarTipoFamilia",
        data: jsonCad,
        contentType: "application/json; charset=utf-8",
        dataType: "json",

        error: function (xhr, result, status) {
            alert('Error ' + xhr.statusText + ' ' + xhr.responseText + ' ' + xhr.status);
        }
    }).done(function (result) {

        cargarDatos(result.items);
        
    });
}

function cargarDatos(detParametros) {

    $('#tblTipoFamilia').DataTable().destroy();
    $('#tblTipoFamilia').DataTable({
        orderable: false,
        retrieve: true,
        searching: true,
        fixedColumns: true,
        paging: true,
        "data": detParametros,
        "columns": [
            { "data": "NNuSecuencia", "className": 'NNuSecuencia', "title": "NNuSecuencia", orderable: false, "width": "5%", visible: false },
            { "data": "CCiDetTipoFamilia", "className": 'CCiDetTipoFamilia', "title": "Código", orderable: false, "width": "5%" },
            { "data": "ItemCode", "className": 'ItemCode', "title": "ItemCode", orderable: false, "width": "5%" },
            { "data": "ItemName", "className": 'ItemName', "title": "ItemName", orderable: false, "width": "5%" },
            
            { "data": "CCeDetTipoFamilia", "className": 'CCeDetTipoFamilia', "title": "Estado", orderable: false, "width": "5%" },
            {
                "render": function (data, type, row) {
                    var sCad = '<button type="button" class="btn btn-info btn-sm btnEditDetTipoFamilia" title="Editar"> ';
                    sCad = sCad + '<i class="fa fas fa-edit" aria - hidden="true" ></i >';
                    sCad = sCad + '</button>';
                    return sCad;
                    
                }
                , orderable: false, "width": "2%", className: "text-center"
            }
        ]
    });

}