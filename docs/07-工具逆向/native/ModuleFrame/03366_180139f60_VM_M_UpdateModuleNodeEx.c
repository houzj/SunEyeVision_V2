
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 VM_M_UpdateModuleNodeEx(undefined4 param_1,char *param_2)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  longlong lVar5;
  undefined1 auStack_98 [32];
  undefined4 local_78;
  undefined8 *local_70;
  char *local_68;
  undefined1 local_58;
  undefined7 uStack_57;
  undefined8 local_48;
  ulonglong local_40;
  undefined1 local_38;
  undefined7 uStack_37;
  undefined8 local_28;
  ulonglong local_20;
  ulonglong local_18;
  
                    /* 0x139f60  242  VM_M_UpdateModuleNodeEx */
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  if (param_2 == (char *)0x0) {
    uVar2 = 0xe0000001;
  }
  else {
    cVar1 = FUN_18001dbc0(2);
    if (cVar1 != '\0') {
      uVar3 = FUN_18001db50();
      local_70 = (undefined8 *)CONCAT44(local_70._4_4_,param_1);
      local_78 = 0x1f6;
      local_68 = param_2;
      FUN_180015b40(uVar3,2,"[%s@%d] VM_M_UpdateModuleNodeEx(moduleId=%d, displayName=%s)",
                    "VM_M_UpdateModuleNodeEx");
    }
    local_20 = 0xf;
    local_28 = 0;
    local_38 = 0;
    if (*param_2 == '\0') {
      lVar5 = 0;
    }
    else {
      lVar5 = -1;
      do {
        lVar5 = lVar5 + 1;
      } while (param_2[lVar5] != '\0');
    }
    FUN_180006300(&local_38,param_2,lVar5);
    if ((DAT_1802b22c0 & 1) == 0) {
      DAT_1802b22c0 = DAT_1802b22c0 | 1;
      FUN_18003fe10();
      atexit(thunk_FUN_180040190);
    }
    local_40 = 0xf;
    local_48 = 0;
    local_58 = 0;
    FUN_180006470(&local_58,&local_38,0,0xffffffffffffffff);
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    uVar2 = FUN_18010a940(&DAT_1802b2890,param_1,&local_58);
    if (0xf < local_20) {
      operator_delete((void *)CONCAT71(uStack_37,local_38));
    }
    cVar1 = FUN_18001dbc0(2);
    if (cVar1 != '\0') {
      puVar4 = (undefined8 *)FUN_18008f870(&local_58,uVar2);
      if (0xf < (ulonglong)puVar4[3]) {
        puVar4 = (undefined8 *)*puVar4;
      }
      uVar3 = FUN_18001db50();
      local_78 = 0x1fa;
      local_70 = puVar4;
      FUN_180015b40(uVar3,2,"[%s@%d] return code: %s","VM_M_UpdateModuleNodeEx");
      if (0xf < local_40) {
        operator_delete((void *)CONCAT71(uStack_57,local_58));
      }
    }
  }
  return uVar2;
}

