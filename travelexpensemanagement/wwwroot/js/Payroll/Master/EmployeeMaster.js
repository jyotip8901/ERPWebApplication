const empdetailSequence = [
    'txtEmpCode', 'ddlTitle', 'txtFirstName', 'txtMiddleName', 'txtLastName', 'txtEmpName', 'txtFatherHusband',
    'txtDOB', 'NumAge', 'ddlGender', 'DtDOM', 'ddlMaritalStatus', 'NumContact', 'NumMobile', 'ddlBloodGroup',
    'txtReligion', 'txtEmail', 'txtPermAddress1', 'txtPermAddress2', 'txtPermAddress3', 'ddlPermCity', 'txtTemporaryAddress1', 'txtTemporaryAddress2', 'txtTemporaryAddress3', 'ddlTempCity',
    'txtSpouseName', 'txtRejoinCode', 'ddlDesignation', 'ddlPlace', 'ddlCader', 'ddlGrade', 'ddlJobResponsibility', 'ddlDepartment', 'ddlType', 'ddlIncentive', 'ddlCategoryWPlace',
    'dtJoinDate', 'dtResignDate', 'dtPermanentDate', 'txtExperience', 'ddlPfAppl', 'ddlEsiAppl', 'ddlVPFAppl', 'dtPFDate', 'dtESIDate', 'dtVPFDt', 'dtPFNo', 'dtESINo',
    'ddlOffday', 'ddlRiskZone', 'NumUAN', 'txtAadhar', 'txtDL', 'ddlShift', 'txtReferred', 'txtPAN', 'txtVoterID', 'NumCardNo', 'ddlBank', 'NumAccountNo',
    'txtAccountType', 'txtBranch', 'txtIFSC', 'ddlBankVerified', 'ddlLeaveAppl', 'ddlBonusAppl', 'ddlColonyApp', 'ddlHolidayApply', 'ddlABRY', 'NumRoomNo', 'txtRemarks'
];
const experiencesequence2 = ['TxtPreviousEmployer', 'txtAddress', 'DtJoining', 'DtResign', 'NumPeriod', 'NumLastSalary', 'txtDepartment', 'txtDesignation', 'txtJobProfile'];
const qualificationsequence2 = ['tblEmployeeExperience', 'TxtQualification', 'txtBoard', 'TxtYear', 'NumJobProfile', 'txtQualificationRemarks'];
const familysequence3 = ['TxtMember', 'NumMemAge', 'NumContactNo', 'TxtRelation', 'ddlMinor', 'TxtNominee', 'NumShare', 'TxtAddressFD', 'TxtRemarksFD'];
const relativesequence4 = ['TxtNameRD', 'DdlRelativeDepartment', 'NumContactNoRD', 'TxtRelationRD', 'TxtAddressRD', 'TxtRemarksRD'];


const allFieldIds = [
    ...empdetailSequence,
    ...experiencesequence2,
    ...qualificationsequence2,
    ...familysequence3,
    ...relativesequence4
];
let PreviousEmpCode = 0;
let MasterTblId;
let readOnly;

function getEmployeeAttachments() {
    return attachments;
}

function SaveMasterData(masterData) {
    checkExistOrNot(masterData.EmpId)
        .done(function (data) {
            if (data?.status && data?.exists) {
                toastr.warning("Duplicate Employee Code");
                return;
            }

            $.ajax({
                url: '@Url.Action("SaveOrUpdateEmployeeMast", "EmployeeMaster")',
                type: 'POST',
                contentType: 'application/json',
                data: JSON.stringify(masterData),
                success: function (response) {
                    if (response?.status) {
                        // toastr.success('Data saved successfully.');
                        showFlashMessageByKey('insert', 'success');
                        resetFields();
                        setTimeout(() => {
                            window.location.href = '/EmployeeMasterList/Index';
                        }, 1500);
                    } else {
                        toastr.error(response?.message || "Save failed. Please try again.");
                    }
                },
                error: function () {
                    toastr.error("Error occurred while saving. Please contact admin.");
                }
            });
        })
        .fail(function () {
            toastr.error("Error while checking Employee Code.");
        });
}

function EditMasterData(masterData) {
    console.log(PreviousEmpCode, masterData);
    if (PreviousEmpCode != masterData.EmpId) {
        checkExistOrNot(masterData.EmpId)
            .done(function (data) {
                if (data?.status && data?.exists) {
                    toastr.warning("Duplicate Employee ID");
                    return;
                }
                UpdateMasterData(masterData);
            })
            .fail(function () {
                toastr.error("Error while checking Employee Code.");
            });
    } else {
        UpdateMasterData(masterData);
    }
}

function UpdateMasterData(masterData) {
    $.ajax({
        url: '/EmployeeMaster/SaveOrUpdateEmployeeMast',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(masterData),
        dataType: 'json',
        success: function (response) {
            if (response?.status) {
                // toastr.success('Data updated successfully.');
                showFlashMessageByKey('update', 'success');
                resetFields();
                setTimeout(() => {
                    window.location.href = '/EmployeeMasterList/Index';
                }, 1500);
            } else {
                toastr.error("Update failed: " + (response?.message || "Unknown error."));
            }
        },
        error: function (xhr, status, error) {
            toastr.error("Data not updated: " + error);
        }
    });
}

function GetMasterDataList(MasterTblId, readOnly) {
    $.ajax({
        url: '/EmployeeMaster/GetEmpMastDetailsById',
        type: 'GET',
        data: { id: MasterTblId },
        success: function (res) {
            if (res.status) {
                fillFormFields(res.header);
                fillExperienceTable(res.experience);
                fillFamilyTable(res.family);
                fillQualificationTable(res.qualification);
                fillRelativesTable(res.relatives);
                fillAttachmentTable(res.attachments);

                if (readOnly === 'true') {
                    disableAllFields();
                    $('#DdActive').prop('disabled', true);
                    $('#chkProdIncentive, #chkMiscBenefits, #chkOtherAllow, #chkCarBenefits, #chkMobileExp, #chkRentReim, #chkTeaExp').prop('disabled', true);
                    $('.btnRemoveExperience, .btnRemoveQualification, .btnRemoveAttachment, .btnRemoveFamily, .btnRemoveRelative')
                        .prop('disabled', true);
                    $('#btn-save, #cancelBtn').hide();
                } else {
                    enableAllFields();
                    $('#DdActive').prop('disabled', false);
                    $('#chkProdIncentive, #chkMiscBenefits, #chkOtherAllow, #chkCarBenefits, #chkMobileExp, #chkRentReim, #chkTeaExp').prop('disabled', false);
                    $('.btnRemoveExperience, .btnRemoveQualification, .btnRemoveAttachment, .btnRemoveFamily, .btnRemoveRelative')
                        .prop('disabled', false);
                    $('#btn-save, #cancelBtn').show();
                }

            }
        },
        error: function () {
            toastr.error('Failed to load data.');
        }
    });
}

function resetFields() {
    empdetailSequence.forEach(id => {
        const $el = $('#' + id);
        if ($el.is('select')) {
            $el.prop('selectedIndex', 0);
        } else if ($el.is(':checkbox') || $el.is(':radio')) {
            $el.prop('checked', false);
        } else {
            $el.val('');
        }
    });
}

function enableAllFields() {
    allFieldIds.forEach(id => {
        const el = document.getElementById(id);
        if (el) el.disabled = false;
    });
}

function disableAllFields() {
    allFieldIds.forEach(id => {
        const el = document.getElementById(id);
        if (el) el.disabled = true;
    });
}

function fillFormFields(data) {
    PreviousEmpCode = data.CODE;
    document.getElementById('TxtCode').value = data.CODE;
    document.getElementById('txtEmpCode').value = data.CODE;
    document.getElementById('ddlTitle').value = data.TITLE;
    document.getElementById('txtFirstName').value = data.FIRSTNAME;
    document.getElementById('txtMiddleName').value = data.MIDDLENAME;
    document.getElementById('txtLastName').value = data.LASTNAME;
    document.getElementById('txtEmpName').value = data.NAME;
    document.getElementById('txtFatherHusband').value = data.FATHER_NAME;
    let DOB = (data.DOB).substring(0, 10);
    document.getElementById('txtDOB').value = DOB;
    document.getElementById('NumAge').value = data.AGE;
    document.getElementById('ddlGender').value = data.SEX;
    let DOM = (data.DOM).substring(0, 10);
    document.getElementById('DtDOM').value = DOM;
    document.getElementById('ddlMaritalStatus').value = data.M_STATUS;
    document.getElementById('NumContact').value = data.CONTACT;
    document.getElementById('NumMobile').value = data.MOBILE;
    document.getElementById('ddlBloodGroup').value = data.BLOOD_GROUP;
    document.getElementById('txtReligion').value = data.RELIGION;
    document.getElementById('txtEmail').value = data.EMAIL;
    document.getElementById('txtPermAddress1').value = data.PADD1;
    document.getElementById('txtPermAddress2').value = data.PADD2;
    document.getElementById('txtPermAddress3').value = data.PADD3;
    // document.getElementById('ddlPermCity').value = data.PCITY_CODE;
    GetCityList('#ddlTempCity', data.PCITY_CODE);
    GetCityList('#ddlPermCity', data.TCITY_CODE);
    document.getElementById('txtTemporaryAddress1').value = data.TADD1;
    document.getElementById('txtTemporaryAddress2').value = data.TADD2;
    document.getElementById('txtTemporaryAddress3').value = data.TADD3;
    // document.getElementById('ddlTempCity').value = data.TCITY_CODE;
    document.getElementById('txtSpouseName').value = data.SPOUSE;
    document.getElementById('txtRejoinCode').value = data.REJOIN_CODE;
    document.getElementById('ddlType').value = data.TYPE;
    // document.getElementById('ddlDesignation').value = data.DESG_CODE;
    // document.getElementById('ddlPlace').value = data.PLACE_CODE;
    // document.getElementById('ddlCader').value = data.CADER_CODE;
    // document.getElementById('ddlGrade').value = data.GRADE_CODE;
    // document.getElementById('ddlJobResponsibility').value = data.JOB_RES;
    // document.getElementById('ddlDepartment').value = data.DEPT_CODE;
    // document.getElementById('ddlIncentive').value = data.INCPLACE_CODE;
    // document.getElementById('ddlCategoryWPlace').value = data.CAT_CODE;
    GetDepartmentList('#ddlDepartment', data.DEPT_CODE);
    GetDesignationList(data.DESG_CODE);
    GetCaderList(data.CADER_CODE);
    GetGradeList(data.GRADE_CODE);
    GetJobResponsbilityList(data.JOB_RES);
    GetCategoryList(data.CAT_CODE);
    GetPlaceList('#ddlPlace', data.PLACE_CODE);
    GetPlaceList('#ddlIncentive', data.INCPLACE_CODE);

    let JoinDt = (data.JOIN_DATE).substring(0, 10);
    let ResignDt = (data.RESIGN_DATE).substring(0, 10);
    let PermanentDt = (data.PERMANENT_DATE).substring(0, 10);
    document.getElementById('dtJoinDate').value = JoinDt;
    document.getElementById('dtResignDate').value = ResignDt;
    document.getElementById('dtPermanentDate').value = PermanentDt;
    document.getElementById('txtExperience').value = data.EXPERIENCE;
    document.getElementById('ddlPfAppl').value = data.PF_APPL;
    document.getElementById('ddlEsiAppl').value = data.ESI_APPL;
    document.getElementById('ddlVPFAppl').value = data.VPF_APPL;
    let PF_DATE = (data.PF_DATE).substring(0, 10);
    let ESI_DATE = (data.ESI_DATE).substring(0, 10);
    let VPF_DATE = (data.VPF_DATE).substring(0, 10);
    document.getElementById('dtPFDate').value = PF_DATE;
    document.getElementById('dtESIDate').value = ESI_DATE;
    document.getElementById('dtVPFDt').value = VPF_DATE;
    document.getElementById('dtPFNo').value = data.PF_NO;
    document.getElementById('dtESINo').value = data.ESI_NO;
    document.getElementById('ddlOffday').value = data.OFFDAY;
    document.getElementById('ddlRiskZone').value = data.RIS_ZONE;
    document.getElementById('NumUAN').value = data.UAN;
    document.getElementById('txtAadhar').value = data.AADAR;
    document.getElementById('txtDL').value = data.DL;
    // document.getElementById('ddlShift').value = data.SHIFT;
    GetShiftList(data.SHIFT);
    document.getElementById('txtReferred').value = data.REF_BY;
    document.getElementById('txtPAN').value = data.PAN;
    document.getElementById('txtVoterID').value = data.VOTORID;
    document.getElementById('NumCardNo').value = data.CARD_NO;
    // document.getElementById('ddlBank').value = data.BANK_CODE;
    GetBankList(data.BANK_CODE);
    document.getElementById('NumAccountNo').value = data.AC_NO;
    document.getElementById('txtAccountType').value = data.AC_TYPE;
    document.getElementById('txtBranch').value = data.BRANCH;
    document.getElementById('txtIFSC').value = data.IFSC_CODE;
    document.getElementById('ddlBankVerified').value = data.BANK_VERIFY;
    document.getElementById('ddlLeaveAppl').value = data.LEAVE_APPL;
    document.getElementById('ddlBonusAppl').value = data.BONUS_APPL;
    document.getElementById('ddlColonyApp').value = data.COLONY_APPL;
    document.getElementById('ddlHolidayApply').value = data.HOLIDAY_APPL;
    document.getElementById('ddlABRY').value = data.ABRY;
    document.getElementById('NumRoomNo').value = data.ROOM_NO;
    document.getElementById('txtRemarks').value = data.REMARKS;
    setCheckboxValue('chkProdIncentive', data.CTC_PROD_INC);
    setCheckboxValue('chkOtherAllow', data.CTC_OTHER_ALLOW);
    setCheckboxValue('chkMiscBenefits', data.CTC_MISC_BENEFITS);
    setCheckboxValue('chkCarBenefits', data.CTC_CAR_BENEFITS);
    setCheckboxValue('chkRentReim', data.CTC_RENT_REIMB);
    setCheckboxValue('chkMobileExp', data.CTC_MOB_EXPS);
    setCheckboxValue('chkTeaExp', data.CTC_TEA_EXPS);
    setActiveStatus(data.ACTIVE);
}

function fillExperienceTable(data) {
    let tableBody = $('#tblEmployeeExperience tbody');
    tableBody.empty();
    console.log(data);
    if (!Array.isArray(data) || data.length === 0) {
        return;
    }
    data.forEach(item => {
        let row = `<tr>
                <td>${item.EMPLOYER}</td>
                <td>${item.ADDRESS}</td>
                <td>${item.DOJ}</td>
                <td>${item.DOR}</td>
                <td>${item.PERIOD}</td>
                <td>${item.LAST_SALARY}</td>
                <td>${item.DEPT}</td>
                <td>${item.DESG}</td>
                <td>${item.JOB_PROFILE}</td>
                <td><button class="btn btn-danger btn-sm btnRemoveExperience"><i class="fa fa-trash"></i></button></td>
            </tr>`;
        tableBody.append(row);
    });
}

function fillFamilyTable(data) {
    let tableBody = $('#tblFamilyDetails tbody');
    tableBody.empty();
    if (!Array.isArray(data) || data.length === 0) {
        return;
    }
    data.forEach(item => {
        let row = `<tr>
                <td>${item.MEMBER}</td>
                <td>${item.AGE}</td>
                <td>${item.CONTACT}</td>
                <td>${item.RELATION}</td>
                <td>${item.MINOR}</td>
                <td>${item.NOMINEE}</td>
                <td>${item.SHARE}</td>
                <td>${item.ADDRESS}</td>
                <td>${item.REMARKS}</td>
                <td><button class="btn btn-danger btn-sm btnRemoveFamily"><i class="fa fa-trash"></i></button></td>
            </tr>`;
        tableBody.append(row);
    });
}

function fillQualificationTable(data) {
    let tableBody = $('#tblQualificationDetails tbody');
    tableBody.empty();
    if (!Array.isArray(data) || data.length === 0) {
        return;
    }
    data.forEach(item => {
        let row = `<tr>
                <td>${item.DEGREE}</td>
                <td>${item.BOARD}</td>
                <td>${item.YEAR}</td>
                <td>${item.MARKS}</td>
                <td>${item.REMARKS}</td>
                <td><button class="btn btn-danger btn-sm btnRemoveQualification"><i class="fa fa-trash"></i></button></td>
            </tr>`;
        tableBody.append(row);
    });
}

function fillRelativesTable(data) {
    let tableBody = $('#tblRelativeDetails tbody');
    tableBody.empty();
    if (!Array.isArray(data) || data.length === 0) {
        return;
    }
    data.forEach(item => {
        let row = `<tr>
                <td>${item.NAME}</td>
                <td>${item.DEPT_CODE}</td>
                <td>${item.CONTACT}</td>
                <td>${item.RELATION}</td>
                <td>${item.ADDRESS}</td>
                <td>${item.REMARKS}</td>
                <td><button class="btn btn-danger btn-sm btnRemoveRelative"><i class="fa fa-trash"></i></button></td>
            </tr>`;
        tableBody.append(row);
    });
}

function fillAttachmentTable(data) {
    let tableBody = $('#tblEmployeeAttachment tbody');
    tableBody.empty();
    if (!Array.isArray(data) || data.length === 0) {
        return;
    }
    data.forEach(item => {
        let row = `<tr>
                <td>${item.FILENAME}</td>
                <td><button class="btn btn-danger btn-sm btnRemoveAttachment"><i class="fa fa-trash"></i></button></td>
            </tr>`;
        tableBody.append(row);
    });
}


async function collectFormData() {
    const fileData = await getOnlyBase64();
    var id = toNullableInt(MasterTblId);

    return {
        Code: toNullableInt($('#TxtCode').val()),
        EmpId: toNullableString($('#txtEmpCode').val()),
        Title: toNullableString($('#ddlTitle').val()),
        FirstName: toNullableString($('#txtFirstName').val()),
        MiddleName: toNullableString($('#txtMiddleName').val()),
        LastName: toNullableString($('#txtLastName').val()),
        Name: toNullableString($('#txtEmpName').val()),
        FatherName: toNullableString($('#txtFatherHusband').val()),
        Dob: toNullableDate($('#txtDOB').val()),
        Age: toNullableInt($('#NumAge').val()),
        Sex: toNullableString($('#ddlGender').val()),
        Dom: toNullableDate($('#DtDOM').val()),
        MStatus: toNullableString($('#ddlMaritalStatus').val()),
        Contact: toNullableString($('#NumContact').val()),
        Mobile: toNullableString($('#NumMobile').val()),
        BloodGroup: toNullableString($('#ddlBloodGroup').val()),
        Religion: toNullableString($('#txtReligion').val()),
        Email: toNullableString($('#txtEmail').val()),
        PAdd1: toNullableString($('#txtPermAddress1').val()),
        PAdd2: toNullableString($('#txtPermAddress2').val()),
        PAdd3: toNullableString($('#txtPermAddress3').val()),
        PCityCode: toNullableInt($('#ddlPermCity').val()),
        TAdd1: toNullableString($('#txtTemporaryAddress1').val()),
        TAdd2: toNullableString($('#txtTemporaryAddress2').val()),
        TAdd3: toNullableString($('#txtTemporaryAddress3').val()),
        TCityCode: toNullableInt($('#ddlTempCity').val()),
        Spouse: toNullableString($('#txtSpouseName').val()),
        RejoinCode: toNullableInt($('#txtRejoinCode').val()),
        DesgCode: toNullableInt($('#ddlDesignation').val()),
        PlaceCode: toNullableInt($('#ddlPlace').val()),
        CaderCode: toNullableInt($('#ddlCader').val()),
        GradeCode: toNullableInt($('#ddlGrade').val()),
        JobRes: toNullableString($('#ddlJobResponsibility').val()),
        DeptCode: toNullableInt($('#ddlDepartment').val()),
        Type: toNullableString($('#ddlType').val()),
        IncPlaceCode: toNullableInt($('#ddlIncentive').val()),
        CatCode: toNullableInt($('#ddlCategoryWPlace').val()),
        JoinDate: toNullableDate($('#dtJoinDate').val()),
        ResignDate: toNullableDate($('#dtResignDate').val()),
        PermanentDate: toNullableDate($('#dtPermanentDate').val()),
        Experience: toNullableInt($('#txtExperience').val()),
        PfAppl: toNullableString($('#ddlPfAppl').val()),
        EsiAppl: toNullableString($('#ddlEsiAppl').val()),
        VpfAppl: toNullableString($('#ddlVPFAppl').val()),
        PfDate: toNullableDate($('#dtPFDate').val()),
        EsiDate: toNullableDate($('#dtESIDate').val()),
        VpfDate: toNullableDate($('#dtVPFDt').val()),
        PfNo: toNullableString($('#dtPFNo').val()),
        EsiNo: toNullableString($('#dtESINo').val()),
        OffDay: toNullableString($('#ddlOffday').val()),
        RisZone: toNullableString($('#ddlRiskZone').val()),
        Uan: toNullableString($('#NumUAN').val()),
        Aadar: toNullableString($('#txtAadhar').val()),
        Dl: toNullableString($('#txtDL').val()),
        Shift: toNullableString($('#ddlShift').val()),
        RefBy: toNullableString($('#txtReferred').val()),
        Pan: toNullableString($('#txtPAN').val()),
        VotorId: toNullableString($('#txtVoterID').val()),
        CardNo: toNullableString($('#NumCardNo').val()),
        BankCode: toNullableInt($('#ddlBank').val()),
        AcNo: toNullableString($('#NumAccountNo').val()),
        AcType: toNullableString($('#txtAccountType').val()),
        Branch: toNullableString($('#txtBranch').val()),
        IfscCode: toNullableString($('#txtIFSC').val()),
        BankVerify: toNullableString($('#ddlBankVerified').val()),
        LeaveAppl: toNullableString($('#ddlLeaveAppl').val()),
        BonusAppl: toNullableString($('#ddlBonusAppl').val()),
        ColonyAppl: toNullableString($('#ddlColonyApp').val()),
        HolidayAppl: toNullableString($('#ddlHolidayApply').val()),
        Abry: toNullableString($('#ddlABRY').val()),
        RoomNo: toNullableString($('#NumRoomNo').val()),
        Remarks: toNullableString($('#txtRemarks').val()),
        SaveOrUpdate: (!id || id === 0) ? 'Save' : 'Update',
        // Image
        ImagePath: fileData?.fileName || null,
        ImageByteBase64: fileData?.base64 || null,

        // CTC checkboxes
        CtcProdInc: toNullableInt($('#chkProdIncentive').val()),
        CtcOtherAllow: toNullableInt($('#chkOtherAllow').val()),
        CtcMiscBenefits: toNullableInt($('#chkMiscBenefits').val()),
        CtcCarBenefits: toNullableInt($('#chkCarBenefits').val()),
        CtcRentReimb: toNullableInt($('#chkRentReim').val()),
        CtcMobExps: toNullableInt($('#chkMobileExp').val()),
        CtcTeaExps: toNullableInt($('#chkTeaExp').val()),
        active: toNullableInt($('#DdActive').val()),

        // Collections
        Experiences: getEmployeeExperiences(),
        Qualifications: getQualificationDetails(),
        Family: getFamilyDetails(),
        Relatives: getRelativeDetails(),
        Attachments: getEmployeeAttachments()
    };
}


function getOnlyBase64() {
    const fileInput = document.getElementById("fileInput");
    const file = fileInput.files[0];

    return new Promise((resolve, reject) => {
        if (file) {
            const reader = new FileReader();
            reader.onload = function (e) {
                const base64String = e.target.result.split(',')[1];
                resolve({
                    base64: base64String,
                    fileName: file.name
                });
            };
            reader.onerror = reject;
            reader.readAsDataURL(file);
        } else {
            resolve({ base64: "", fileName: "" });
        }
    });
}


function getEmployeeAttachments() {
    const attachments = [];

    $('#tblEmployeeAttachment tbody tr').each(function () {
        const base64 = $(this).data('base64');
        const fileName = $(this).data('filename');

        if (fileName && base64) {
            attachments.push({
                AttachId: null,
                FileName: fileName,
                FilePath: base64, // Or: base64.split(',')[1] for raw data
                FileBase64: base64, // If your backend uses this
                AttachDate: null,
                FileRData: null
            });
        }
    });

    return attachments;
}


function toBase64(file) {
    return new Promise((resolve, reject) => {
        const reader = new FileReader();
        reader.readAsDataURL(file);
        reader.onload = () => resolve(reader.result);
        reader.onerror = error => reject(error);
    });
}



function getEmployeeExperiences() {
    const experiences = [];

    $('#tblEmployeeExperience tbody tr').each(function () {
        const $row = $(this);
        const experience = {
            Employer: $row.find('td:eq(1)').text().trim(),
            Address: $row.find('td:eq(2)').text().trim(),
            Doj: parseDate($row.find('td:eq(3)').text().trim()),
            Dor: parseDate($row.find('td:eq(4)').text().trim()),
            Period: $row.find('td:eq(5)').text().trim(),
            LastSalary: parseIntSafe($row.find('td:eq(6)').text().trim()),
            Dept: $row.find('td:eq(7)').text().trim(),
            Desg: $row.find('td:eq(8)').text().trim(),
            JobProfile: $row.find('td:eq(9)').text().trim()
        };
        experiences.push(experience);
    });

    return experiences;
}

function getQualificationDetails() {
    const qualifications = [];

    $('#tblQualificationDetails tbody tr').each(function () {
        const $row = $(this);
        const qualification = {
            Degree: $row.find('td:eq(1)').text().trim(),
            Board: $row.find('td:eq(2)').text().trim(),
            Year: $row.find('td:eq(3)').text().trim(),
            Marks: $row.find('td:eq(4)').text().trim(),
            Remarks: $row.find('td:eq(5)').text().trim()
        };
        qualifications.push(qualification);
    });

    return qualifications;
}

function getEmployeeAttachments() {
    const attachments = [];

    $('#tblEmployeeAttachment tbody tr').each(function () {
        const $row = $(this);
        const attachment = {
            AttachId: parseIntSafe($row.find('td:eq(0)').text().trim()) || null, // if hidden code exists
            FileName: $row.find('td:eq(1)').text().trim(),
            FilePath: $row.data('filepath') || null,        // stored as data-filepath
            AttachDate: $row.data('attachdate') || null,    // optional
            FileRData: null // can't serialize byte[] from client, should be uploaded separately
        };

        attachments.push(attachment);
    });

    return attachments;
}

function getFamilyDetails() {
    const familyDetails = [];

    $('#tblFamilyDetails tbody tr').each(function () {
        const $row = $(this);

        const familyMember = {
            Member: $row.find('td:eq(1)').text().trim(),
            Age: $row.find('td:eq(2)').text().trim(),
            Contact: $row.find('td:eq(3)').text().trim(),
            Relation: $row.find('td:eq(4)').text().trim(),
            Minor: $row.find('td:eq(5)').text().trim(),
            Nominee: $row.find('td:eq(6)').text().trim(),
            Share: parseIntSafe($row.find('td:eq(7)').text().trim()) || null,
            Address: $row.find('td:eq(8)').text().trim(),
            Remarks: $row.find('td:eq(9)').text().trim()
        };

        familyDetails.push(familyMember);
    });

    return familyDetails;
}

function getRelativeDetails() {
    const relativeDetails = [];

    $('#tblRelativeDetails tbody tr').each(function () {
        const $row = $(this);

        const relative = {
            Name: $row.find('td:eq(1)').text().trim(),
            DeptCode: parseIntSafe($row.find('td:eq(2)').text().trim()) || null,
            Contact: $row.find('td:eq(3)').text().trim(),
            Relation: $row.find('td:eq(4)').text().trim(),
            Address: $row.find('td:eq(5)').text().trim(),
            Remarks: $row.find('td:eq(6)').text().trim()
        };

        relativeDetails.push(relative);
    });

    return relativeDetails;
}


function checkExistOrNot(code) {
    return $.ajax({
        url: '/EmployeeMaster/getExistOrNot',
        type: 'GET',
        dataType: 'json',
        data: { inputdata: code }
    });
}

function getQueryParam(param) {
    const urlParams = new URLSearchParams(window.location.search);
    return urlParams.get(param);
}


document.getElementById("cancelBtn").addEventListener("click", function () {
    confirmAction().then((confirmed) => {
        if (!confirmed) return;
        if (MasterTblId) {
            GetMasterDataList(MasterTblId, readOnly);
        } else {
            resetFields();
        }
    });
});


function parseIntSafe(value) {
    const parsed = parseInt(value, 10);
    return isNaN(parsed) ? null : parsed;
}

function parseFloatSafe(value) {
    const parsed = parseFloat(value);
    return isNaN(parsed) ? null : parsed;
}

function parseDecimal(value) {
    if (!value) return null;
    const cleanedValue = value.replace(/,/g, '');
    const parsed = parseFloat(cleanedValue);
    return isNaN(parsed) ? null : parsed;
}

function toNullableString(val) {
    return val?.trim() || null;
}

function toNullableInt(val) {
    const parsed = parseInt(val);
    return isNaN(parsed) ? null : parsed;
}

function toNullableDate(val) {
    const date = new Date(val);
    return isNaN(date.getTime()) ? null : val;
}

function allowOnlyNumbers(input) {
    input.value = input.value.replace(/[^\d]/g, '');
}

function parseDate(dateStr) {
    if (!dateStr) return null;
    const parts = dateStr.split(/[-\/]/);
    if (parts.length === 3) {
        let [day, month, year] = parts.map(p => parseInt(p, 10));
        if (year < 1000) year += 2000;
        return new Date(year, month - 1, day);
    }
    return null;
}

function setCheckboxValue(id, value) {
    const isChecked = value == 1;
    $('#' + id).prop('checked', isChecked).val(isChecked ? 1 : 0);
}


function setActiveStatus(input) {
    let isActive = input == 1;
    $('#DdActive').prop('checked', isActive);
    $('#DdActive').val(isActive ? 1 : 0);
    $('#statusText').text(isActive ? 'Active' : 'Inactive');
}

function GetDepartmentList(dropdownSelector, selectedvalue = null) {
    $.ajax({
        url: '@Url.Action("GetDepartmentList", "EmployeeMaster")',
        type: 'GET',
        dataType: 'json',
        success: function (response) {
            if (response.status) {
                var $DropdownId = $(dropdownSelector);
                $DropdownId.empty();
                $DropdownId.append('<option selected disabled>- Select Department -</option>');
                $.each(response.data, function (index, item) {
                    $DropdownId.append(`<option value="${item.CODE}">${item.NAME}</option>`);
                });

                if (selectedvalue && $DropdownId.find(`option[value="${selectedvalue}"]`).length > 0) {
                    $DropdownId.val(selectedvalue).trigger('change');
                } else {
                    $DropdownId.prop('selectedIndex', 0);
                }

            } else {
                toastr.error("Department  Load failed");
            }
        },
        error: function (xhr, status, error) {
            toastr.error("Department Load failed", xhr.error);
        }
    });
}

function GetDesignationList(selectedvalue = null) {
    $.ajax({
        url: '@Url.Action("GetDesignationList", "EmployeeMaster")',
        type: 'GET',
        dataType: 'json',
        success: function (response) {
            if (response.status) {
                var $DropdownId = $('#ddlDesignation');
                $DropdownId.empty();
                $DropdownId.append('<option selected disabled>- Select Designation -</option>');
                $.each(response.data, function (index, item) {
                    $DropdownId.append(`<option value="${item.CODE}">${item.NAME}</option>`);
                });

                if (selectedvalue && $DropdownId.find(`option[value="${selectedvalue}"]`).length > 0) {
                    $DropdownId.val(selectedvalue).trigger('change');
                } else {
                    $DropdownId.prop('selectedIndex', 0);
                }

            } else {
                toastr.error("Designation  Load failed");
            }
        },
        error: function (xhr, status, error) {
            toastr.error("Designation Load failed", xhr.error);
        }
    });
}

function GetCaderList(selectedvalue = null) {
    $.ajax({
        url: '@Url.Action("GetCaderList", "EmployeeMaster")',
        type: 'GET',
        dataType: 'json',
        success: function (response) {
            if (response.status) {
                var $DropdownId = $('#ddlCader');
                $DropdownId.empty();
                $DropdownId.append('<option selected disabled>- Select Cader -</option>');
                $.each(response.data, function (index, item) {
                    $DropdownId.append(`<option value="${item.CODE}">${item.NAME}</option>`);
                });

                if (selectedvalue && $DropdownId.find(`option[value="${selectedvalue}"]`).length > 0) {
                    $DropdownId.val(selectedvalue).trigger('change');
                } else {
                    $DropdownId.prop('selectedIndex', 0);
                }

            } else {
                toastr.error("Cader  Load failed");
            }
        },
        error: function (xhr, status, error) {
            toastr.error("Cader Load failed", xhr.error);
        }
    });
}

function GetGradeList(selectedvalue = null) {
    $.ajax({
        url: '@Url.Action("GetGradeList", "EmployeeMaster")',
        type: 'GET',
        dataType: 'json',
        success: function (response) {
            if (response.status) {
                var $DropdownId = $('#ddlGrade');
                $DropdownId.empty();
                $DropdownId.append('<option selected disabled>- Select Grade -</option>');
                $.each(response.data, function (index, item) {
                    $DropdownId.append(`<option value="${item.CODE}">${item.NAME}</option>`);
                });

                if (selectedvalue && $DropdownId.find(`option[value="${selectedvalue}"]`).length > 0) {
                    $DropdownId.val(selectedvalue).trigger('change');
                } else {
                    $DropdownId.prop('selectedIndex', 0);
                }

            } else {
                toastr.error("Grade  Load failed");
            }
        },
        error: function (xhr, status, error) {
            toastr.error("Grade Load failed", xhr.error);
        }
    });
}

function GetJobResponsbilityList(selectedvalue = null) {
    $.ajax({
        url: '@Url.Action("GetPlaceList", "EmployeeMaster")',
        type: 'GET',
        dataType: 'json',
        success: function (response) {
            if (response.status) {
                var $DropdownId = $('#ddlJobResponsibility');
                $DropdownId.empty();
                $DropdownId.append('<option selected disabled>- Select Job Responsibility -</option>');
                $.each(response.data, function (index, item) {
                    $DropdownId.append(`<option value="${item.CODE}">${item.NAME}</option>`);
                });

                if (selectedvalue && $DropdownId.find(`option[value="${selectedvalue}"]`).length > 0) {
                    $DropdownId.val(selectedvalue).trigger('change');
                } else {
                    $DropdownId.prop('selectedIndex', 0);
                }

            } else {
                toastr.error("Job Responsibility  Load failed");
            }
        },
        error: function (xhr, status, error) {
            toastr.error("Job Responsibility Load failed", xhr.error);
        }
    });
}

function GetCategoryList(selectedvalue = null) {
    $.ajax({
        url: '@Url.Action("GetCategoryList", "EmployeeMaster")',
        type: 'GET',
        dataType: 'json',
        success: function (response) {
            if (response.status) {
                var $DropdownId = $('#ddlCategoryWPlace');
                $DropdownId.empty();
                $DropdownId.append('<option selected disabled>- Select CategoryWPlace -</option>');
                $.each(response.data, function (index, item) {
                    $DropdownId.append(`<option value="${item.CODE}">${item.NAME}</option>`);
                });

                if (selectedvalue && $DropdownId.find(`option[value="${selectedvalue}"]`).length > 0) {
                    $DropdownId.val(selectedvalue).trigger('change');
                } else {
                    $DropdownId.prop('selectedIndex', 0);
                }

            } else {
                toastr.error("CategoryWPlace Load failed");
            }
        },
        error: function (xhr, status, error) {
            toastr.error("CategoryWPlace Load failed", xhr.error);
        }
    });
}

function GetShiftList(selectedvalue = null) {
    $.ajax({
        url: '@Url.Action("GetShiftList", "EmployeeMaster")',
        type: 'GET',
        dataType: 'json',
        success: function (response) {
            if (response.status) {
                var $DropdownId = $('#ddlShift');
                $DropdownId.empty();
                $DropdownId.append('<option selected disabled>- Select Employee -</option>');
                $.each(response.data, function (index, item) {
                    $DropdownId.append(`<option value="${item.CODE}">${item.NAME}</option>`);
                });

                if (selectedvalue && $DropdownId.find(`option[value="${selectedvalue}"]`).length > 0) {
                    $DropdownId.val(selectedvalue).trigger('change');
                } else {
                    $DropdownId.prop('selectedIndex', 0);
                }

            } else {
                toastr.error("Shif Load failed");
            }
        },
        error: function (xhr, status, error) {
            toastr.error("Employee Load failed", xhr.error);
        }
    });
}

function GetBankList(selectedvalue = null) {
    $.ajax({
        url: '@Url.Action("GetbankList", "EmployeeMaster")',
        type: 'GET',
        dataType: 'json',
        success: function (response) {
            if (response.status) {
                var $DropdownId = $('#ddlBank');
                $DropdownId.empty();
                $DropdownId.append('<option selected disabled>- Select Bank -</option>');
                $.each(response.data, function (index, item) {
                    $DropdownId.append(`<option value="${item.CODE}">${item.NAME}</option>`);
                });

                if (selectedvalue && $DropdownId.find(`option[value="${selectedvalue}"]`).length > 0) {
                    $DropdownId.val(selectedvalue).trigger('change');
                } else {
                    $DropdownId.prop('selectedIndex', 0);
                }

            } else {
                toastr.error("Bank Load failed");
            }
        },
        error: function (xhr, status, error) {
            toastr.error("Bank Load failed", xhr.error);
        }
    });
}

function GetCityList(dropdownSelector, selectedValue = null) {
    $.ajax({
        url: '@Url.Action("GetCityList", "EmployeeMaster")',
        type: 'GET',
        dataType: 'json',
        success: function (response) {
            if (response.status) {
                var $dropdown = $(dropdownSelector);
                $dropdown.empty();
                $dropdown.append('<option selected disabled>- Select City -</option>');

                $.each(response.data, function (index, item) {
                    $dropdown.append(`<option value="${item.CODE}">${item.NAME}</option>`);
                });

                if (selectedValue && $dropdown.find(`option[value="${selectedValue}"]`).length > 0) {
                    $dropdown.val(selectedValue).trigger('change');
                } else {
                    $dropdown.prop('selectedIndex', 0);
                }

            } else {
                toastr.error("City Load failed");
            }
        },
        error: function (xhr, status, error) {
            toastr.error("City Load failed", xhr.error);
        }
    });
}

function GetPlaceList(dropdownSelector, selectedvalue = null) {
    $.ajax({
        url: '@Url.Action("GetPlaceList", "EmployeeMaster")',
        type: 'GET',
        dataType: 'json',
        success: function (response) {
            if (response.status) {
                var $DropdownId = $(dropdownSelector);
                $DropdownId.empty();
                $DropdownId.append('<option selected disabled>- Select Place -</option>');
                $.each(response.data, function (index, item) {
                    $DropdownId.append(`<option value="${item.CODE}">${item.NAME}</option>`);
                });

                if (selectedvalue && $DropdownId.find(`option[value="${selectedvalue}"]`).length > 0) {
                    $DropdownId.val(selectedvalue).trigger('change');
                } else {
                    $DropdownId.prop('selectedIndex', 0);
                }

            } else {
                toastr.error("Place  Load failed");
            }
        },
        error: function (xhr, status, error) {
            toastr.error("Place Load failed", xhr.error);
        }
    });
}



$(document).ready(function () {


    GetDesignationList();
    GetCaderList();
    GetGradeList();
    GetJobResponsbilityList();
    GetCategoryList();
    GetShiftList();
    GetBankList();
    GetCityList('#ddlTempCity');
    GetCityList('#ddlPermCity');
    GetCityList();
    GetPlaceList('#ddlPlace');
    GetPlaceList('#ddlIncentive');
    GetDepartmentList('#DdlRelativeDepartment');
    GetDepartmentList('#ddlDepartment');


    setEnterKeyFocus(empdetailSequence);
    setEnterKeyFocus(experiencesequence2);
    setEnterKeyFocus(qualificationsequence2);
    setEnterKeyFocus(familysequence3);
    setEnterKeyFocus(relativesequence4);

    function setEnterKeyFocus(sequence) {
        sequence.forEach((id, index) => {
            $(`#${id}`).on('keypress', function (e) {
                if (e.key === 'Enter') {
                    e.preventDefault();
                    if (index + 1 < sequence.length) {
                        $(`#${sequence[index + 1]}`).focus();
                    }
                }
            });
        });
    }


    const MasterTblId = getQueryParam('id');
    const readOnly = getQueryParam('readOnly');

    if (MasterTblId) {
        GetMasterDataList(MasterTblId, readOnly);
    }

    $('.ctc-checkbox').on('change', function () {
        $(this).val($(this).is(':checked') ? 1 : 0);
    });
    $('#DdActive').on('change', function () {
        let isChecked = $(this).is(':checked');
        let status = isChecked ? 'Active' : 'Inactive';
        let value = isChecked ? 1 : 0;
        $('#statusText').text(status);
        $(this).val(value);
    });

    $('#btnExperience').click(function (e) {
        e.preventDefault();
        let employer = $('#TxtPreviousEmployer').val().trim();
        let address = $('#txtAddress').val().trim();
        let doj = $('#DtJoining').val().trim();
        let dor = $('#DtResign').val().trim();
        let period = $('#NumPeriod').val().trim();
        let lastSalary = $('#NumLastSalary').val().trim();
        let department = $('#txtDepartment').val().trim();
        let designation = $('#txtDesignation').val().trim();
        let jobProfile = $('#txtJobProfile').val().trim();

        if (!employer && !address && !doj && !dor && !period && !lastSalary && !department && !designation && !jobProfile) {
            alert('Please enter at least one value before adding.');
            return;
        }
        let missingFields = [];
        if (!employer) missingFields.push("Previous Employer");
        if (!department) missingFields.push("Department");
        if (!designation) missingFields.push("Designation");

        if (missingFields.length > 0) {
            alert("Please fill required fields: " + missingFields.join(", "));
            return;
        }

        let newRow = `<tr>
                <td>${employer}</td>
                <td>${address}</td>
                <td>${doj}</td>
                <td>${dor}</td>
                <td>${period}</td>
                <td>${lastSalary}</td>
                <td>${department}</td>
                <td>${designation}</td>
                <td>${jobProfile}</td>
                <td><button class="btn btn-danger btn-sm btnRemoveExperience"><i class="fa fa-trash"></i></button></td>
            </tr>`;

        $('#tblEmployeeExperience tbody').append(newRow);
        $('#TxtPreviousEmployer, #txtAddress, #DtJoining, #DtResign, #NumPeriod, #NumLastSalary, #txtDepartment, #txtDesignation, #txtJobProfile').val('');
    });

    $(document).on('click', '.btnRemoveExperience', function () {
        $(this).closest('tr').remove();
    });

    $('#btnQualification').click(function (e) {
        e.preventDefault();

        const qualification = $('#TxtQualification');
        const board = $('#txtBoard');
        const year = $('#TxtYear');
        const marksObtained = $('#NumJobProfile');
        const remarks = $('#txtQualificationRemarks');
        if (!qualification.val().trim() || !board.val().trim() || !year.val().trim()) {
            alert('Qualification, Board/University, and Year of Passing are required.');
            return;
        }
        if (!/^\d{4}$/.test(year.val().trim())) {
            alert('Year of Passing must be a valid 4-digit year.');
            return;
        }
        $('#tblQualificationDetails tbody').append(`
            <tr>
                <td>${qualification.val().trim()}</td>
                <td>${board.val().trim()}</td>
                <td>${year.val().trim()}</td>
                <td>${marksObtained.val().trim()}</td>
                <td>${remarks.val().trim()}</td>
                <td><button class="btn btn-danger btn-sm btnRemoveQualification"><i class="fa fa-trash"></i></button></td>
            </tr>`);

        $('#TxtQualification, #txtBoard, #TxtYear, #NumJobProfile, #txtQualificationRemarks').val('');
    });

    $(document).on('click', '.btnRemoveQualification', function () {
        $(this).closest('tr').remove();
    });

    $('#btnAttached').on('click', function (e) {
        e.preventDefault();

        const fileInput = $('#fileInput1')[0];
        const file = fileInput.files[0];

        if (!file) {
            alert('Please select a file to upload.');
            return;
        }

        const reader = new FileReader();
        reader.onload = function (event) {
            const base64String = event.target.result;
            const fileName = file.name;

            const newRow = $(`
                <tr>
                    <td>
                        <img src="${base64String}" style="height: 40px; width: 40px;" class="img-thumbnail me-2" />
                    </td>
                    <td>${fileName}</td>
                    <td>
                        <button class="btn btn-danger btn-sm btnRemoveAttachment">
                            <i class="fa fa-trash"></i>
                        </button>
                    </td>
                </tr>
            `);

            newRow.data('base64', base64String);
            newRow.data('filename', fileName);

            $('#tblEmployeeAttachment tbody').append(newRow);
            $('#fileInput1').val('');
        };

        reader.readAsDataURL(file);
    });


    $(document).on('click', '.btnRemoveAttachment', function () {
        $(this).closest('tr').remove();
    });

    $('#btnFamily').click(function (e) {
        e.preventDefault();
        const memberName = $('#TxtMember').val().trim();
        const age = $('#NumMemAge').val().trim();
        const contactNo = $('#NumContactNo').val().trim();
        const relation = $('#TxtRelation').val().trim();
        const isMinor = $('#ddlMinor').val().trim();
        const nominee = $('#TxtNominee').val().trim();
        const sharePercent = $('#NumShare').val().trim();
        const address = $('#TxtAddressFD').val().trim();
        const remarks = $('#TxtRemarksFD').val().trim();
        console.log(memberName, age, contactNo, relation, isMinor);
        if (!memberName || !contactNo || !relation || !nominee) {
            alert('Please fill in all required fields.');
            return;
        }
        const row = `
            <tr>
                <td>${memberName}</td>
                <td>${age}</td>
                <td>${contactNo}</td>
                <td>${relation}</td>
                <td>${isMinor}</td>
                <td>${nominee}</td>
                <td>${sharePercent}</td>
                <td>${address}</td>
                <td>${remarks}</td>
                <td><button class="btn btn-danger btn-sm btnRemoveFamily"><i class="fa fa-trash"></i></button></td>
            </tr>`;

        $('#tblFamilyDetails tbody').append(row);
        $('#TxtMember, #NumMemAge, #NumContactNo, #TxtRelation, #ddlMinor, #TxtNominee, #NumShare, #TxtAddressFD, #TxtRemarksFD').val('');
    });

    $(document).on('click', '.btnRemoveFamily', function () {
        $(this).closest('tr').remove();
    });

    $('#btnRelative').click(function (e) {
        e.preventDefault();
        const relativeName = $('#TxtNameRD').val().trim();
        const department = $('#DdlRelativeDepartment').val();
        const contactNo = $('#NumContactNoRD').val().trim();
        const relation = $('#TxtRelationRD').val().trim();
        const address = $('#TxtAddressRD').val().trim();
        const remarks = $('#TxtRemarksRD').val().trim();
        if (!relativeName || !department || !contactNo || !relation) {
            alert('Please fill in all required fields (Name, Department, Contact No., Relation).');
            return;
        }
        const newRow = `
            <tr>
                <td>${relativeName}</td>
                <td>${department}</td>
                <td>${contactNo}</td>
                <td>${relation}</td>
                <td>${address}</td>
                <td>${remarks}</td>
                <td><button class="btn btn-danger btn-sm btnRemoveRelative"><i class="fa fa-trash"></i></button></td>
            </tr>`;

        $('#tblRelativeDetails tbody').append(newRow);
        $('#TxtNameRD, #NumContactNoRD, #TxtRelationRD, #TxtAddressRD, #TxtRemarksRD').val('');
        $('#DdlRelativeDepartment').prop('selectedIndex', 0);
    });

    $(document).on('click', '.btnRemoveRelative', function () {
        $(this).closest('tr').remove();
    });

    $('#fileInput').on('change', function (e) {
        const file = e.target.files[0];
        const previewContainer = $('#preview-container');
        previewContainer.empty();

        if (file && file.type.startsWith('image/')) {
            const reader = new FileReader();
            reader.onload = function (event) {
                const img = $('<img>', {
                    src: event.target.result,
                    class: 'img-thumbnail',
                    style: 'width: 38px; height: 38px; object-fit: cover; display: inline-block;'
                });
                previewContainer.append(img);
            };
            reader.readAsDataURL(file);
        } else {
            previewContainer.html('<p class="text-danger">Please select a valid image file.</p>');
        }
    });

    $('#fileInput1').on('change', function (e) {
        const file = e.target.files[0];
        const previewContainer = $('#preview-container1');
        previewContainer.empty();

        if (file && file.type.startsWith('image/')) {
            const reader = new FileReader();
            reader.onload = function (event) {
                const img = $('<img>', {
                    src: event.target.result,
                    class: 'img-thumbnail',
                    style: 'width: 38px; height: 38px; object-fit: cover;'
                });
                previewContainer.append(img);

                // Store temporarily for use on button click
                $('#fileInput1').data('fileName', file.name);
                $('#fileInput1').data('base64', event.target.result);
            };
            reader.readAsDataURL(file);
        } else {
            previewContainer.html('<p class="text-danger">Please select a valid image file.</p>');
        }
    });

    $('#btn-save').on('click', async function (e) {
        e.preventDefault();

        // Validations
        if (!validateRequiredField('#txtEmpCode', 'Employee ID')) return;
        if (!validateRequiredField('#ddlTitle', 'Title')) return;
        if (!validateRequiredField('#txtFirstName', 'First Name')) return;
        if (!validateRequiredField('#txtEmpName', 'Full Name')) return;
        if (!validateRequiredField('#txtFatherHusband', 'Father/Husband')) return;
        if (!validateRequiredField('#txtDOB', 'Date of Birth')) return;
        if (!validateRequiredField('#ddlGender', 'Gender')) return;
        if (!validateRequiredField('#DtDOM', 'Date of Marriage')) return;
        if (!validateRequiredField('#NumContact', 'Contact No')) return;
        if (!validateRequiredField('#NumMobile', 'Mobile No')) return;
        if (!validateRequiredField('#txtPermAddress1', 'Permanent Address 1')) return;
        if (!validateRequiredField('#txtPermAddress2', 'Permanent Address 2')) return;
        if (!validateRequiredField('#ddlPermCity', 'Permanent City')) return;
        if (!validateRequiredField('#ddlDesignation', 'Designation')) return;
        if (!validateRequiredField('#ddlDepartment', 'Department')) return;
        if (!validateRequiredField('#ddlType', 'Type')) return;
        if (!validateRequiredField('#ddlCategoryWPlace', 'Category/WPlace')) return;
        if (!validateRequiredField('#dtJoinDate', 'Join Date')) return;
        if (!validateRequiredField('#txtAadhar', 'Aadhar No')) return;
        if (!validateRequiredField('#ddlShift', 'Shift')) return;
        if (!validateRequiredField('#ddlBank', 'Bank')) return;
        if (!validateRequiredField('#NumAccountNo', 'Account No')) return;
        if (!validateRequiredField('#txtBranch', 'Branch')) return;
        if (!validateRequiredField('#txtIFSC', 'IFSC Code')) return;

        const email = $('#txtEmail').val();
        if (email && !validateEmail(email)) {
            toastr.error('Please enter a valid email address.');
            return;
        }

        const contact = $('#NumContact').val();
        const mobile = $('#NumMobile').val();

        if (contact && !validatePhone(contact)) {
            toastr.error('Please enter valid 10-digit phone number.');
            return;
        }
        if (mobile && !validatePhone(mobile)) {
            toastr.error('Please enter valid 10-digit phone number.');
            return;
        }

        try {
            const masterData = await collectFormData();
            console.log(masterData, PreviousEmpCode);

            if (MasterTblId) {
                EditMasterData(masterData);
            } else {
                SaveMasterData(masterData);
            }
        } catch (error) {
            console.error('Error during form processing:', error);
            toastr.error('An error occurred while saving the data.');
        }
    });


});