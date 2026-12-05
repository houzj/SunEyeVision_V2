
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined4 VM_M_ImportGroupData(undefined4 param_1,char *param_2)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  longlong *plVar4;
  longlong lVar5;
  char *pcVar6;
  longlong lVar7;
  undefined1 auStack_d8 [32];
  undefined4 local_b8;
  longlong *local_b0;
  char *local_a8;
  undefined1 local_98;
  undefined7 uStack_97;
  undefined8 local_88;
  ulonglong local_80;
  char local_78;
  undefined7 uStack_77;
  undefined8 local_68;
  ulonglong local_60;
  longlong local_58 [2];
  undefined8 local_48;
  ulonglong local_40;
  ulonglong local_38;
  
                    /* 0x140490  141  VM_M_ImportGroupData */
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_d8;
  if (param_2 == (char *)0x0) {
    uVar2 = 0xe0000001;
  }
  else {
    cVar1 = FUN_18001dbc0(2);
    if (cVar1 != '\0') {
      uVar3 = FUN_18001db50();
      local_b0 = (longlong *)CONCAT44(local_b0._4_4_,param_1);
      local_b8 = 0x629;
      local_a8 = param_2;
      FUN_180015b40(uVar3,2,"[%s@%d] VM_M_ImportGroupData(nGroupId=%d, pPath=%s)",
                    "VM_M_ImportGroupData");
    }
    local_40 = 0xf;
    local_48 = 0;
    local_58[0]._0_1_ = 0;
    FUN_180006300(local_58,&DAT_18021cf35,0);
    local_60 = 0xf;
    local_68 = 0;
    local_78 = '\0';
    FUN_180006300(&local_78,&DAT_18021cf35,0);
    lVar5 = -1;
    local_80 = 0xf;
    local_88 = 0;
    local_98 = 0;
    lVar7 = 0;
    if (*param_2 != '\0') {
      lVar7 = -1;
      do {
        lVar7 = lVar7 + 1;
      } while (param_2[lVar7] != '\0');
    }
    FUN_180006300(&local_98,param_2,lVar7);
    FUN_18013cd80(&local_98,local_58,&local_78);
    cVar1 = FUN_18001dbc0(2);
    if (cVar1 != '\0') {
      pcVar6 = &local_78;
      if (0xf < local_60) {
        pcVar6 = (char *)CONCAT71(uStack_77,local_78);
      }
      plVar4 = local_58;
      if (0xf < local_40) {
        plVar4 = (longlong *)CONCAT71(local_58[0]._1_7_,(undefined1)local_58[0]);
      }
      uVar3 = FUN_18001db50();
      local_b8 = 0x630;
      local_b0 = plVar4;
      local_a8 = pcVar6;
      FUN_180015b40(uVar3,2,"[%s@%d] group file path: %s, attachments dir: %s",
                    "VM_M_ImportGroupData");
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
    FUN_180006470(&DAT_1802b22f8,&local_78,0,0xffffffffffffffff);
    local_80 = 0xf;
    local_88 = 0;
    local_98 = 0;
    cVar1 = *param_2;
    lVar7 = 0;
    while (cVar1 != '\0') {
      lVar5 = lVar5 + 1;
      lVar7 = lVar5;
      cVar1 = param_2[lVar5];
    }
    FUN_180006300(&local_98,param_2,lVar7);
    if ((DAT_1802b22c0 & 1) == 0) {
      DAT_1802b22c0 = DAT_1802b22c0 | 1;
      FUN_18003fe10();
      atexit(thunk_FUN_180040190);
    }
    uVar2 = FUN_180045b40(&DAT_1802b22d0,param_1,&local_98);
    if (0xf < local_80) {
      operator_delete((void *)CONCAT71(uStack_97,local_98));
    }
    cVar1 = FUN_18001dbc0(2);
    if (cVar1 != '\0') {
      plVar4 = (longlong *)FUN_18008f870(&local_98,uVar2);
      if (0xf < (ulonglong)plVar4[3]) {
        plVar4 = (longlong *)*plVar4;
      }
      uVar3 = FUN_18001db50();
      local_b8 = 0x637;
      local_b0 = plVar4;
      FUN_180015b40(uVar3,2,"[%s@%d] return code: %s","VM_M_ImportGroupData");
      if (0xf < local_80) {
        operator_delete((void *)CONCAT71(uStack_97,local_98));
      }
    }
    if (0xf < local_60) {
      operator_delete((void *)CONCAT71(uStack_77,local_78));
    }
    local_68 = 0;
    local_78 = '\0';
    local_60 = 0xf;
    if (0xf < local_40) {
      operator_delete((void *)CONCAT71(local_58[0]._1_7_,(undefined1)local_58[0]));
    }
  }
  return uVar2;
}

