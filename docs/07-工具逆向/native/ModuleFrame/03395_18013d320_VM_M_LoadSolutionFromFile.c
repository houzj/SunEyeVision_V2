
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined4 VM_M_LoadSolutionFromFile(longlong *param_1)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  longlong *plVar4;
  undefined1 *puVar5;
  longlong lVar6;
  undefined1 auStack_b8 [32];
  undefined4 local_98;
  longlong *local_90;
  undefined1 *local_88;
  undefined1 local_78;
  undefined7 uStack_77;
  undefined8 local_68;
  ulonglong local_60;
  undefined1 local_58;
  undefined7 uStack_57;
  undefined8 local_48;
  ulonglong local_40;
  undefined1 local_38;
  undefined7 uStack_37;
  undefined8 local_28;
  ulonglong local_20;
  ulonglong local_18;
  
                    /* 0x13d320  147  VM_M_LoadSolutionFromFile */
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_b8;
  if (param_1 == (longlong *)0x0) {
    uVar2 = 0xe0000001;
  }
  else {
    cVar1 = FUN_18001dbc0(2);
    if (cVar1 != '\0') {
      uVar3 = FUN_18001db50();
      local_98 = 0x453;
      local_90 = param_1;
      FUN_180015b40(uVar3,2,"[%s@%d] VM_M_LoadSolutionFromFile(filePath=%s)",
                    "VM_M_LoadSolutionFromFile");
    }
    lVar6 = 0;
    local_40 = 0xf;
    local_48 = 0;
    local_58 = 0;
    FUN_180006300(&local_58,&DAT_18021cf35);
    local_60 = 0xf;
    local_68 = 0;
    local_78 = 0;
    FUN_180006300(&local_78,&DAT_18021cf35);
    local_20 = 0xf;
    local_28 = 0;
    local_38 = 0;
    if ((char)*param_1 != '\0') {
      lVar6 = -1;
      do {
        lVar6 = lVar6 + 1;
      } while (*(char *)((longlong)param_1 + lVar6) != '\0');
    }
    FUN_180006300(&local_38,param_1,lVar6);
    FUN_18013cd80(&local_38,&local_58,&local_78);
    cVar1 = FUN_18001dbc0(2);
    if (cVar1 != '\0') {
      puVar5 = &local_78;
      if (0xf < local_60) {
        puVar5 = (undefined1 *)CONCAT71(uStack_77,local_78);
      }
      plVar4 = (longlong *)&local_58;
      if (0xf < local_40) {
        plVar4 = (longlong *)CONCAT71(uStack_57,local_58);
      }
      uVar3 = FUN_18001db50();
      local_98 = 0x45a;
      local_90 = plVar4;
      local_88 = puVar5;
      FUN_180015b40(uVar3,2,"[%s@%d] solution file path: %s, attachments dir: %s",
                    "VM_M_LoadSolutionFromFile");
    }
    if (2 < DAT_1802a66bc) {
      if ((DAT_1802b22c0 & 1) == 0) {
        DAT_1802b22c0 = DAT_1802b22c0 | 1;
        FUN_18003fe10();
        atexit(thunk_FUN_180040190);
      }
      _DAT_1802b2318 = 0x101;
    }
    if ((DAT_1802b22c0 & 1) == 0) {
      DAT_1802b22c0 = DAT_1802b22c0 | 1;
      FUN_18003fe10();
      atexit(thunk_FUN_180040190);
    }
    FUN_180006470(&DAT_1802b22f8,&local_78,0,0xffffffffffffffff);
    if ((DAT_1802b22c0 & 1) == 0) {
      DAT_1802b22c0 = DAT_1802b22c0 | 1;
      FUN_18003fe10();
      atexit(thunk_FUN_180040190);
    }
    uVar2 = FUN_180047180(&DAT_1802b22d0,&local_58);
    cVar1 = FUN_18001dbc0(2);
    if (cVar1 != '\0') {
      plVar4 = (longlong *)FUN_18008f870(&local_38,uVar2);
      if (0xf < (ulonglong)plVar4[3]) {
        plVar4 = (longlong *)*plVar4;
      }
      uVar3 = FUN_18001db50();
      local_98 = 0x464;
      local_90 = plVar4;
      FUN_180015b40(uVar3,2,"[%s@%d] return code: %s","VM_M_LoadSolutionFromFile");
      if (0xf < local_20) {
        operator_delete((void *)CONCAT71(uStack_37,local_38));
      }
    }
    if (0xf < local_60) {
      operator_delete((void *)CONCAT71(uStack_77,local_78));
    }
    local_68 = 0;
    local_78 = 0;
    local_60 = 0xf;
    if (0xf < local_40) {
      operator_delete((void *)CONCAT71(uStack_57,local_58));
    }
  }
  return uVar2;
}

