
//$(document).ready(function () {

//    $("#txtSelectMotivoScraps").on("select2-selecting", function (e) {
//        document.getElementById('txtMotivoScraps').value = e.val;
//    });
//})

//$('#txtSelectMotivoScraps').select2({
//    width: '50%',
//    allowClear: true,
//    minimumInputLength: 3,
//    placeholder: "Motivo Scraps",

//    ajax: {
//        url: '/MotivoScraps/GetMotivoScrap',
//        dataType: 'json',

//        data: function (term, page) {
//            return {
//                CDsDetMotivoScrap: term, // search term
//            };
//        },
//        results: function (data, page) { // parse the results into the format expected by Select2.
//            return { results: data.items };

//        },
//        cache: true
//    },
//    dropdownCssClass: "bigdrop", // apply css that makes the dropdown taller
//    escapeMarkup: function (m) { return m; } // we do not want to escape markup since we are displaying html in results
//});
