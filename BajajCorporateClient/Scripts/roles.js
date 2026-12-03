
$(() => {

    let tablebody = $("#RoleTable");

    let apiUrl = "https://localhost:7180/api/v1/Roles";

    (async () => {

        try {
            let response = await fetch(apiUrl);
            let roles = await response.json();

            for (const role of roles) {

                var row = `<tr>
                    <td>${role.roleId}</td>
                    <td>${role.roleName}</td>
                    <td>${role.description}</td>
                </tr>`;

                tablebody.append(row);
            }
        }
        catch (error) {
            console.log("Error:", error);
        }

    })();

});
