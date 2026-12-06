
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined4 VM_M_ExportGroupData(undefined4 param_1,char *param_2)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  longlong *plVar4;
  char *pcVar5;
  longlong lVar6;
  undefined1 auStack_c8 [32];
  undefined4 local_a8;
  longlong *local_a0;
  char *local_98;
  char local_88;
  undefined7 uStack_87;
  undefined8 local_78;
  ulonglong local_70;
  undefined1 local_68;
  undefined7 uStack_67;
  undefined8 local_58;
  ulonglong local_50;
  undefined1 local_48;
  undefined7 uStack_47;
  undefined8 local_38;
  ulonglong local_30;
  ulonglong local_28;
  
                    /* 0x1401b0  76  VM_M_ExportGroupData */
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_c8;
  if (param_2 == (char *)0x0) {
    uVar2 = 0xe0000001;
  }
  else {
    cVar1 = FUN_18001dbc0(2);
    if (cVar1 != '\0') {
      uVar3 = FUN_18001db50();
      local_a0 = (longlong *)CONCAT44(local_a0._4_4_,param_1);
      local_a8 = 0x60c;
      local_98 = param_2;
      FUN_180015b40(uVar3,2,"[%s@%d] VM_M_ExportGroupData(nGroupId=%d, pPath=%s)",
                    "VM_M_ExportGroupData");
    }
    lVar6 = 0;
    local_50 = 0xf;
    local_58 = 0;
    local_68 = 0;
    FUN_180006300(&local_68,&DAT_18021cf35);
    local_70 = 0xf;
    local_78 = 0;
    local_88 = '\0';
    FUN_180006300(&local_88,&DAT_18021cf35);
    local_30 = 0xf;
    local_38 = 0;
    local_48 = 0;
    if (*param_2 != '\0') {
      lVar6 = -1;
      do {
        lVar6 = lVar6 + 1;
      } while (param_2[lVar6] != '\0');
    }
    FUN_180006300(&local_48,param_2,lVar6);
    FUN_18013cd80(&local_48,&local_68,&local_88);
    cVar1 = FUN_18001dbc0(2);
    if (cVar1 != '\0') {
      pcVar5 = &local_88;
      if (0xf < local_70) {
        pcVar5 = (char *)CONCAT71(uStack_87,local_88);
      }
      plVar4 = (longlong *)&local_68;
      if (0xf < local_50) {
        plVar4 = (longlong *)CONCAT71(uStack_67,local_68);
      }
      uVar3 = FUN_18001db50();
      local_a8 = 0x613;
      local_a0 = plVar4;
      local_98 = pcVar5;
      FUN_180015b40(uVar3,2,"[%s@%d] group file path: %s, attachments dir: %s",
                    "VM_M_ExportGroupData");
    }
    if ((DAT_1802b22c0 & 1) == 0) {
      DAT_1802b22c0 = DAT_1802b22c0 | 1;
      FUN_18003fe10();
      atexit(thunk_FUN_180040190);
    }
    _DAT_1802b2318 = 0x101;
    if ((DAT_1802b22c0 & 1) == 0) {
      DAT_1802b22c0 = DAT_1802b22c0 | 1;
      FUN_18003fe10();
      atexit(thunk_FUN_180040190);
    }
    FUN_180006470(&DAT_1802b22f8,&local_88,0,0xffffffffffffffff);
    if ((DAT_1802b22c0 & 1) == 0) {
      DAT_1802b22c0 = DAT_1802b22c0 | 1;
      FUN_18003fe10();
      atexit(thunk_FUN_180040190);
    }
    uVar2 = FUN_180045890(&DAT_1802b22d0,param_1,&local_68);
    cVar1 = FUN_18001dbc0(2);
    if (cVar1 != '\0') {
      plVar4 = (longlong *)FUN_18008f870(&local_48,uVar2);
      if (0xf < (ulonglong)plVar4[3]) {
        plVar4 = (longlong *)*plVar4;
      }
      uVar3 = FUN_18001db50();
      local_a8 = 0x61c;
      local_a0 = plVar4;
      FUN_180015b40(uVar3,2,"[%s@%d] return code: %s","VM_M_ExportGroupData");
      if (0xf < local_30) {
        operator_delete((void *)CONCAT71(uStack_47,local_48));
      }
    }
    if (0xf < local_70) {
      operator_delete((void *)CONCAT71(uStack_87,local_88));
    }
    local_78 = 0;
    local_88 = '\0';
    local_70 = 0xf;
    if (0xf < local_50) {
      operator_delete((void *)CONCAT71(uStack_67,local_68));
    }
  }
  return uVar2;
}

