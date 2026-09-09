 function Login(){
    usuario = {
        email: document.getElementById('email').value,
        senha: document.getElementById('senha').value
    }

    const reposta = fetch('php/login.php', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(usuario)
    });
 }

 function cadastroLogin(){
    Usuario = {
        
    }
 }