
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18004ee90(longlong param_1,undefined8 *param_2,undefined4 param_3,int param_4)

{
  char cVar1;
  undefined8 uVar2;
  undefined1 auStack_1e8 [32];
  undefined8 *local_1c8;
  undefined8 *local_1c0;
  undefined4 local_1b8;
  undefined8 *local_1b0;
  undefined8 local_1a8;
  void *local_1a0 [3];
  ulonglong local_188;
  undefined4 local_178;
  char local_174 [64];
  int local_134;
  ulonglong local_28;
  
  local_1a8 = 0xfffffffffffffffe;
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_1e8;
  if ((*(char *)(param_1 + 0x48) == '\0') || (param_4 != 0)) {
    local_178 = 0;
    memset(local_174,0,0x144);
    local_1c8 = param_2;
    if (0xf < (ulonglong)param_2[3]) {
      local_1c8 = (undefined8 *)*param_2;
    }
    _snprintf_s(local_174,0x40,0xffffffffffffffff,"%s");
    local_178 = param_3;
    local_134 = param_4;
    if (PTR_FUN_1802a6258 != (undefined *)0x0) {
      (*(code *)PTR_FUN_1802a6258)(3,&local_178,DAT_1802b2180);
    }
    cVar1 = FUN_18001dbc0(1);
    if (cVar1 != '\0') {
      local_1b0 = (undefined8 *)FUN_18008f870(local_1a0,param_4);
      if (0xf < (ulonglong)local_1b0[3]) {
        local_1b0 = (undefined8 *)*local_1b0;
      }
      if (0xf < (ulonglong)param_2[3]) {
        param_2 = (undefined8 *)*param_2;
      }
      uVar2 = FUN_18001db50();
      local_1c8 = (undefined8 *)CONCAT44(local_1c8._4_4_,0xc4f);
      local_1c0 = param_2;
      local_1b8 = param_3;
      FUN_180015b40(uVar2,1,"[%s@%d] Report EVENT_SAVE_MODULE_FINISHED, [%s, %d], error code=%s",
                    "CControlDelegate::NotifySaveModuleFinishEvent");
      if (0xf < local_188) {
        operator_delete(local_1a0[0]);
      }
    }
  }
  return;
}

