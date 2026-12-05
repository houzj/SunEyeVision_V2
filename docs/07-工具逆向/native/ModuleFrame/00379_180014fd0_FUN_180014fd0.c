
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_180014fd0(longlong param_1,longlong param_2)

{
  char cVar1;
  int iVar2;
  int iVar3;
  undefined8 uVar4;
  undefined8 uVar5;
  longlong *plVar6;
  longlong *plVar7;
  longlong lVar8;
  undefined1 auStack_f8 [32];
  undefined4 local_d8;
  longlong *local_d0;
  undefined8 local_c8;
  longlong *local_c0;
  undefined8 *local_b8;
  undefined8 *local_b0;
  undefined4 local_a8;
  undefined8 local_a0;
  void *local_98 [3];
  ulonglong local_80;
  void *local_78 [3];
  ulonglong local_60;
  void *local_58 [3];
  ulonglong local_40;
  ulonglong local_38;
  
  local_a0 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_f8;
  plVar7 = (longlong *)0x0;
  local_a8 = 0;
  if (*(longlong *)(param_2 + 0x78) == 0) {
    cVar1 = FUN_18001dbc0(4);
    if (cVar1 != '\0') {
      uVar4 = FUN_18001db50();
      local_d8 = 0x331;
      FUN_180015b40(uVar4,4,"[%s@%d] The SelfOutputRst.pByteArrayRst is null",
                    "CAbstractIOObject::ProcessByteArrayIOEx");
    }
    return -0x1ffffcec;
  }
  if (*(int *)(param_2 + 0x98) != 3) {
    cVar1 = FUN_18001dbc0(4);
    if (cVar1 != '\0') {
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
      local_c8 = FUN_180006450(param_2 + 8);
      local_d0 = (longlong *)CONCAT44(local_d0._4_4_,*(undefined4 *)(param_2 + 0x98));
      local_d8 = 0x35f;
      FUN_180015b40(&DAT_1802b2230,4,
                    "[%s@%d] Subscribe type[%d] error, can not find any match, szName=%s",
                    "CAbstractIOObject::ProcessByteArrayIOEx");
    }
    return -0x1ffffce4;
  }
  if (*(longlong *)(param_2 + 0x140) == 0) {
    cVar1 = FUN_18001dbc0(4);
    if (cVar1 != '\0') {
      plVar7 = (longlong *)(param_1 + 0x10);
      if (0xf < *(ulonglong *)(param_1 + 0x28)) {
        plVar7 = (longlong *)*plVar7;
      }
      uVar4 = FUN_180006450(param_2 + 8);
      uVar5 = FUN_18001db50();
      local_c8 = CONCAT44(local_c8._4_4_,*(undefined4 *)(param_1 + 8));
      local_d8 = 0x340;
      local_d0 = plVar7;
      local_c0 = (longlong *)uVar4;
      FUN_180015b40(uVar5,4,"[%s@%d] ##[%s %d]## Get value[%s] failed, can not find sub moule",
                    "CAbstractIOObject::ProcessByteArrayIOEx");
    }
    return -0x1ffffcec;
  }
  iVar2 = FUN_1800132e0();
  if (iVar2 < 0) {
    iVar3 = -0x1fffffec;
LAB_1800151eb:
    cVar1 = FUN_18001dbc0(4);
    if (cVar1 == '\0') {
      return iVar3;
    }
    local_b0 = (undefined8 *)FUN_18008f870(local_98,iVar3);
    if (0xf < (ulonglong)local_b0[3]) {
      local_b0 = (undefined8 *)*local_b0;
    }
    plVar7 = (longlong *)(param_2 + 0xd0);
    if (0xf < *(ulonglong *)(param_2 + 0xe8)) {
      plVar7 = (longlong *)*plVar7;
    }
    plVar6 = (longlong *)(param_1 + 0x10);
    if (0xf < *(ulonglong *)(param_1 + 0x28)) {
      plVar6 = (longlong *)*plVar6;
    }
    uVar4 = FUN_18001db50();
    local_b8 = (undefined8 *)CONCAT44(local_b8._4_4_,iVar2);
    local_c8 = CONCAT44(local_c8._4_4_,*(undefined4 *)(param_1 + 8));
    local_d8 = 0x352;
    local_d0 = plVar6;
    local_c0 = plVar7;
    FUN_180015b40(uVar4,4,"[%s@%d] ##[%s %d]## GetValue(%s, %d) failed, error code=%s",
                  "CAbstractIOObject::ProcessByteArrayIOEx");
    goto joined_r0x000180015402;
  }
  lVar8 = *(longlong *)(*(longlong *)(param_2 + 0x140) + 0x10);
  if (lVar8 == 0) {
    iVar3 = -0x1ffffcec;
LAB_18001528f:
    cVar1 = FUN_18001dbc0(1);
    if (cVar1 == '\0') {
      return iVar3;
    }
    local_b0 = (undefined8 *)FUN_18008f870(local_78,iVar3);
    if (0xf < (ulonglong)local_b0[3]) {
      local_b0 = (undefined8 *)*local_b0;
    }
    plVar7 = (longlong *)(param_2 + 0xd0);
    if (0xf < *(ulonglong *)(param_2 + 0xe8)) {
      plVar7 = (longlong *)*plVar7;
    }
    plVar6 = (longlong *)(param_1 + 0x10);
    if (0xf < *(ulonglong *)(param_1 + 0x28)) {
      plVar6 = (longlong *)*plVar6;
    }
    uVar4 = FUN_18001db50();
    local_b8 = (undefined8 *)CONCAT44(local_b8._4_4_,iVar2);
    local_c8 = CONCAT44(local_c8._4_4_,*(undefined4 *)(param_1 + 8));
    local_d8 = 0x34e;
    local_d0 = plVar6;
    local_c0 = plVar7;
    FUN_180015b40(uVar4,1,"[%s@%d] ##[%s %d]## GetValue(%s, %d) failed, error code=%s",
                  "CAbstractIOObject::ProcessByteArrayIOEx");
    local_98[0] = local_78[0];
    local_80 = local_60;
  }
  else {
    if (iVar2 < *(int *)(lVar8 + 0x58)) {
      plVar6 = *(longlong **)
                (*(longlong *)(*(longlong *)(lVar8 + 0x60) + 8 + (longlong)iVar2 * 8) + 0x18);
      plVar7 = plVar6;
      if (0xf < (ulonglong)plVar6[3]) {
        plVar7 = (longlong *)*plVar6;
      }
      lVar8 = plVar6[2];
    }
    else {
      iVar3 = -0x1fffffec;
      if (*(int *)(lVar8 + 0x58) == 0) {
        iVar3 = -0x1ffffcec;
      }
      lVar8 = (longlong)plVar7;
      if (iVar3 != 0) {
        if ((iVar3 != -0x1ffffcec) && (iVar3 != -0x1ffffce5)) goto LAB_1800151eb;
        goto LAB_18001528f;
      }
    }
    iVar3 = FUN_180010250(*(undefined8 *)(param_2 + 0x78),plVar7,lVar8);
    if (iVar3 == 0) {
      return 0;
    }
    cVar1 = FUN_18001dbc0(4);
    if (cVar1 == '\0') {
      return iVar3;
    }
    local_b8 = (undefined8 *)FUN_18008f870(local_58,iVar3);
    if (0xf < (ulonglong)local_b8[3]) {
      local_b8 = (undefined8 *)*local_b8;
    }
    plVar7 = (longlong *)(param_1 + 0x10);
    if (0xf < *(ulonglong *)(param_1 + 0x28)) {
      plVar7 = (longlong *)*plVar7;
    }
    plVar6 = (longlong *)FUN_180006450(param_2 + 8);
    uVar4 = FUN_18001db50();
    local_c8 = CONCAT44(local_c8._4_4_,*(undefined4 *)(param_1 + 8));
    local_d8 = 0x359;
    local_d0 = plVar7;
    local_c0 = plVar6;
    FUN_180015b40(uVar4,4,"[%s@%d] ##[%s %d]## InsertValue[%s] failed, error code=%s",
                  "CAbstractIOObject::ProcessByteArrayIOEx");
    local_98[0] = local_58[0];
    local_80 = local_40;
  }
joined_r0x000180015402:
  if (0xf < local_80) {
    operator_delete(local_98[0]);
  }
  return iVar3;
}

