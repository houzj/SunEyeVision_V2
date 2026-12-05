
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 VM_M_ExportModuleDataToSharedMem(longlong param_1,longlong param_2,int param_3)

{
  char *pcVar1;
  char cVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  longlong lVar5;
  undefined1 *puVar6;
  longlong lVar7;
  undefined1 auStack_c8 [32];
  undefined4 local_a8;
  longlong local_a0;
  undefined1 *local_98;
  int local_90;
  undefined8 *local_88;
  char local_78;
  undefined7 uStack_77;
  undefined1 uStack_70;
  undefined8 local_6f;
  undefined7 local_67;
  undefined1 uStack_60;
  undefined4 local_5f;
  undefined2 local_5b;
  undefined1 local_59;
  undefined1 local_58;
  undefined7 uStack_57;
  undefined8 local_48;
  ulonglong local_40;
  ulonglong local_38;
  longlong lVar8;
  
                    /* 0x144560  77  VM_M_ExportModuleDataToSharedMem */
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_c8;
  if (((param_1 == 0) || (param_2 == 0)) || (param_3 < 1)) {
    uVar3 = 0xe0000001;
  }
  else {
    local_40 = 0xf;
    local_48 = 0;
    local_58 = 0;
    FUN_180006300(&local_58,&DAT_18021cf35,0);
    lVar5 = 0;
    if (0 < param_3) {
      do {
        local_78 = '\0';
        uStack_77 = 0;
        uStack_70 = 0;
        local_6f = 0;
        local_67 = 0;
        uStack_60 = 0;
        local_5f = 0;
        local_5b = 0;
        local_59 = 0;
        sprintf_s(&local_78,0x20,"%d ");
        if (local_78 == '\0') {
          lVar7 = 0;
        }
        else {
          lVar8 = -1;
          do {
            lVar7 = lVar8 + 1;
            pcVar1 = (char *)((longlong)&uStack_77 + lVar8);
            lVar8 = lVar7;
          } while (*pcVar1 != '\0');
        }
        FUN_18001f5e0(&local_58,&local_78,lVar7);
        lVar5 = lVar5 + 1;
      } while (lVar5 < param_3);
    }
    if ((DAT_1802b22c0 & 1) == 0) {
      DAT_1802b22c0 = DAT_1802b22c0 | 1;
      FUN_18003fe10();
      atexit(thunk_FUN_180040190);
    }
    uVar3 = FUN_180065b80(&DAT_1802b22d0,param_1,param_2,param_3);
    cVar2 = FUN_18001dbc0(2);
    if (cVar2 != '\0') {
      local_88 = (undefined8 *)FUN_18008f870(&local_78,uVar3);
      if (0xf < (ulonglong)local_88[3]) {
        local_88 = (undefined8 *)*local_88;
      }
      puVar6 = &local_58;
      if (0xf < local_40) {
        puVar6 = (undefined1 *)CONCAT71(uStack_57,local_58);
      }
      uVar4 = FUN_18001db50();
      local_a8 = 0x8ef;
      local_a0 = param_1;
      local_98 = puVar6;
      local_90 = param_3;
      FUN_180015b40(uVar4,2,
                    "[%s@%d] VM_M_ExportModuleDataToSharedMem(mem=%s, id=%s, size=%d) return code: %s"
                    ,"VM_M_ExportModuleDataToSharedMem");
      if (0xf < CONCAT17(local_59,CONCAT25(local_5b,CONCAT41(local_5f,uStack_60)))) {
        operator_delete((void *)CONCAT71(uStack_77,local_78));
      }
    }
    if (0xf < local_40) {
      operator_delete((void *)CONCAT71(uStack_57,local_58));
    }
  }
  return uVar3;
}

