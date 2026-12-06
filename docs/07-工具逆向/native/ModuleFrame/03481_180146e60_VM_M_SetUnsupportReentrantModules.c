
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 VM_M_SetUnsupportReentrantModules(undefined8 param_1)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  undefined1 auStack_68 [32];
  undefined4 local_48;
  undefined8 *local_40;
  void *local_38 [3];
  ulonglong local_20;
  ulonglong local_18;
  
                    /* 0x146e60  231  VM_M_SetUnsupportReentrantModules */
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_68;
  cVar1 = FUN_18001dbc0(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_18001db50();
    local_48 = 0xab0;
    local_40 = (undefined8 *)param_1;
    FUN_180015b40(uVar3,2,"[%s@%d] VM_M_SetUnsupportReentrantModules(pData=%s)",
                  "VM_M_SetUnsupportReentrantModules");
  }
  if ((DAT_1802b4158 & 1) == 0) {
    DAT_1802b4158 = DAT_1802b4158 | 1;
    FUN_1800e88e0();
    atexit(thunk_FUN_18008ef40);
  }
  uVar2 = FUN_1800eac70(&DAT_1802b4160,param_1);
  cVar1 = FUN_18001dbc0(2);
  if (cVar1 != '\0') {
    puVar4 = (undefined8 *)FUN_18008f870(local_38,uVar2);
    if (0xf < (ulonglong)puVar4[3]) {
      puVar4 = (undefined8 *)*puVar4;
    }
    uVar3 = FUN_18001db50();
    local_48 = 0xab4;
    local_40 = puVar4;
    FUN_180015b40(uVar3,2,"[%s@%d] return code: %s","VM_M_SetUnsupportReentrantModules");
    if (0xf < local_20) {
      operator_delete(local_38[0]);
    }
  }
  return uVar2;
}

