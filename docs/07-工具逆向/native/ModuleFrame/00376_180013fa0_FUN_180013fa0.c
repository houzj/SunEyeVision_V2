
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_180013fa0(longlong param_1,longlong param_2)

{
  longlong lVar1;
  undefined1 *puVar2;
  char cVar3;
  int iVar4;
  int iVar5;
  undefined8 uVar6;
  undefined8 uVar7;
  longlong *plVar8;
  longlong *plVar9;
  undefined1 auStack_168 [32];
  undefined4 local_148;
  longlong *local_140;
  undefined8 local_138;
  longlong *local_130;
  undefined8 *local_128;
  undefined8 *local_120;
  undefined4 local_118;
  undefined1 local_110 [16];
  undefined8 local_100;
  undefined8 local_f8;
  undefined1 local_f0 [16];
  undefined8 local_e0;
  undefined8 local_d8;
  undefined8 local_d0;
  undefined1 local_c8;
  undefined7 uStack_c7;
  undefined8 local_b8;
  ulonglong local_b0;
  undefined1 local_a8;
  undefined7 uStack_a7;
  undefined8 local_98;
  ulonglong local_90;
  undefined1 local_88;
  undefined7 uStack_87;
  undefined8 local_78;
  ulonglong local_70;
  undefined1 local_68;
  undefined7 uStack_67;
  undefined8 local_58;
  ulonglong local_50;
  ulonglong local_48;
  
  local_d0 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_168;
  local_118 = 0;
  if (*(longlong *)(param_2 + 0x48) == 0) {
    cVar3 = FUN_18001dbc0(4);
    if (cVar3 != '\0') {
      uVar6 = FUN_18001db50();
      local_148 = 0x256;
      FUN_180015b40(uVar6,4,"[%s@%d] The SelfOutputRst.pStringRst is null",
                    "CAbstractIOObject::ProcessStringIOEx");
    }
    return -0x1ffffcec;
  }
  iVar4 = *(int *)(param_2 + 0x98);
  if (iVar4 < 1) {
LAB_180014511:
    cVar3 = FUN_18001dbc0(4);
    if (cVar3 != '\0') {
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
      local_138 = FUN_180006450(param_2 + 8);
      local_140 = (longlong *)CONCAT44(local_140._4_4_,*(undefined4 *)(param_2 + 0x98));
      local_148 = 0x2a3;
      FUN_180015b40(&DAT_1802b2230,4,
                    "[%s@%d] Subscribe type[%d] error, can not find any match, szName=%s",
                    "CAbstractIOObject::ProcessStringIOEx");
    }
    return -0x1ffffce4;
  }
  if (iVar4 < 3) {
    local_d8 = 0xf;
    local_e0 = 0;
    local_f0[0] = 0;
    FUN_180006470(local_f0,param_2 + 0xb0,0,0xffffffffffffffff);
    iVar4 = FUN_1800100f0(*(undefined8 *)(param_2 + 0x48),local_f0);
    if (iVar4 == 0) {
      return 0;
    }
    cVar3 = FUN_18001dbc0(4);
    if (cVar3 != '\0') {
      uVar6 = FUN_180006450(param_2 + 8);
      uVar7 = FUN_18001db50();
      local_148 = 0x266;
      local_140 = (longlong *)uVar6;
      FUN_180015b40(uVar7,4,"[%s@%d] Insert output[%s] value fail",
                    "CAbstractIOObject::ProcessStringIOEx");
      return iVar4;
    }
    return iVar4;
  }
  if (iVar4 != 3) goto LAB_180014511;
  if (*(undefined8 **)(param_2 + 0x110) == (undefined8 *)0x0) {
    cVar3 = FUN_18001dbc0(4);
    if (cVar3 != '\0') {
      plVar9 = (longlong *)(param_1 + 0x10);
      if (0xf < *(ulonglong *)(param_1 + 0x28)) {
        plVar9 = (longlong *)*plVar9;
      }
      uVar6 = FUN_180006450(param_2 + 8);
      uVar7 = FUN_18001db50();
      local_138 = CONCAT44(local_138._4_4_,*(undefined4 *)(param_1 + 8));
      local_148 = 0x270;
      local_140 = plVar9;
      local_130 = (longlong *)uVar6;
      FUN_180015b40(uVar7,4,"[%s@%d] ##[%s %d]## Get value[%s] failed, can not find sub moule",
                    "CAbstractIOObject::ProcessStringIOEx");
    }
    return -0x1ffffcec;
  }
  if (*(int *)(param_2 + 0x170) == 1) {
    cVar3 = (**(code **)**(undefined8 **)(param_2 + 0x110))();
    if (cVar3 == '\0') {
      if (*(longlong *)(*(longlong *)(param_2 + 0x110) + 0x10) != 0) {
        FUN_1800101a0(*(undefined8 *)(param_2 + 0x48));
        return 0;
      }
      return 0;
    }
    cVar3 = FUN_18001dbc0(1);
    if (cVar3 == '\0') {
      return -0x1ffffcec;
    }
    plVar9 = (longlong *)(param_2 + 0xd0);
    if (0xf < *(ulonglong *)(param_2 + 0xe8)) {
      plVar9 = (longlong *)*plVar9;
    }
    plVar8 = (longlong *)(param_1 + 0x10);
    if (0xf < *(ulonglong *)(param_1 + 0x28)) {
      plVar8 = (longlong *)*plVar8;
    }
    uVar6 = FUN_180006450(param_2 + 8);
    uVar7 = FUN_18001db50();
    local_138 = CONCAT44(local_138._4_4_,*(undefined4 *)(param_1 + 8));
    local_148 = 0x27a;
    local_140 = plVar8;
    local_130 = (longlong *)uVar6;
    local_128 = plVar9;
    FUN_180015b40(uVar7,1,"[%s@%d] ##[%s %d]## GetValueList(%s, %s) failed",
                  "CAbstractIOObject::ProcessStringIOEx");
    return -0x1ffffcec;
  }
  iVar4 = FUN_1800132e0();
  local_b0 = 0xf;
  local_b8 = 0;
  local_c8 = 0;
  if (iVar4 < 0) {
    iVar5 = -0x1fffffec;
LAB_1800141ef:
    cVar3 = FUN_18001dbc0(4);
    if (cVar3 != '\0') {
      local_120 = (undefined8 *)FUN_18008f870(&local_a8,iVar5);
      if (0xf < (ulonglong)local_120[3]) {
        local_120 = (undefined8 *)*local_120;
      }
      plVar9 = (longlong *)(param_2 + 0xd0);
      if (0xf < *(ulonglong *)(param_2 + 0xe8)) {
        plVar9 = (longlong *)*plVar9;
      }
      plVar8 = (longlong *)(param_1 + 0x10);
      if (0xf < *(ulonglong *)(param_1 + 0x28)) {
        plVar8 = (longlong *)*plVar8;
      }
      uVar6 = FUN_18001db50();
      local_128 = (undefined8 *)CONCAT44(local_128._4_4_,iVar4);
      local_138 = CONCAT44(local_138._4_4_,*(undefined4 *)(param_1 + 8));
      local_148 = 0x294;
      local_140 = plVar8;
      local_130 = plVar9;
      FUN_180015b40(uVar6,4,"[%s@%d] ##[%s %d]## GetValue(%s, %d) failed, error code=%s",
                    "CAbstractIOObject::ProcessStringIOEx");
      if (0xf < local_90) {
        operator_delete((void *)CONCAT71(uStack_a7,local_a8));
      }
      local_90 = 0xf;
      local_98 = 0;
      local_a8 = 0;
    }
    goto LAB_18001435a;
  }
  lVar1 = *(longlong *)(*(longlong *)(param_2 + 0x110) + 0x10);
  if (lVar1 == 0) {
    iVar5 = -0x1ffffcec;
LAB_1800142a7:
    cVar3 = FUN_18001dbc0(1);
    if (cVar3 != '\0') {
      local_120 = (undefined8 *)FUN_18008f870(&local_88,iVar5);
      if (0xf < (ulonglong)local_120[3]) {
        local_120 = (undefined8 *)*local_120;
      }
      plVar9 = (longlong *)(param_2 + 0xd0);
      if (0xf < *(ulonglong *)(param_2 + 0xe8)) {
        plVar9 = (longlong *)*plVar9;
      }
      plVar8 = (longlong *)(param_1 + 0x10);
      if (0xf < *(ulonglong *)(param_1 + 0x28)) {
        plVar8 = (longlong *)*plVar8;
      }
      uVar6 = FUN_18001db50();
      local_128 = (undefined8 *)CONCAT44(local_128._4_4_,iVar4);
      local_138 = CONCAT44(local_138._4_4_,*(undefined4 *)(param_1 + 8));
      local_148 = 0x290;
      local_140 = plVar8;
      local_130 = plVar9;
      FUN_180015b40(uVar6,1,"[%s@%d] ##[%s %d]## GetValue(%s, %d) failed, error code=%s",
                    "CAbstractIOObject::ProcessStringIOEx");
      if (0xf < local_70) {
        operator_delete((void *)CONCAT71(uStack_87,local_88));
      }
      local_70 = 0xf;
      local_78 = 0;
      local_88 = 0;
    }
  }
  else {
    if (iVar4 < *(int *)(lVar1 + 0x30)) {
      puVar2 = *(undefined1 **)(*(longlong *)(lVar1 + 0x38) + 8 + (longlong)iVar4 * 8);
      if (&local_c8 != puVar2) {
        FUN_180006470(&local_c8,puVar2,0,0xffffffffffffffff);
      }
    }
    else {
      iVar5 = -0x1fffffec;
      if (*(int *)(lVar1 + 0x30) == 0) {
        iVar5 = -0x1ffffcec;
      }
      if (iVar5 != 0) {
        if ((iVar5 != -0x1ffffcec) && (iVar5 != -0x1ffffce5)) goto LAB_1800141ef;
        goto LAB_1800142a7;
      }
    }
    local_f8 = 0xf;
    local_100 = 0;
    local_110[0] = 0;
    FUN_180006470(local_110,&local_c8,0,0xffffffffffffffff);
    iVar5 = FUN_1800100f0(*(undefined8 *)(param_2 + 0x48),local_110);
    if ((iVar5 != 0) && (cVar3 = FUN_18001dbc0(4), cVar3 != '\0')) {
      local_128 = (undefined8 *)FUN_18008f870(&local_68,iVar5);
      if (0xf < (ulonglong)local_128[3]) {
        local_128 = (undefined8 *)*local_128;
      }
      plVar9 = (longlong *)(param_1 + 0x10);
      if (0xf < *(ulonglong *)(param_1 + 0x28)) {
        plVar9 = (longlong *)*plVar9;
      }
      plVar8 = (longlong *)FUN_180006450(param_2 + 8);
      uVar6 = FUN_18001db50();
      local_138 = CONCAT44(local_138._4_4_,*(undefined4 *)(param_1 + 8));
      local_148 = 0x29c;
      local_140 = plVar9;
      local_130 = plVar8;
      FUN_180015b40(uVar6,4,"[%s@%d] ##[%s %d]## InsertValue[%s] failed, error code=%s",
                    "CAbstractIOObject::ProcessStringIOEx");
      if (0xf < local_50) {
        operator_delete((void *)CONCAT71(uStack_67,local_68));
      }
      local_50 = 0xf;
      local_58 = 0;
      local_68 = 0;
    }
  }
LAB_18001435a:
  if (0xf < local_b0) {
    operator_delete((void *)CONCAT71(uStack_c7,local_c8));
    return iVar5;
  }
  return iVar5;
}

