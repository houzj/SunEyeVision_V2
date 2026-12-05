
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 VM_M_BatchAddModuleNodeEx(longlong param_1,int param_2)

{
  char cVar1;
  char cVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  undefined8 *puVar5;
  longlong lVar6;
  char *pcVar7;
  int iVar8;
  undefined1 auStack_c8 [32];
  undefined4 local_a8;
  undefined8 *local_a0;
  undefined4 local_98;
  undefined4 local_90;
  char *local_88;
  char *local_80;
  int local_78;
  int local_70;
  longlong local_68;
  void *local_60 [3];
  ulonglong local_48;
  ulonglong local_40;
  
                    /* 0x13a8c0  27  VM_M_BatchAddModuleNodeEx */
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_c8;
  lVar6 = (longlong)param_2;
  if ((param_1 == 0) || (param_2 < 1)) {
    uVar3 = 0xe0000001;
  }
  else {
    local_68 = param_1;
    cVar2 = FUN_18001dbc0(2);
    if (cVar2 != '\0') {
      uVar4 = FUN_18001db50();
      local_a0 = (undefined8 *)CONCAT44(local_a0._4_4_,param_2);
      local_a8 = 0x26e;
      FUN_180015b40(uVar4,2,"[%s@%d] VM_M_BatchAddModuleNodeEx(nArrySize=%d)",
                    "VM_M_BatchAddModuleNodeEx");
    }
    cVar2 = FUN_18001dbc0(2);
    if (cVar2 != '\0') {
      uVar4 = FUN_18001db50();
      local_a8 = 0x270;
      FUN_180015b40(uVar4,2,"[%s@%d] Module nodes details:","VM_M_BatchAddModuleNodeEx");
    }
    iVar8 = 0;
    if (0 < param_2) {
      pcVar7 = (char *)(param_1 + 0x370);
      do {
        cVar2 = FUN_18001dbc0(2);
        if (cVar2 != '\0') {
          cVar2 = pcVar7[1];
          cVar1 = *pcVar7;
          uVar4 = FUN_18001db50();
          local_90 = *(undefined4 *)(pcVar7 + -0x36c);
          local_98 = *(undefined4 *)(pcVar7 + -0x370);
          local_a0 = (undefined8 *)CONCAT44(local_a0._4_4_,iVar8);
          local_a8 = 0x276;
          local_88 = pcVar7 + -0x368;
          local_80 = pcVar7 + -0x300;
          local_78 = (int)cVar1;
          local_70 = (int)cVar2;
          FUN_180015b40(uVar4,2,"[%s@%d] [%d] -> (%d, %d, %s, %s), enable=%d, upload=%d",
                        "VM_M_BatchAddModuleNodeEx");
        }
        iVar8 = iVar8 + 1;
        pcVar7 = pcVar7 + 0x570;
        lVar6 = lVar6 + -1;
        param_1 = local_68;
      } while (lVar6 != 0);
    }
    if ((DAT_1802b22c0 & 1) == 0) {
      DAT_1802b22c0 = DAT_1802b22c0 | 1;
      FUN_18003fe10();
      atexit(thunk_FUN_180040190);
    }
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    uVar3 = FUN_18010a5d0(&DAT_1802b2890,param_1,param_2);
    cVar2 = FUN_18001dbc0(2);
    if (cVar2 != '\0') {
      puVar5 = (undefined8 *)FUN_18008f870(local_60,uVar3);
      if (0xf < (ulonglong)puVar5[3]) {
        puVar5 = (undefined8 *)*puVar5;
      }
      uVar4 = FUN_18001db50();
      local_a8 = 0x27b;
      local_a0 = puVar5;
      FUN_180015b40(uVar4,2,"[%s@%d] return code: %s","VM_M_BatchAddModuleNodeEx");
      if (0xf < local_48) {
        operator_delete(local_60[0]);
      }
    }
  }
  return uVar3;
}

