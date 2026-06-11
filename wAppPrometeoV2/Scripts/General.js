
function get(id) {
    return document.getElementById(id).value;
}

function set(id, valor) {
    document.getElementById(id).value = valor;
}

function readCookie(name) {
    var nameEQ = name + "=", ca = document.cookie.split(';'), i = 0, c;
    for (; i < ca.length; i++) {
        c = ca[i];
        while (c[0] == ' ') c = c.substring(1);
        if (c.indexOf(nameEQ) == 0) return c.substring(nameEQ.length);
    }
    return null;
}

function setCookie(cname, cvalue, exdays) {
    var d = new Date();
    if (exdays > 0) {
        d.setTime(d.getTime() + (exdays * 24 * 60 * 60 * 1000));
        var expires = "expires=" + d.toUTCString();
        document.cookie = cname + "=" + cvalue + "; " + expires;
    }
    else {
        document.cookie = cname + "=" + cvalue;
    }
}

function count_it() {
    var el_t = document.getElementById('txtComentarios');
    var length = el_t.getAttribute("maxlength");
    var el_c = document.getElementById('count');
    el_c.innerHTML = length;

    el_t.onkeyup = function () {
        document.getElementById('count').innerHTML = (length - this.value.length);
    };
}


function count_it(txtComentarios) {
    var el_t = txtComentarios;
    var length = el_t.getAttribute("maxlength");
    var el_c = document.getElementById('count');
    el_c.innerHTML = length;

    el_t.onkeyup = function () {
        document.getElementById('count').innerHTML = (length - this.value.length);
    };
}

