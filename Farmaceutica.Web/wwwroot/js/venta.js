var usu_id = $('#USU_IDx').val();
console.log("Usuario ID:", usu_id);

$(document).ready(function () {

    // ========================================================
    // Inicializar Select2
    // ========================================================
    $('#cat_id').select2();
    $('#cli_id').select2();
    $('#prod_id').select2();


    $.post("/Venta/Registrar", { usu_id: usu_id }, function (data) {
        if (data.ok) {
            console.log("ID generado:", data.id);
            $('#vent_id').val(data.id);
        } else {
            console.error(data.message);
        }
    });



    // ========================================================
    // 1️⃣ Cargar clientes al iniciar
    // ========================================================
    $.get("/Clientes/ComboClientes", function (data) {
        console.log("✅ Clientes cargados:", data);
        $('#cli_id').empty().append('<option value="0">Seleccione</option>');
        $.each(data, function (index, cliente) {
            $('#cli_id').append(
                $('<option>', {
                    value: cliente.id,
                    text: cliente.nombre
                })
            );
        });
        $('#cli_id').trigger('change.select2');
    }).fail(function (xhr, status, error) {
        console.error("❌ Error al cargar clientes:", error);
    });

    // ========================================================
    // 2️⃣ Cargar categorías al iniciar
    // ========================================================
    $.get("/Categoria/ComboCategoria", function (data) {
        console.log("✅ Categorías cargadas:", data);
        $('#cat_id').empty().append('<option value="0">Seleccione</option>');
        $.each(data, function (index, categoria) {
            $('#cat_id').append(
                $('<option>', {
                    value: categoria.id,
                    text: categoria.nombre
                })
            );
        });
        $('#cat_id').trigger('change.select2');
    }).fail(function (xhr, status, error) {
        console.error("❌ Error al cargar categorías:", error);
    });

    // ========================================================
    // 3️⃣ Cuando se selecciona un cliente, obtener sus datos
    // ========================================================
    $('#cli_id').change(function () {
        var cli_id = $(this).val();
        console.log("👤 Cliente seleccionado:", cli_id);

        if (cli_id == 0 || cli_id === null || cli_id === "") {
            $('#cli_ruc').val('');
            $('#cli_direcc').val('');
            $('#cli_correo').val('');
            $('#cli_telf').val('');
            return;
        }

        $.post("/Clientes/Mostrar", { id: cli_id }, function (data) {
            console.log("📦 Datos del cliente:", data);
            $('#cli_ruc').val(data.ruc);
            $('#cli_direcc').val(data.direccion);
            $('#cli_correo').val(data.email);
            $('#cli_telf').val(data.telefono);
        }).fail(function (xhr, status, error) {
            console.error("❌ Error al cargar cliente:", error);
            console.log(xhr.responseText);
        });
    });

    // ========================================================
    // 4️⃣ Cuando se selecciona una categoría, cargar productos
    // ========================================================
    $('#cat_id').change(function () {
        var cat_id = $(this).val();
        console.log("📂 Categoría seleccionada:", cat_id);

        if (cat_id == 0 || cat_id === null || cat_id === "") {
            $('#prod_id').empty().append('<option value="0">Seleccione</option>');
            $('#prod_id').trigger('change.select2');
            return;
        }

        // AJAX GET a /Producto/ComboProductos
        $.ajax({
            url: "/Producto/ComboProductos",
            type: "GET",
            data: { cat_id: cat_id },
            cache: false,
            dataType: "json",
            success: function (data) {
                console.log("✅ Productos recibidos:", data);
                $('#prod_id').empty().append('<option value="0">Seleccione</option>');
                $.each(data, function (index, producto) {
                    $('#prod_id').append(
                        $('<option>', {
                            value: producto.id,
                            text: producto.nombre
                        })
                    );
                });
                $('#prod_id').trigger('change.select2');
            },
            error: function (xhr, status, error) {
                console.error("❌ Error al cargar productos:", error);
                console.log("Response:", xhr.responseText);
            },
            complete: function () {
                console.log("🔄 Petición a ComboProductos completada.");
            }
        });
    });

    $('#prod_id').change(function () {
        var prod_id = $(this).val();
        if (prod_id == 0 || prod_id === null || prod_id === "") {
            // Limpiar campos si no hay selección
            $("#prod_pventa").val('');
            $("#prod_stock").val('');
            $("#und_nom").val('');
            return;
        }

        // AJAX POST a /Producto/Mostrar
        $.post("/Producto/MostrarVenta", { prod_id: prod_id }, function (data) {
            // Asegúrate de que tu backend devuelve JSON
            // Si es string, parsearlo:
            if (typeof data === "string") {
                data = JSON.parse(data);
            }
            console.log(data);

            $("#prod_pventa").val(data.precio);
            $("#prod_codigo").val(data.codigo);
            $("#prod_stock").val(data.stockLocal);
            $("#und_nom").val(data.UND_NOM);
        }).fail(function (xhr, status, error) {
            console.error("❌ Error al mostrar producto:", error);
            console.log("Response:", xhr.responseText);
        });
    });

});






$(document).on("click", "#btnagregar", function () {
    var vent_id = $("#vent_id").val();
    var prod_id = $("#prod_id").val();
    var prod_pventa = $("#prod_pventa").val();
    var detv_cant = $("#detv_cant").val();

    // 🔹 Validar campos vacíos
    if (!prod_id || !prod_pventa || !detv_cant) {
        Swal.fire({
            title: "Venta",
            text: "Tienes campos vacíos",
            icon: "error",
        });
        return;
    }

    // =====================================================
    // 1️⃣ Guardar detalle de la venta
    // =====================================================
    $.ajax({
        url: "/Venta/GuardarDetalle",
        type: "POST",
        data: {
            VentId: vent_id,
            ProdId: prod_id,
            ProdPVenta: prod_pventa,
            DetvCant: detv_cant
        },
        success: function (response) {
            console.log("✅ Detalle guardado:", response);

            // =====================================================
            // 2️⃣ Calcular subtotal, igv y total
            // =====================================================
            $.ajax({
                url: "/Venta/Calculo",
                type: "POST",
                data: { vent_id: vent_id },
                success: function (data) {
                    console.log("💰 Totales calculados:", data);
                    $("#txtsubtotal").html(data.subtotal);
                    $("#txtigv").html(data.igv);
                    $("#txttotal").html(data.total);

                },
                error: function (xhr, status, error) {
                    console.error("❌ Error al calcular totales:", error);
                    console.log("Response:", xhr.responseText);
                }
            });


            // =====================================================
            // 3️⃣ Limpiar inputs y refrescar tabla de detalles
            // =====================================================
            $("#prod_pventa").val("");
            $("#detv_cant").val("");
            listar(vent_id); // <- función que recarga la tabla de detalle
        },
        error: function (xhr, status, error) {
            console.error("❌ Error al guardar detalle:", error);
            console.log("Response:", xhr.responseText);
        }
    });
});


function listar(vent_id) {
    $('#table_data').DataTable({
        processing: true,
        serverSide: true,
        ajax: {
            url: "/Venta/ListarDetalle",
            type: "POST",
            data: { vent_id: vent_id }
        },
        destroy: true,
        responsive: true,
        info: true,
        pageLength: 10,
        order: [[0, "desc"]],
        dom: 'Bfrtip',
        buttons: [
            'copyHtml5',
            'excelHtml5',
            'csvHtml5',
        ],
        language: {
            sProcessing: "Procesando...",
            sLengthMenu: "Mostrar _MENU_ registros",
            sZeroRecords: "No se encontraron resultados",
            sEmptyTable: "Ningún dato disponible en esta tabla",
            sInfo: "Mostrando registros del _START_ al _END_ de un total de _TOTAL_ registros",
            sInfoEmpty: "Mostrando registros del 0 al 0 de un total de 0 registros",
            sInfoFiltered: "(filtrado de un total de _MAX_ registros)",
            sSearch: "Buscar:",
            oPaginate: {
                sFirst: "Primero",
                sLast: "Último",
                sNext: "Siguiente",
                sPrevious: "Anterior"
            }
        }
    });
}
