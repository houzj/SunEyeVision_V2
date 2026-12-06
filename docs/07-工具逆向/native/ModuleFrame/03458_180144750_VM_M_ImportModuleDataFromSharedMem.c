
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4
VM_M_ImportModuleDataFromSharedMem(longlong param_1,int param_2,longlong param_3,int param_4)

{
  char *pcVar1;
  char cVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  longlong lVar5;
  undefined1 *puVar6;
  longlong lVar7;
  undefined1 auStack_d8 [32];
  int local_b8;
  int local_b0;
  undefined1 *local_a8;
  int local_a0;
  undefined8 *local_98;
  char local_88;
  undefined7 uStack_87;
  undefined1 uStack_80;
  undefined8 local_7f;
  undefined7 local_77;
  undefined1 uStack_70;
  undefined4 local_6f;
  undefined2 local_6b;
  undefined1 local_69;
  undefined1 local_68;
  undefined7 uStack_67;
  undefined8 local_58;
  ulonglong local_50;
  ulonglong local_48;
  longlong lVar8;
  
                    /* 0x144750  142  VM_M_ImportModuleDataFromSharedMem */
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_d8;
  if ((((param_1 == 0) || (param_2 < 1)) || (param_3 == 0)) || (param_4 < 1)) {
    uVar3 = 0xe0000001;
  }
  else {
    local_50 = 0xf;
    local_58 = 0;
    local_68 = 0;
    FUN_180006300(&local_68,&DAT_18021cf35,0);
    lVar5 = 0;
    if (0 < param_4) {
      do {
        local_88 = '\0';
        uStack_87 = 0;
        uStack_80 = 0;
        local_7f = 0;
        local_77 = 0;
        uStack_70 = 0;
        local_6f = 0;
        local_6b = 0;
        local_69 = 0;
        sprintf_s(&local_88,0x20,"%d ");
        if (local_88 == '\0') {
          lVar7 = 0;
        }
        else {
          lVar8 = -1;
          do {
            lVar7 = lVar8 + 1;
            pcVar1 = (char *)((longlong)&uStack_87 + lVar8);
            lVar8 = lVar7;
          } while (*pcVar1 != '\0');
        }
        FUN_18001f5e0(&local_68,&local_88,lVar7);
        lVar5 = lVar5 + 1;
      } while (lVar5 < param_4);
    }
    if ((DAT_1802b22c0 & 1) == 0) {
      DAT_1802b22c0 = DAT_1802b22c0 | 1;
      FUN_18003fe10();
      atexit(thunk_FUN_180040190);
    }
    local_b8 = param_4;
    uVar3 = FUN_180066d80(&DAT_1802b22d0,param_1);
    cVar2 = FUN_18001dbc0(2);
    if (cVar2 != '\0') {
      local_98 = (undefined8 *)FUN_18008f870(&local_88,uVar3);
      if (0xf < (ulonglong)local_98[3]) {
        local_98 = (undefined8 *)*local_98;
      }
      puVar6 = &local_68;
      if (0xf < local_50) {
        puVar6 = (undefined1 *)CONCAT71(uStack_67,local_68);
      }
      uVar4 = FUN_18001db50();
      local_b8 = 0x906;
      local_b0 = param_2;
      local_a8 = puVar6;
      local_a0 = param_4;
      FUN_180015b40(uVar4,2,
                    "[%s@%d] VM_M_ImportModuleDataFromSharedMem(dataLen=%d, id=%s, size=%d) return code: %s"
                    ,"VM_M_ImportModuleDataFromSharedMem");
      if (0xf < CONCAT17(local_69,CONCAT25(local_6b,CONCAT41(local_6f,uStack_70)))) {
        operator_delete((void *)CONCAT71(uStack_87,local_88));
      }
    }
    if (0xf < local_50) {
      operator_delete((void *)CONCAT71(uStack_67,local_68));
    }
  }
  return uVar3;
}

