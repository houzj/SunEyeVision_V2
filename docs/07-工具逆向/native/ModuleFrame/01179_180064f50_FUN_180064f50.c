
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180064f50(undefined8 param_1,undefined4 param_2)

{
  char cVar1;
  undefined8 uVar2;
  undefined1 auStack_188 [32];
  undefined4 local_168;
  undefined8 *local_160;
  undefined8 local_158;
  void *local_150 [3];
  ulonglong local_138;
  undefined4 local_128;
  undefined1 local_124 [268];
  ulonglong local_18;
  
  local_158 = 0xfffffffffffffffe;
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_188;
  memset(local_124,0,0x100);
  local_128 = param_2;
  if (PTR_FUN_1802a6258 != (undefined *)0x0) {
    (*(code *)PTR_FUN_1802a6258)(0xc,&local_128,DAT_1802b2180);
  }
  cVar1 = FUN_18001dbc0(1);
  if (cVar1 != '\0') {
    local_160 = (undefined8 *)FUN_18008f870(local_150,param_2);
    if (0xf < (ulonglong)local_160[3]) {
      local_160 = (undefined8 *)*local_160;
    }
    uVar2 = FUN_18001db50();
    local_168 = 0x1a7c;
    FUN_180015b40(uVar2,1,"[%s@%d] Report EVENT_IMPORT_PROCEDURE_FINISHED, error code=%s",
                  "CControlDelegate::NotifyImportProcedureFinishEvent");
    if (0xf < local_138) {
      operator_delete(local_150[0]);
    }
  }
  return;
}

