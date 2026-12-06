
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180065030(undefined8 param_1,undefined4 *param_2)

{
  char cVar1;
  undefined8 uVar2;
  undefined1 auStack_68 [32];
  undefined4 local_48;
  undefined8 *local_40;
  undefined8 local_38;
  void *local_30 [3];
  ulonglong local_18;
  ulonglong local_10;
  
  local_38 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_68;
  if (PTR_FUN_1802a6258 != (undefined *)0x0) {
    (*(code *)PTR_FUN_1802a6258)(0xd,param_2,DAT_1802b2180);
  }
  cVar1 = FUN_18001dbc0(1);
  if (cVar1 != '\0') {
    local_40 = (undefined8 *)FUN_18008f870(local_30,*param_2);
    if (0xf < (ulonglong)local_40[3]) {
      local_40 = (undefined8 *)*local_40;
    }
    uVar2 = FUN_18001db50();
    local_48 = 0x1a83;
    FUN_180015b40(uVar2,1,"[%s@%d] Report EVENT_EXPORT_PROCEDURE_FINISHED, error code=%s",
                  "CControlDelegate::NotifyExportProcedureFinishEvent");
    if (0xf < local_18) {
      operator_delete(local_30[0]);
    }
  }
  return;
}

