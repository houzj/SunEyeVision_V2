
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

ulonglong VM_M_BatchMoveOutFromGroup(undefined4 param_1,longlong param_2,int param_3)

{
  undefined4 uVar1;
  char cVar2;
  uint uVar3;
  ulonglong uVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  ulonglong uVar7;
  longlong lVar8;
  undefined1 auStack_98 [32];
  undefined4 local_78;
  undefined8 *local_70;
  int local_68;
  void *local_58 [3];
  ulonglong local_40;
  ulonglong local_38;
  
                    /* 0x13fa20  37  VM_M_BatchMoveOutFromGroup */
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  lVar8 = (longlong)param_3;
  if (param_2 == 0) {
    uVar4 = 0xe0000001;
  }
  else {
    cVar2 = FUN_18001dbc0(2);
    if (cVar2 != '\0') {
      uVar5 = FUN_18001db50();
      local_70 = (undefined8 *)CONCAT44(local_70._4_4_,param_1);
      local_78 = 0x5c2;
      local_68 = param_3;
      FUN_180015b40(uVar5,2,"[%s@%d] VM_M_BatchMoveOutFromGroup(nGroupId=%d, nArrySize=%d)",
                    "VM_M_BatchMoveOutFromGroup");
    }
    cVar2 = FUN_18001dbc0(2);
    if (cVar2 != '\0') {
      uVar5 = FUN_18001db50();
      local_78 = 0x5c4;
      FUN_180015b40(uVar5,2,"[%s@%d] Node list:","VM_M_BatchMoveOutFromGroup");
    }
    uVar7 = 0;
    uVar4 = uVar7;
    if (0 < param_3) {
      do {
        cVar2 = FUN_18001dbc0(2);
        if (cVar2 != '\0') {
          if ((DAT_1802b2218 & 1) == 0) {
            DAT_1802b2218 = DAT_1802b2218 | 1;
            _DAT_1802b2230 = 1;
            DAT_1802b2238 = 0;
            DAT_1802b2240 = 0;
            uRam00000001802b2248 = 0;
            DAT_1802b2250 = 0;
            uRam00000001802b2258 = 0;
            DAT_1802b2260 = 0;
            uRam00000001802b2268 = 0;
            _DAT_1802b2270 = 0;
            atexit(thunk_FUN_18001da80);
          }
          local_70 = (undefined8 *)CONCAT44(local_70._4_4_,*(undefined4 *)(param_2 + uVar4 * 4));
          local_78 = 0x5c7;
          FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] %d ","VM_M_BatchMoveOutFromGroup");
        }
        uVar4 = uVar4 + 1;
      } while ((longlong)uVar4 < lVar8);
    }
    if ((DAT_1802b22c0 & 1) == 0) {
      DAT_1802b22c0 = DAT_1802b22c0 | 1;
      FUN_18003fe10();
      atexit(thunk_FUN_180040190);
    }
    uVar4 = uVar7;
    if (0 < lVar8) {
      do {
        uVar1 = *(undefined4 *)(param_2 + uVar7 * 4);
        if ((DAT_1802b2888 & 1) == 0) {
          DAT_1802b2888 = DAT_1802b2888 | 1;
          FUN_180108350();
          atexit(thunk_FUN_180108610);
        }
        uVar3 = FUN_180111750(&DAT_1802b2890,param_1,uVar1);
        uVar4 = (ulonglong)uVar3;
      } while ((uVar3 == 0) && (uVar7 = uVar7 + 1, (longlong)uVar7 < lVar8));
    }
    cVar2 = FUN_18001dbc0(2);
    if (cVar2 != '\0') {
      puVar6 = (undefined8 *)FUN_18008f870(local_58,uVar4);
      if (0xf < (ulonglong)puVar6[3]) {
        puVar6 = (undefined8 *)*puVar6;
      }
      if ((DAT_1802b2218 & 1) == 0) {
        DAT_1802b2218 = DAT_1802b2218 | 1;
        _DAT_1802b2230 = 1;
        DAT_1802b2238 = 0;
        DAT_1802b2240 = 0;
        uRam00000001802b2248 = 0;
        DAT_1802b2250 = 0;
        uRam00000001802b2258 = 0;
        DAT_1802b2260 = 0;
        uRam00000001802b2268 = 0;
        _DAT_1802b2270 = 0;
        atexit(thunk_FUN_18001da80);
      }
      local_78 = 0x5cc;
      local_70 = puVar6;
      FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] return code: %s","VM_M_BatchMoveOutFromGroup");
      if (0xf < local_40) {
        operator_delete(local_58[0]);
      }
    }
  }
  return uVar4;
}

