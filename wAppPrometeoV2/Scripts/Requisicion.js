$("#txtSelectOFArt").on("select2-selecting", function (e) { document.getElementById('txtOFArt').value = e.val; });
$("#txtSelectFam").on("select2-selecting", function (e) { document.getElementById('txtFam').value = e.val; });
$("#txtSelectArticulo").on("select2-selecting", function (e) { document.getElementById('txtArticuloS').value = e.val; });

$('#txtSelectOFArt').select2({
    width: '100%',
    allowClear: true,
    // minimumInputLength: 3,
    placeholder: "OF Sap | Artículo",

    ajax: {
        url: '/Requisicion/GetOFs',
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

$('#txtSelectFam').select2({
    width: '100%',
    allowClear: true,
    // minimumInputLength: 3,
    placeholder: "Familia",

    ajax: {
        url: '/Requisicion/GetFamilias',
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

$('#txtSelectArticulo').select2({
    width: '100%',
    allowClear: true,
    // minimumInputLength: 3,
    placeholder: "Articulo | Stock | Comp | Disp",

    ajax: {
        url: '/Requisicion/GetArticulos',
        dataType: 'json',

        data: function (term, page) {
            return {
                q: term, familias: document.getElementById('txtFam').value // search term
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
    if ($(txtSelectOFArt).select2('data') != null) {
        $.ajax({
            type: "GET",
            url: "/Requisicion/GetDatosInf",
            data: { idof: document.getElementById('txtOFArt').value },
            dataType: "json",
            success: function (data) {
                $("#txtDescArt").val(data.itemname);
                $("#txtItemCode").val(data.itemcode);
                $("#txtOFSAP").val(data.ofsap);
                $("#txtArticulo").val(data.item);
                $("#txtMaquina").val(data.maquina);
                $("#txtLinea").val(data.grupoart);
                $("#txtPesNtSt").val(data.pesoNtST);
                $("#txtPesBrSt").val(data.pesoBrST);
                $("#txtPesNtAc").val(data.pesoNtAct);
                $("#txtPesBrAc").val(data.pesoBrAct);
                $("#txtCicloAct").val(data.cicloAct);
                $("#txtCicloSt").val(data.cicloSt);
                $("#txtProdDia").val(data.prodDia);
                $("#txtKgDia").val(data.kgDia);
                $("#txtCantPlan").val(data.catplan);
                $("#txtCantFalt").val(data.catfal);
                $("#txtKgPlan").val(data.catplan * data.pesoBrST);
                $("#txtKgFal").val(data.catfal * data.pesoBrAct);
                $("#txtDiasFalt").val(data.diasprodfal);
                $("#txtHorasFalt").val(data.horasprodfal);
            }
        });
    } else {
        document.getElementById('txtOFArt').value = null;
        $("#txtDescArt").val("");
        $("#txtItemCode").val("");
        $("#txtOFSAP").val("");
        $("#txtArticulo").val("");
        $("#txtMaquina").val("");
        $("#txtLinea").val("");
        $("#txtPesNtSt").val("");
        $("#txtPesBrSt").val("");
        $("#txtPesNtAc").val("");
        $("#txtPesBrAc").val("");
        $("#txtCicloAct").val("");
        $("#txtCicloSt").val("");
        $("#txtProdDia").val("");
        $("#txtKgDia").val("");
        $("#txtCantPlan").val("");
        $("#txtCantFalt").val("");
        $("#txtDiasFalt").val("");
        $("#txtHorasFalt").val("");
    }

});

$('#txtSelectArticulo').on("change", function (e) {
    if ($(txtSelectArticulo).select2('data') != null) {
        $.ajax({
            type: "GET",
            url: "/Requisicion/GetBodega",
            data: { ItemCode: document.getElementById('txtArticuloS').value },
            dataType: "json",
            success: function (data) {
                $("#txtWHOr").val(data.idBod);
            }
        });
    } else {
        document.getElementById('txtArticuloS').value = null;
        $("#txtWHOr").val("");
    }
});

$('#txtSelectFam').on("change", function (e) {
    if ($(txtSelectFam).select2('data') == null) {
        document.getElementById('txtFam').value = null;
    }

    document.getElementById('txtArticuloS').value = null;
    $('#txtSelectArticulo').select2('data', null);
});

