
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_180015440(longlong param_1,longlong param_2)

{
  longlong lVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  undefined8 uVar5;
  int iVar6;
  longlong *plVar7;
  longlong *plVar8;
  undefined4 uVar9;
  undefined1 auStack_f8 [32];
  undefined4 local_d8;
  longlong local_d0;
  undefined8 local_c8;
  longlong local_c0;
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
  local_a8 = 0;
  if (*(longlong *)(param_2 + 0x88) == 0) {
    cVar2 = FUN_18001dbc0(4);
    if (cVar2 != '\0') {
      uVar4 = FUN_18001db50();
      local_d8 = 0x36f;
      FUN_180015b40(uVar4,4,"[%s@%d] The SelfOutputRst.pFloatRst is null",
                    "CAbstractIOObject::ProcessDoubleIOEx");
    }
    return -0x1ffffcec;
  }
  iVar3 = *(int *)(param_2 + 0x98);
  if (0 < iVar3) {
    if (iVar3 < 3) {
      iVar3 = FUN_18000fe80(*(longlong *)(param_2 + 0x88),(int)*(undefined8 *)(param_2 + 0xa8));
      if (iVar3 == 0) {
        return 0;
      }
      cVar2 = FUN_18001dbc0(4);
      if (cVar2 == '\0') {
        return iVar3;
      }
      uVar4 = FUN_180006450(param_2 + 8);
      uVar5 = FUN_18001db50();
      local_d8 = 0x37f;
      local_d0 = uVar4;
      FUN_180015b40(uVar5,4,"[%s@%d] Insert output[%s] value fail",
                    "CAbstractIOObject::ProcessDoubleIOEx");
      return iVar3;
    }
    if (iVar3 == 3) {
      if (*(undefined8 **)(param_2 + 0x150) == (undefined8 *)0x0) {
        cVar2 = FUN_18001dbc0(4);
        if (cVar2 != '\0') {
          plVar8 = (longlong *)(param_1 + 0x10);
          if (0xf < *(ulonglong *)(param_1 + 0x28)) {
            plVar8 = (longlong *)*plVar8;
          }
          uVar4 = FUN_180006450(param_2 + 8);
          uVar5 = FUN_18001db50();
          local_c8 = CONCAT44(local_c8._4_4_,*(undefined4 *)(param_1 + 8));
          local_d8 = 0x389;
          local_d0 = (longlong)plVar8;
          local_c0 = uVar4;
          FUN_180015b40(uVar5,4,"[%s@%d] ##[%s %d]## Get value[%s] failed, can not find sub moule",
                        "CAbstractIOObject::ProcessDoubleIOEx");
        }
      }
      else {
        if (*(int *)(param_2 + 0x170) != 1) {
          iVar3 = FUN_1800132e0();
          uVar9 = 0;
          if (iVar3 < 0) {
            iVar6 = -0x1fffffec;
LAB_180015688:
            cVar2 = FUN_18001dbc0(4);
            if (cVar2 == '\0') {
              return iVar6;
            }
            local_b0 = (undefined8 *)FUN_18008f870(local_98,iVar6);
            if (0xf < (ulonglong)local_b0[3]) {
              local_b0 = (undefined8 *)*local_b0;
            }
            plVar8 = (longlong *)(param_2 + 0xd0);
            if (0xf < *(ulonglong *)(param_2 + 0xe8)) {
              plVar8 = (longlong *)*plVar8;
            }
            plVar7 = (longlong *)(param_1 + 0x10);
            if (0xf < *(ulonglong *)(param_1 + 0x28)) {
              plVar7 = (longlong *)*plVar7;
            }
            uVar4 = FUN_18001db50();
            local_b8 = (undefined8 *)CONCAT44(local_b8._4_4_,iVar3);
            local_c8 = CONCAT44(local_c8._4_4_,*(undefined4 *)(param_1 + 8));
            local_d8 = 0x3ad;
            local_d0 = (longlong)plVar7;
            local_c0 = (longlong)plVar8;
            FUN_180015b40(uVar4,4,"[%s@%d] ##[%s %d]## GetValue(%s, %d) failed, error code=%s",
                          "CAbstractIOObject::ProcessDoubleIOEx");
            if (local_80 < 0x10) {
              return iVar6;
            }
            operator_delete(local_98[0]);
            return iVar6;
          }
          lVar1 = *(longlong *)(*(longlong *)(param_2 + 0x150) + 0x10);
          if (lVar1 == 0) {
            iVar6 = -0x1ffffcec;
LAB_180015732:
            cVar2 = FUN_18001dbc0(1);
            if (cVar2 == '\0') {
              return iVar6;
            }
            local_b0 = (undefined8 *)FUN_18008f870(local_78,iVar6);
            if (0xf < (ulonglong)local_b0[3]) {
              local_b0 = (undefined8 *)*local_b0;
            }
            plVar8 = (longlong *)(param_2 + 0xd0);
            if (0xf < *(ulonglong *)(param_2 + 0xe8)) {
              plVar8 = (longlong *)*plVar8;
            }
            plVar7 = (longlong *)(param_1 + 0x10);
            if (0xf < *(ulonglong *)(param_1 + 0x28)) {
              plVar7 = (longlong *)*plVar7;
            }
            uVar4 = FUN_18001db50();
            local_b8 = (undefined8 *)CONCAT44(local_b8._4_4_,iVar3);
            local_c8 = CONCAT44(local_c8._4_4_,*(undefined4 *)(param_1 + 8));
            local_d8 = 0x3a9;
            local_d0 = (longlong)plVar7;
            local_c0 = (longlong)plVar8;
            FUN_180015b40(uVar4,1,"[%s@%d] ##[%s %d]## GetValue(%s, %d) failed, error code=%s",
                          "CAbstractIOObject::ProcessDoubleIOEx");
            if (local_60 < 0x10) {
              return iVar6;
            }
            operator_delete(local_78[0]);
            return iVar6;
          }
          if (iVar3 < *(int *)(lVar1 + 0x78)) {
            uVar9 = (undefined4)
                    *(undefined8 *)(*(longlong *)(lVar1 + 0x80) + 8 + (longlong)iVar3 * 8);
          }
          else {
            iVar6 = -0x1fffffec;
            if (*(int *)(lVar1 + 0x78) == 0) {
              iVar6 = -0x1ffffcec;
            }
            if (iVar6 != 0) {
              if ((iVar6 != -0x1ffffcec) && (iVar6 != -0x1ffffce5)) goto LAB_180015688;
              goto LAB_180015732;
            }
          }
          iVar3 = FUN_18000fe80(*(undefined8 *)(param_2 + 0x88),uVar9);
          if (iVar3 == 0) {
            return 0;
          }
          cVar2 = FUN_18001dbc0(4);
          if (cVar2 == '\0') {
            return iVar3;
          }
          local_b8 = (undefined8 *)FUN_18008f870(local_58,iVar3);
          if (0xf < (ulonglong)local_b8[3]) {
            local_b8 = (undefined8 *)*local_b8;
          }
          plVar8 = (longlong *)(param_1 + 0x10);
          if (0xf < *(ulonglong *)(param_1 + 0x28)) {
            plVar8 = (longlong *)*plVar8;
          }
          uVar4 = FUN_180006450(param_2 + 8);
          uVar5 = FUN_18001db50();
          local_c8 = CONCAT44(local_c8._4_4_,*(undefined4 *)(param_1 + 8));
          local_d8 = 0x3b5;
          local_d0 = (longlong)plVar8;
          local_c0 = uVar4;
          FUN_180015b40(uVar5,4,"[%s@%d] ##[%s %d]## InsertValue[%s] failed, error code=%s",
                        "CAbstractIOObject::ProcessDoubleIOEx");
          if (local_40 < 0x10) {
            return iVar3;
          }
          operator_delete(local_58[0]);
          return iVar3;
        }
        cVar2 = (**(code **)**(undefined8 **)(param_2 + 0x150))();
        if (cVar2 == '\0') {
          if (*(longlong *)(*(longlong *)(param_2 + 0x150) + 0x10) == 0) {
            return 0;
          }
          FUN_18000ff50(*(undefined8 *)(param_2 + 0x88));
          return 0;
        }
        cVar2 = FUN_18001dbc0(1);
        if (cVar2 != '\0') {
          plVar8 = (longlong *)(param_2 + 0xd0);
          if (0xf < *(ulonglong *)(param_2 + 0xe8)) {
            plVar8 = (longlong *)*plVar8;
          }
          plVar7 = (longlong *)(param_1 + 0x10);
          if (0xf < *(ulonglong *)(param_1 + 0x28)) {
            plVar7 = (longlong *)*plVar7;
          }
          uVar4 = FUN_180006450(param_2 + 8);
          uVar5 = FUN_18001db50();
          local_c8 = CONCAT44(local_c8._4_4_,*(undefined4 *)(param_1 + 8));
          local_d8 = 0x393;
          local_d0 = (longlong)plVar7;
          local_c0 = uVar4;
          local_b8 = plVar8;
          FUN_180015b40(uVar5,1,"[%s@%d] ##[%s %d]## GetValueList(%s, %s) failed",
                        "CAbstractIOObject::ProcessDoubleIOEx");
          return -0x1ffffcec;
        }
      }
      return -0x1ffffcec;
    }
  }
  cVar2 = FUN_18001dbc0(4);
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
    local_c8 = FUN_180006450(param_2 + 8);
    local_d0 = CONCAT44(local_d0._4_4_,*(undefined4 *)(param_2 + 0x98));
    local_d8 = 0x3bc;
    FUN_180015b40(&DAT_1802b2230,4,
                  "[%s@%d] Subscribe type[%d] error, can not find any match, szName=%s",
                  "CAbstractIOObject::ProcessDoubleIOEx");
  }
  return -0x1ffffce4;
}

