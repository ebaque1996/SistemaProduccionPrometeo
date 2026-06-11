$(document).ready(function () {

    document.getElementById("divErrors").style.display = "none";

    


});
function myFunction() {
    var x = document.getElementById("divErrors");
    if (x.style.display === "none") {
        x.style.display = "block";
     
    } else {
        x.style.display = "none";
    }
}



function showFile() {
    let fileType = file.type; //getting selected file type
    let validExtensions = ["image/jpeg", "image/jpg", "image/png"]; //adding some valid image extensions in array
    if (validExtensions.includes(fileType)) { //if user selected file is an image file
        let fileReader = new FileReader(); //creating new FileReader object
        fileReader.onload = () => {
            let fileURL = fileReader.result; //passing user file source in fileURL variable
            // UNCOMMENT THIS BELOW LINE. I GOT AN ERROR WHILE UPLOADING THIS POST SO I COMMENTED IT
            // let imgTag = `<img src="${fileURL}" alt="image">`; //creating an img tag and passing user selected file source inside src attribute
            dropArea.innerHTML = imgTag; //adding that created img tag inside dropArea container
        }
        fileReader.readAsDataURL(file);
    } else {
        alert("This is not an Image File!");
        dropArea.classList.remove("active");
        dragText.textContent = "Drag & Drop to Upload File";
    }
}



$(document).on('click', '#btnUpload', function () {
    if (window.FormData !== undefined) {
        var fileUpload = $("#file").get(0);
        if ($("#file").get(0).files.length == 0) {
            toastr.error("Please upload the file");
            return;
        }
        var files = fileUpload.files;
        var fileData = new FormData();
        for (var i = 0; i < files.length; i++) {
            fileData.append(files[i].name, files[i]);
        }

        $.ajax({
            url: '/OrdenFabricacion/SaveExcel',
            type: "POST",
            contentType: false,
            processData: false,
            data: fileData,
            success: function (result) {
                // hideLoader();

                //var ul = document.getElementById('listitems');
                //var li = document.createElement('li');
                //var item = document.getElementById('item');
                document.getElementById("btnGeneraOF2").disabled = false;

                if (result.bError == false) {
                    document.getElementById("divErrors").style.display = "block";
                    document.getElementById("btnGeneraOF2").disabled = true;

                    var ul = $('<ul></ul>');
                    ul.append($(`<li><strong><a href="#bannerformmodal" data-toggle="modal" data-target="#bannerformmodal" id="optErrores"> Existen inconsistencias en el archivo seleccionado</a></strong></li>`));
                    $('#divErrors').html(ul);


                    $('#bannerformmodal > .modal-body').css({ width: 'auto', height: 'auto', 'max-height': '100%' });
                    $("#tblErrores").DataTable(
                        {
                            orderable: false,
                            ordering: false,
                            retrieve: false,
                            searching: false,
                            scrollY: true,
                            scrollX: true,
                            scrollCollapse: false,
                            fixedColumns: true,
                            paging: true,
                            info: false,
                            lengthChange: false,

                            "data": result.ErrorData,
                            "columns": [
                                {
                                    "data": "NNuSecuencia", "className": 'NNuSecuencia', "title": "No."
                                    , orderable: false, "width": "5%", "className": "text-center",
                                }, 
                                {
                                    "data": "Mensaje", "className": 'Mensaje', "title": "Descripción"
                                    , orderable: false, "width": "5%", "className": "text-center"
                                }
                             ]
                        });
                }

                else {
                    var ul = $('<ul></ul>');
                    ul.append($(`<li><strong><a href="#" id="optErrores"> Datos importados correctamente! </a></strong></li>`));
                    $('#divErrors').html(ul);
                }

                //$.each(result.ErrorData)
                //{ }

               




            },
            error: function (err) {
                // hideLoader();
                // toastr.error("Something went wrong.Please contact administrator");
                toastr.error(err.MsjError);
            }
        });
    } else {
        toastr.error("El archivo, no es compatible con el navegador");
    }

});

