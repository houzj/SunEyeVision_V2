
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 VM_M_QueryModuleConfigParamEx(char *param_1,undefined4 *param_2)

{
  char cVar1;
  int iVar2;
  ulonglong uVar3;
  undefined8 uVar4;
  undefined8 *puVar5;
  longlong lVar6;
  undefined1 auStack_a8 [32];
  undefined4 local_88;
  char *local_80;
  char *local_78;
  undefined4 local_70;
  undefined4 local_68;
  undefined1 local_60;
  undefined7 uStack_5f;
  ulonglong local_50;
  ulonglong local_48;
  undefined1 local_40;
  undefined7 uStack_3f;
  undefined8 local_30;
  ulonglong local_28;
  ulonglong local_20;
  
                    /* 0x141340  154  VM_M_QueryModuleConfigParamEx */
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  if ((param_1 != (char *)0x0) && (param_2 != (undefined4 *)0x0)) {
    uVar3 = 0xffffffffffffffff;
    do {
      uVar3 = uVar3 + 1;
    } while (param_1[uVar3] != '\0');
    if (uVar3 < 0x41) {
      lVar6 = 0;
      local_48 = 0xf;
      local_50 = 0;
      local_60 = 0;
      FUN_180006300(&local_60,&DAT_18021cf35,0);
      local_68 = 0;
      local_28 = 0xf;
      local_30 = 0;
      local_40 = 0;
      if (*param_1 != '\0') {
        lVar6 = -1;
        do {
          lVar6 = lVar6 + 1;
        } while (param_1[lVar6] != '\0');
      }
      FUN_180006300(&local_40,param_1,lVar6);
      if ((DAT_1802b22c0 & 1) == 0) {
        DAT_1802b22c0 = DAT_1802b22c0 | 1;
        FUN_18003fe10();
        atexit(thunk_FUN_180040190);
      }
      iVar2 = FUN_1800e5890();
      if (0xf < local_28) {
        operator_delete((void *)CONCAT71(uStack_3f,local_40));
      }
      if (iVar2 == 0) {
        if (local_50 < 0x101) {
          sprintf_s((char *)(param_2 + 1),0x100,"%s");
          *param_2 = local_68;
          cVar1 = FUN_18001dbc0(2);
          if (cVar1 != '\0') {
            uVar4 = FUN_18001db50();
            local_70 = *param_2;
            local_88 = 0x6e2;
            local_80 = param_1;
            local_78 = (char *)(param_2 + 1);
            FUN_180015b40(uVar4,2,"[%s@%d] moduleName=%s, displayName=%s, type=%d",
                          "VM_M_QueryModuleConfigParamEx");
          }
        }
        else {
          cVar1 = FUN_18001dbc0(4);
          if (cVar1 != '\0') {
            uVar4 = FUN_18001db50();
            local_88 = 0x6da;
            FUN_180015b40(uVar4,4,"[%s@%d] Buffer is not enough","VM_M_QueryModuleConfigParamEx");
          }
        }
      }
      if (0xf < local_48) {
        operator_delete((void *)CONCAT71(uStack_5f,local_60));
      }
      cVar1 = FUN_18001dbc0(2);
      if (cVar1 != '\0') {
        puVar5 = (undefined8 *)FUN_18008f870(&local_40,0);
        if (0xf < (ulonglong)puVar5[3]) {
          puVar5 = (undefined8 *)*puVar5;
        }
        uVar4 = FUN_18001db50();
        local_88 = 0x6e6;
        local_80 = (char *)puVar5;
        FUN_180015b40(uVar4,2,"[%s@%d] return code: %s","VM_M_QueryModuleConfigParamEx");
        if (0xf < local_28) {
          operator_delete((void *)CONCAT71(uStack_3f,local_40));
        }
      }
      return 0;
    }
  }
  cVar1 = FUN_18001dbc0(4);
  if (cVar1 != '\0') {
    uVar4 = FUN_18001db50();
    local_88 = 0x6c9;
    FUN_180015b40(uVar4,4,"[%s@%d] Param value is null","VM_M_QueryModuleConfigParamEx");
  }
  return 0xe0000001;
}

