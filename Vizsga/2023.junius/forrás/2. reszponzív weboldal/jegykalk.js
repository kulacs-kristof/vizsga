function kalkulal(){
    var nev = document.getElementById("nevInput").value;
    var email = document.getElementById("emailInput").value;
    var adatvedelmi = document.getElementById("szerzodes").checked;
    var szektor = document.getElementById("typeInput").value;
    var szemelyek = document.getElementById("szemelyek").value;
    var osszeg = document.getElementById("osszeg");

    if(nev == "" || email == "" || !adatvedelmi){
        alert("A név és e-mail mező kitöltése,valamint az adatvédelmi tájékoztató elfogadása kötelező!");
        return;
    }
    else{
        if(szektor == 1){
            osszeg.innerHTML = 250000*szemelyek + "Ft"
        }
        if(szektor == 2){
            osszeg.innerHTML = 225000*szemelyek + "Ft"
        }
        if(szektor == 3){
            osszeg.innerHTML = 200000*szemelyek + "Ft"
        }
        if(szektor == 4){
            osszeg.innerHTML = 175000*szemelyek + "Ft"
        }
        if(szektor == 5){
            osszeg.innerHTML = 150000*szemelyek + "Ft"
        }
        if(szektor == 6){
            osszeg.innerHTML = 125000*szemelyek + "Ft"
        }
        if(szektor == 7){
            osszeg.innerHTML = 100000*szemelyek + "Ft"
        }
    }
}