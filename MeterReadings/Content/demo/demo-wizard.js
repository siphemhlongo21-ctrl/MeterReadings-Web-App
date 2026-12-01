
(function($) {

	$("#wizard1").steps({
	    headerTag: "h3",
	    bodyTag: "fieldset"
	});

	var form = $("#wizard2").show();
 
	form.steps({
	    headerTag: "h3",
	    bodyTag: "fieldset",
	    onStepChanging: function (event, currentIndex, newIndex)
	    {
	        // Allways allow previous action even if the current form is not valid!
	        if (currentIndex > newIndex)
	        {
	            return true;
	        }
	        // Forbid next action on "Warning" step if the user is to young
	        if (newIndex === 3 && Number($("#age-2").val()) < 18)
	        {
	            return false;
	        }
	        // Needed in some cases if the user went back (clean up)
	        if (currentIndex < newIndex)
	        {
	            // To remove error styles
	            form.find(".body:eq(" + newIndex + ") label.error").remove();
	            form.find(".body:eq(" + newIndex + ") .error").removeClass("error");
	        }
	        form.validate().settings.ignore = ":disabled,:hidden";
	        return form.valid();
	    },
	    onFinishing: function (event, currentIndex)
	    {
	        form.validate().settings.ignore = ":disabled";
	        return form.valid();
	    },
	    onFinished: function (event, currentIndex)
	    {
	        swal({   
	            	title: "Well done!",
	            	text: "You successfully completed the form wizard.",   
	            	type: "success"
	            });	
	    }
	}) .find('[name="selectType"]')
			.change(function(){
				$('#selectType').valid();
			})
			.end()
			.validate({
	    rules: {
	    	// 'userName': {
                // required: true
            // },
	        // 'password': {
                // required: true,
                // minlength: 1
            // },
            // 'confirmPassword': {
            	// required: true,
                // minlength: 1,
                // equalTo: "#password"
            // },
					// 'Pre-Paid2': {
            	// required: true
				
            // },
				// 'Pre-Paid3': {
            	// required: true
				
            // },
			// 'selectType': {
            	// required: true,
				// minlength: 1
            // },
			// 'erfNum': {
            	// required: true
				
            // },
			// 'ExtentDisc': {
            	// required: true
				
            // },
			// 'categoryTpye': {
            	// required: true
				
            // },
			// 'PhyAdress1': {
            	// required: true
				
            // },
			// 'PhyAdress2': {
            	// required: true
				
            // },
			// 'regNumberReg': {
            	// required: true
				
            // },
			// 'DoorNoOfP': {
				// required: true
			// },
				// 'popky': {
            	// required: true
				
            // },
				// 'Rates': {
            	// required: true,
				// maxlength: 8
				
            // },
			// 'mainOwner0': {
            	// required: false
				
            // },
			// 'mainIDOwner0': {
            	// required: false,
				// minlength:13,
				// maxlength:13
				
            // },
			// 'cellNumber0': {
            	// required: false,
				// minlength:10,
				// maxlength:10
            // },
			// 'houseNumber0': {
            	// required: false,
				// minlength:10,
				// maxlength:10
            // },
			// 'WorkNumber0': {
            	// required: false,
				// minlength:10,
				// maxlength:10
				
            // },
			// 'emailOwner0': {
            	// required: false,
				// email: true 
				
            // },
						// 'termsTick': {
            	// required: false
				
            // },
		// 'WaterAnum0': {
            	// required: true
				
            // },
// 'waterMNumber0': {
            	// required: true
				
            // },
// 'ElecAnum0': {
            	// required: true
				
            // },
// 'elecMNumber0': {
            	// required: true
				
            // },
// 'elecPreAnum0': {
            	// required: true
				
            // },
// 'RMSAddress': {
            	// required: false
				
            // },
// 'RMSAddress2': {
            	// required: false
				
            // },
// 'SubPost': {
            	// required: false
				
            // },
// 'postCode': {
            	// required: false
				
            // },
	// 'cus': {
            	// required: true
				
            // },
		// 'BodyCorpCheck': {
            	// required: true
				
            // },
	// 'newsubscheck': {
            	// required: true
				
            // },
			// 'SubERF': {
            	// required: true
				
            // },
	// 'Portion': {
            	// required: true
				
            // },
// 'Rem': {
            	// required: true
				
            // },
// 'Deeds_Town': {
            	// required: true
				
            // },
	// 'SimDataRadio': {
            	// required: true
				
            // },
// 'liquiDate': {
            	// required: true
				
            // },
// 'BusinessCat': {
            	// required: true
				
            // },
	// 'gender1': {
            	// required: true
				
            // },
			// 'titleChoice': {
            	// required: true
				
            // },
	// 'DeadOrAlive': {
            	// required: true
				
            // },
// 'WhatUAre': {
            	// required: true
				
            // },
	// 'Initials': {
            	// required: true
				
            // },
			// 'first_Name': {
            	// required: true
				
            // },
			// 'last_Name': {
            	// required: true
				
            // },
				// 'IDno': {
            	// required: true,
// minlength:13,
// maxlength:13
				
            // },
				// 'dob': {
            	// required: true
				
            // },
				// 'AgeOfP': {
            	// required: true
				
            // },
			// 'Passno': {
            	// required: false

				
            // },
			// 'CountIss': {
            	// required: false
				
            // },
			// 'Nation': {
            	// required: false
				
            // },
			// 'DOE': {
            	// required: false
				
            // },
			// 'ResStat': {
            	// required: false
				
            // },
			// 'CellNo': {
            	// required: false,
				// minlength:10,
				// maxlength:10

				
            // },
			// 'HomeNo': {
            	// required: false,
				// minlength:10,
				// maxlength:10
				
            // },
			// 'WorkNo': {
            	// required: false,
				// minlength:10,
				// maxlength:10
				
            // },
			// 'FaxNo': {
            	// required: false,
				// minlength:10,
				// maxlength:10
				
            // },
			// 'emailAd': {
            		// required: false,
				// email: true 
				
            // },
	// 'emailbilling': {
            	// required: false
				
            // },
			// 'AddOfP1': {
            	// required: true
				
            // },
			// 'AddOfP2': {
            	// required: true
				
            // },
			// 'subOfP': {
            	// required: true
				
            // },
			// 'PostCodeOfP': {
            	// required: true
				
            // },
// 'postalToRes': {
            	// required: false
				
            // },
// 'postOfP': {
            	// required: true
				
            // },
// 'postOfP2': {
            	// required: true
				
            // },
// 'PostsubUrb': {
            	// required: true
				
            // },
// 'PostOfPerCode': {
            	// required: true
				
            // },
	// 'DomToRes': {
            	// required: false
				
            // },
			// 'DomdoorNo': {
            	// required: true
				
            // },
			// 'DomblockComplex': {
            	// required: true
				
            // },
			// 'DomsubUrb': {
            	// required: true
				
            // },
			// 'bussTypeOfP': {
            	// required: false
				
            // },
			// 'BregNumber': {
            	// required: true
				
            // },
	// 'compNameOfB': {
            	// required: true
				
            // },
	// 'tradNameA': {
            	// required: true
				
            // },
	// 'BddsName0': {
            	// required: true
				
            // },
	// 'ddsDirectors0': {
            	// required: true,
// minlength:13,
// maxlength:13
				
            // },
	// 'BpsName0': {
            	// required: true
				
            // },
	// 'psPrimaryPart0': {
            	// required: true,
// minlength:13,
// maxlength:13
				
            // },
	// 'ptoHoldingP': {
            	// required: true
				
            // },
	// 'ptoHoldingPer': {
            	// required: true,
// minlength:13,
// maxlength:13
				
            // },
	// 'solepropName': {
            	// required: true
				
            // },
	// 'solepropID': {
            	// required: true,
// minlength:13,
// maxlength:13
				
            // },
	// 'ccPName0': {
            	// required: true
				
            // },
	// 'ccNumber0': {
            	// required: true

				
            // },
	// 'trustNam0': {
            	// required: true
				
            // },
	// 'trustNumOfP0': {
            	// required: true,
// minlength:13,
// maxlength:13
				
            // },
	// 'DeeOwnNam': {
            	// required: true
				
            // },
	// 'OwnerIdNum': {
            	// required: true,
// minlength:13,
// maxlength:13
				
            // },
			// 'SellingPrice': {
            	// required: true
            // },
            // 'acceptTerms': {
            	// required: true
            // },
			// 'acceptTerms1': {
            	// required: true
            // },
			// 'acceptTerms2': {
            	// required: true
            // },
			// 'acceptTerms3': {
            	// required: true
            // },
			// 'acceptTerms4': {
            	// required: true
            // },
			// 'acceptTerms5': {
            	// required: true
            // },
			// 'acceptTerms6': {
            	// required: true
            // },
			// 'acceptTerms7': {
            	// required: true
            // },
			// 'acceptTerms8': {
            	// required: true
            // },
			// 'acceptTerms9': {
            	// required: true
            // },
			// 'acceptTerms10': {
            	// required: true
            // },
			// 'acceptTerms11': {
            	// required: true
            // },
			// 'acceptTerms12': {
            	// required: true
            // },
			// 'acceptTerms13': {
            	// required: true
            // }
			
	    },
	    messages: {
            'acceptTerms': {
                required: 'You need to agree with our terms and conditions.'
            },
			'mainIDOwner0': {
                required: 'ID No must be 13 digits.'
            }
			
        }
	});

})(jQuery);