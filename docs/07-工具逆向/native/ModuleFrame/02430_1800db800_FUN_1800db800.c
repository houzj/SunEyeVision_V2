
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1800db800(longlong param_1,undefined8 param_2,undefined8 param_3)

{
  char cVar1;
  longlong lVar2;
  undefined8 *puVar3;
  longlong lVar4;
  HMODULE hModule;
  undefined8 uVar5;
  FARPROC pFVar6;
  undefined1 auStack_108 [32];
  undefined4 local_e8;
  undefined8 *local_e0;
  undefined8 *local_d8;
  undefined8 local_c8;
  undefined1 local_c0;
  undefined1 uStack_bf;
  undefined6 uStack_be;
  undefined8 local_b0;
  ulonglong local_a8;
  undefined2 local_a0;
  undefined6 uStack_9e;
  undefined8 local_90;
  ulonglong local_88;
  void *local_80 [3];
  ulonglong local_68;
  HMODULE local_60;
  undefined2 local_58;
  undefined6 uStack_56;
  undefined8 local_48;
  ulonglong local_40;
  ulonglong local_38;
  
  local_c8 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_108;
  lVar4 = *(longlong *)(param_1 + 0x58);
  lVar2 = FUN_1800dc190(*(undefined8 *)(param_1 + 0x50),lVar4,param_2);
  if (lVar2 == lVar4) {
    local_a8 = 7;
    local_b0 = 0;
    local_c0 = 0;
    uStack_bf = 0;
    FUN_18003efa0(&local_c0,param_2,0,0xffffffffffffffff);
    puVar3 = (undefined8 *)FUN_1800dabb0(&local_a0,&local_c0,1);
    if (0xf < (ulonglong)puVar3[3]) {
      puVar3 = (undefined8 *)*puVar3;
    }
    lVar4 = FUN_1800da620(puVar3);
    if (0xf < local_88) {
      operator_delete((void *)CONCAT62(uStack_9e,local_a0));
    }
    if (lVar4 == 0) {
      local_88 = 7;
      local_90 = 0;
      local_a0 = 0;
      FUN_18003efa0(&local_a0,param_3,0,0xffffffffffffffff);
      puVar3 = (undefined8 *)FUN_1800dabb0(&local_c0,&local_a0,1);
      if (0xf < (ulonglong)puVar3[3]) {
        puVar3 = (undefined8 *)*puVar3;
      }
      hModule = (HMODULE)FUN_1800f4060(puVar3);
      if (0xf < local_a8) {
        operator_delete((void *)CONCAT62(uStack_be,CONCAT11(uStack_bf,local_c0)));
      }
      local_a8 = 0xf;
      local_b0 = 0;
      local_c0 = 0;
      if (hModule == (HMODULE)0x0) {
        cVar1 = FUN_18001dbc0(1);
        if (cVar1 == '\0') {
          return;
        }
        puVar3 = (undefined8 *)FUN_1800f40d0(&local_a0);
        uVar5 = basic_string<>(local_80,param_2);
        local_e0 = (undefined8 *)FUN_1800dabb0(&local_c0,uVar5,1);
        if (0xf < (ulonglong)puVar3[3]) {
          puVar3 = (undefined8 *)*puVar3;
        }
        if (0xf < (ulonglong)local_e0[3]) {
          local_e0 = (undefined8 *)*local_e0;
        }
        uVar5 = FUN_18001db50();
        local_e8 = 0xee;
        local_d8 = puVar3;
        FUN_180015b40(uVar5,1,"[%s@%d] Load module[%s] failed, sys error=%s",
                      "CPreLoadResource::LoadOneModule");
        if (0xf < local_a8) {
          operator_delete((void *)CONCAT62(uStack_be,CONCAT11(uStack_bf,local_c0)));
        }
        local_a8 = 0xf;
        local_b0 = 0;
        local_c0 = 0;
        if (local_88 < 0x10) {
          return;
        }
        local_80[0] = (void *)CONCAT62(uStack_9e,local_a0);
      }
      else {
        pFVar6 = GetProcAddress(hModule,"CreateModule");
        if ((pFVar6 == (FARPROC)0x0) && (cVar1 = FUN_18001dbc0(4), cVar1 != '\0')) {
          uVar5 = basic_string<>(&local_60,param_2);
          local_e0 = (undefined8 *)FUN_1800dabb0(local_80,uVar5,1);
          if (0xf < (ulonglong)local_e0[3]) {
            local_e0 = (undefined8 *)*local_e0;
          }
          uVar5 = FUN_18001db50();
          local_e8 = 0xf5;
          FUN_180015b40(uVar5,4,"[%s@%d] Resolve \'CreateModule\' function failed from module %s",
                        "CPreLoadResource::LoadOneModule");
          if (0xf < local_68) {
            operator_delete(local_80[0]);
          }
        }
        pFVar6 = GetProcAddress(hModule,"DestroyModule");
        if ((pFVar6 == (FARPROC)0x0) && (cVar1 = FUN_18001dbc0(4), cVar1 != '\0')) {
          uVar5 = basic_string<>(&local_60,param_2);
          puVar3 = (undefined8 *)FUN_1800dabb0(local_80,uVar5,1);
          if (0xf < (ulonglong)puVar3[3]) {
            puVar3 = (undefined8 *)*puVar3;
          }
          uVar5 = FUN_18001db50();
          local_e8 = 0xfb;
          local_e0 = puVar3;
          FUN_180015b40(uVar5,4,"[%s@%d] Resolve \'DestroyModule\' function failed from module %s",
                        "CPreLoadResource::LoadOneModule");
          if (0xf < local_68) {
            operator_delete(local_80[0]);
          }
        }
        local_40 = 7;
        local_48 = 0;
        local_58 = 0;
        local_60 = hModule;
        FUN_18003efa0(&local_58,param_2,0,0xffffffffffffffff);
        FUN_1800dbbe0(param_1 + 0x38,&local_60);
        if (7 < local_40) {
          operator_delete((void *)CONCAT62(uStack_56,local_58));
        }
        cVar1 = FUN_18001dbc0(0);
        if (cVar1 == '\0') {
          return;
        }
        uVar5 = basic_string<>(&local_60,param_2);
        puVar3 = (undefined8 *)FUN_1800dabb0(local_80,uVar5,1);
        if (0xf < (ulonglong)puVar3[3]) {
          puVar3 = (undefined8 *)*puVar3;
        }
        uVar5 = FUN_18001db50();
        local_e8 = 0x100;
        local_e0 = puVar3;
        FUN_180015b40(uVar5,0,"[%s@%d] PreLoad: %s","CPreLoadResource::LoadOneModule");
        if (local_68 < 0x10) {
          return;
        }
      }
      operator_delete(local_80[0]);
    }
  }
  return;
}

