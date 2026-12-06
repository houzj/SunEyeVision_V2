
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined4
VM_M_GetSolutionDescData
          (undefined8 param_1,int param_2,undefined8 param_3,undefined4 param_4,undefined4 *param_5)

{
  longlong lVar1;
  undefined4 uVar2;
  char cVar3;
  undefined4 uVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  longlong lVar7;
  undefined1 *puVar8;
  longlong lVar9;
  undefined1 auStack_d8 [32];
  undefined4 local_b8;
  undefined8 *local_b0;
  undefined4 local_a8;
  undefined4 local_98 [2];
  undefined1 local_90;
  undefined7 uStack_8f;
  undefined8 local_80;
  ulonglong local_78;
  char local_70 [32];
  ulonglong local_50;
  longlong lVar10;
  
                    /* 0x147b20  138  VM_M_GetSolutionDescData */
  local_50 = DAT_1802a6230 ^ (ulonglong)auStack_d8;
  cVar3 = FUN_18001dbc0(2);
  if (cVar3 != '\0') {
    uVar5 = FUN_18001db50();
    local_b0 = (undefined8 *)CONCAT44(local_b0._4_4_,param_2);
    local_b8 = 0xb39;
    local_a8 = param_4;
    FUN_180015b40(uVar5,2,"[%s@%d] VM_M_GetSolutionDescData(nArrySize=%d, nDataBuffLen=%d)",
                  "VM_M_GetSolutionDescData");
  }
  if (0 < param_2) {
    local_78 = 0xf;
    local_80 = 0;
    local_90 = 0;
    FUN_180006300(&local_90,&DAT_18021cf35,0);
    lVar7 = 0;
    if (0 < param_2) {
      do {
        local_70[0] = '\0';
        local_70[1] = '\0';
        local_70[2] = '\0';
        local_70[3] = '\0';
        local_70[4] = '\0';
        local_70[5] = '\0';
        local_70[6] = '\0';
        local_70[7] = '\0';
        local_70[8] = '\0';
        local_70[9] = '\0';
        local_70[10] = '\0';
        local_70[0xb] = '\0';
        local_70[0xc] = '\0';
        local_70[0xd] = '\0';
        local_70[0xe] = '\0';
        local_70[0xf] = '\0';
        local_70[0x10] = '\0';
        local_70[0x11] = '\0';
        local_70[0x12] = '\0';
        local_70[0x13] = '\0';
        local_70[0x14] = '\0';
        local_70[0x15] = '\0';
        local_70[0x16] = '\0';
        local_70[0x17] = '\0';
        local_70[0x18] = '\0';
        local_70[0x19] = '\0';
        local_70[0x1a] = '\0';
        local_70[0x1b] = '\0';
        local_70[0x1c] = '\0';
        local_70[0x1d] = '\0';
        local_70[0x1e] = '\0';
        local_70[0x1f] = 0;
        sprintf_s(local_70,0x20,"%d ");
        if (local_70[0] == '\0') {
          lVar9 = 0;
        }
        else {
          lVar10 = -1;
          do {
            lVar9 = lVar10 + 1;
            lVar1 = lVar10 + 1;
            lVar10 = lVar9;
          } while (local_70[lVar1] != '\0');
        }
        FUN_18001f5e0(&local_90,local_70,lVar9);
        lVar7 = lVar7 + 1;
      } while (lVar7 < param_2);
    }
    cVar3 = FUN_18001dbc0(2);
    if (cVar3 != '\0') {
      puVar8 = &local_90;
      if (0xf < local_78) {
        puVar8 = (undefined1 *)CONCAT71(uStack_8f,local_90);
      }
      if ((DAT_1802b2218 & 1) == 0) {
        DAT_1802b2218 = DAT_1802b2218 | 1;
        DAT_1802b2238 = 0;
        _DAT_1802b2270 = 0;
        _DAT_1802b2230 = 1;
        DAT_1802b2240 = 0;
        uRam00000001802b2248 = 0;
        DAT_1802b2250 = 0;
        uRam00000001802b2258 = 0;
        DAT_1802b2260 = 0;
        uRam00000001802b2268 = 0;
        atexit(thunk_FUN_18001da80);
      }
      local_b8 = 0xb44;
      local_b0 = (undefined8 *)puVar8;
      FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] Procedure Ids: %s","VM_M_GetSolutionDescData");
    }
    if (0xf < local_78) {
      operator_delete((void *)CONCAT71(uStack_8f,local_90));
    }
  }
  local_98[0] = 0;
  if ((DAT_1802b22c0 & 1) == 0) {
    DAT_1802b22c0 = DAT_1802b22c0 | 1;
    FUN_18003fe10();
    atexit(thunk_FUN_180040190);
  }
  local_b0 = (undefined8 *)local_98;
  local_b8 = param_4;
  uVar4 = FUN_18006d520();
  uVar2 = local_98[0];
  if (param_5 != (undefined4 *)0x0) {
    *param_5 = local_98[0];
  }
  cVar3 = FUN_18001dbc0(2);
  if (cVar3 != '\0') {
    if ((DAT_1802b2218 & 1) == 0) {
      DAT_1802b2218 = DAT_1802b2218 | 1;
      DAT_1802b2238 = 0;
      _DAT_1802b2270 = 0;
      _DAT_1802b2230 = 1;
      DAT_1802b2240 = 0;
      uRam00000001802b2248 = 0;
      DAT_1802b2250 = 0;
      uRam00000001802b2258 = 0;
      DAT_1802b2260 = 0;
      uRam00000001802b2268 = 0;
      atexit(thunk_FUN_18001da80);
    }
    local_b0 = (undefined8 *)CONCAT44(local_b0._4_4_,uVar2);
    local_b8 = 0xb4f;
    FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] Real data len: %d","VM_M_GetSolutionDescData");
  }
  cVar3 = FUN_18001dbc0(2);
  if (cVar3 != '\0') {
    puVar6 = (undefined8 *)FUN_18008f870(&local_90,uVar4);
    if (0xf < (ulonglong)puVar6[3]) {
      puVar6 = (undefined8 *)*puVar6;
    }
    if ((DAT_1802b2218 & 1) == 0) {
      DAT_1802b2218 = DAT_1802b2218 | 1;
      DAT_1802b2238 = 0;
      _DAT_1802b2270 = 0;
      _DAT_1802b2230 = 1;
      DAT_1802b2240 = 0;
      uRam00000001802b2248 = 0;
      DAT_1802b2250 = 0;
      uRam00000001802b2258 = 0;
      DAT_1802b2260 = 0;
      uRam00000001802b2268 = 0;
      atexit(thunk_FUN_18001da80);
    }
    local_b8 = 0xb50;
    local_b0 = puVar6;
    FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] return code: %s","VM_M_GetSolutionDescData");
    if (0xf < local_78) {
      operator_delete((void *)CONCAT71(uStack_8f,local_90));
    }
  }
  return uVar4;
}

