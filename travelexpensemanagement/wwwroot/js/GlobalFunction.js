const MessageStore = {
    insert: '✅ Data inserted successfully!',
    update: '✅ Data updated successfully!',
    delete: '🗑️ Data deleted successfully!',
    error: '❌ An error occurred. Please try again.',
    warning: '⚠️ Please check your inputs.',
    info: 'ℹ️ Just so you know...'
};

function validateEmail(email) {
    const regex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    return regex.test(email);
}
 
function validatePhone(phone) {
    const regex = /^\d{10}$/;
    return regex.test(phone);
}
function validateRequiredField(selector, fieldName) {
    const $field = $(selector);
    const value = $field.val()?.trim();

    if (!value) {
        toastr.warning(`${fieldName} is required`);
        $field.focus();
        return false;
    }
    return true;
}
function showFlashMessageByKey(key, type = 'success') {
    const message = MessageStore[key];
    if (message) {
        localStorage.setItem('flashMessage', JSON.stringify({ message, type }));
    }
}
function validateForm(formSelector) {
    console.log("Validating form...");
    let isValid = true;
    $(formSelector).find('.error-message').remove();
    $(formSelector).find('[data-required="true"]').css("border", "");

    const requiredFields = $(formSelector).find('[data-required="true"]');
    for (let i = 0; i < requiredFields.length; i++) {
        const field = $(requiredFields[i]);
        let value = field.val();
        if (typeof value === "string") {
            value = value.trim();
        }

        const errorMsg = field.data("error") || "This field is required";

        if (!value) {
            field.focus().css("border", "1px solid red");
            showError(field, errorMsg);
            isValid = false;
            break;
        }
    }

    $(formSelector).find('[data-validate="email"]').each(function () {
        const email = $(this).val().trim();
        if (email && !validateEmail(email)) {
            isValid = false;
            showError($(this), $(this).data("error") || "Invalid email address");
        }
    });

    $(formSelector).find('[data-validate="phone"]').each(function () {
        const phone = $(this).val().trim();
        if (phone && !validatePhone(phone)) {
            isValid = false;
            showError($(this), $(this).data("error") || "Invalid phone number");
        }
    });

    return isValid;
}
function showError(element, message) {
    element.after(`<span class="error-message" style="color:red;font-size:12px;">${message}</span>`);
}

function showDocumentPopupjQuery(data, docCode) {
    if (!data || !Array.isArray(data) || data.length === 0) {
        toastr.error("No data to show");
        return;
    }
    console.log(data);
    const existingModal = document.getElementById("dynamicDocModal");
    if (existingModal) existingModal.remove();
    const tableRows = data.map(row => `
        <tr>
            <td>${row.Doc_code || ''}</td>
            <td>${row.UUser || ''}</td>
            <td>${row.UDATE || ''}</td>
            <td>${row.EUSER || ''}</td>
            <td>${row.EDATE || ''}</td>
            <td></td>
            <td></td>
            <td></td>
            <td>${row.WSID || ''}</td>
            <td>${row.LIP || ''}</td>
            <td>${row.LID || ''}</td>
        </tr>
    `).join('');

    const modalHTML = `
    <div class="modal fade" id="dynamicDocModal" tabindex="-1" aria-labelledby="docModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">
                <div class="popup-header p-3 border-bottom">
                    <h5 class="popup-title" id="docModalLabel">Document Details for ${data[0]?.uUser || 'Unknown User'}</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close">x</button>
                </div>
                <div class="popup-card p-3">
                    <div class="table-responsive">
                        <table id="tblApprovalStageMaster" class="table table-bordered">
                            <thead class="table-head">
                                <tr>
                                    <th>Doc id</th>
                                    <th>Created By</th>
                                    <th>Created On</th>
                                    <th>Last Modified By</th>
                                    <th>Last Modified On</th>
                                    <th>Status</th>
                                    <th>Approved By</th>
                                    <th>Approved On</th>
                                    <th>Last PC Name</th>
                                    <th>Last N-Compid</th>
                                    <th>Last Login By</th>
                                </tr>
                            </thead>
                            <tbody>${tableRows}</tbody>
                        </table>
                    </div>
                </div>
            </div>
        </div>
    </div>`;

    document.body.insertAdjacentHTML('beforeend', modalHTML);
    const modal = new bootstrap.Modal(document.getElementById('dynamicDocModal'));
    modal.show();
}

function confirmAction(message = "Are you sure you want to delete this item group?", yesText = "Yes", noText = "No") {
    return Swal.fire({
        title: '<strong>Confirm Delete</strong>',
        html: `
            <div style="margin-bottom: 10px;">
                <div style="background: #ffe5e5; display: inline-block; border-radius: 10px; padding: 10px;">
                    <i class="fa fa-trash" aria-hidden="true" style="color:red;"></i>
                </div>
            </div>
            <div style="color: #555; font-size: 14px;">
                ${message}
            </div>
        `,
        showCancelButton: true,
        confirmButtonText: yesText,
        cancelButtonText: noText,
        confirmButtonColor: '#d33',
        cancelButtonColor: '#aaa',
        buttonsStyling: false,
        reverseButtons: true,
        focusCancel: true,
        customClass: {
            popup: 'custom-swal-spacing',
            confirmButton: 'btn btn-secondary',
            cancelButton: 'btn btn-danger'
        }
    }).then(result => result.isConfirmed);
}

