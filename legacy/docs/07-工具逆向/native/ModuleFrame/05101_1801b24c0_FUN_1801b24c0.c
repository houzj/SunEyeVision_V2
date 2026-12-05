
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_1801b24c0(undefined8 param_1,longlong param_2,undefined4 *param_3)

{
  code *pcVar1;
  char cVar2;
  undefined8 uVar3;
  undefined8 uVar4;
  ulonglong uVar5;
  undefined8 *****pppppuVar6;
  undefined8 *_Src;
  ulonglong uVar7;
  uint uVar8;
  ulonglong uVar9;
  bool bVar10;
  undefined1 auStack_128 [32];
  undefined1 local_108 [16];
  undefined4 local_f8;
  undefined4 uStack_f4;
  undefined4 uStack_f0;
  undefined4 uStack_ec;
  undefined4 local_e8;
  undefined8 local_e0;
  undefined8 ****local_d8 [2];
  ulonglong local_c8;
  ulonglong local_c0;
  undefined1 local_b8;
  undefined7 uStack_b7;
  undefined8 local_a8;
  ulonglong local_a0;
  undefined1 local_98;
  undefined7 uStack_97;
  undefined8 local_88;
  ulonglong local_80;
  void *local_78 [3];
  ulonglong local_60;
  ulonglong local_40;
  
  local_e0 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_128;
  uVar5 = 0;
  local_e8 = 0;
  cVar2 = FUN_1801b0930(param_1,*(undefined8 *)(param_2 + 0x18));
  if (cVar2 == '\0') {
    local_108[0] = 0;
    uVar3 = FUN_180193b80(local_78,2,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\descriptor_database.cc"
                          ,0x39);
    uVar4 = *(undefined8 *)(param_2 + 0x18);
    uVar3 = FUN_180193d70(uVar3,"File already exists in database: ");
    uVar4 = FUN_180193cb0(uVar3,uVar4);
    FUN_180193ca0(local_108,uVar4);
    uVar5 = FUN_180193c40(local_78);
    return uVar5 & 0xffffffffffffff00;
  }
  bVar10 = (*(uint *)(param_2 + 0x10) >> 1 & 1) == 0;
  if (bVar10) {
    local_80 = 0xf;
    local_88 = 0;
    local_98 = 0;
    _Src = (undefined8 *)&local_98;
  }
  else {
    local_a0 = 0xf;
    local_a8 = 0;
    local_b8 = 0;
    FUN_180006470(&local_b8,*(undefined8 *)(param_2 + 0x20),0,0xffffffffffffffff);
    _Src = (undefined8 *)&local_b8;
  }
  local_c0 = 0xf;
  local_c8 = 0;
  local_d8[0] = (undefined8 ****)((ulonglong)local_d8[0] & 0xffffffffffffff00);
  if ((ulonglong)_Src[3] < 0x10) {
    if (_Src[2] + 1 != 0) {
      memmove(local_d8,_Src,_Src[2] + 1);
    }
  }
  else {
    local_d8[0] = (undefined8 ****)*_Src;
    *_Src = 0;
  }
  local_c8 = _Src[2];
  local_c0 = _Src[3];
  _Src[3] = 0xf;
  _Src[2] = 0;
  *(undefined1 *)_Src = 0;
  if (bVar10) {
    if (0xf < local_80) {
      operator_delete((void *)CONCAT71(uStack_97,local_98));
    }
    local_80 = 0xf;
    local_88 = 0;
    local_98 = 0;
  }
  if (!bVar10) {
    if (0xf < local_a0) {
      operator_delete((void *)CONCAT71(uStack_b7,local_b8));
    }
    local_a0 = 0xf;
    local_a8 = 0;
    local_b8 = 0;
  }
  if (local_c8 != 0) {
    if (-local_c8 - 1 < 2) {
      std::_Xlength_error("string too long");
      pcVar1 = (code *)swi(3);
      uVar5 = (*pcVar1)();
      return uVar5;
    }
    uVar7 = local_c8 + 1;
    if (uVar7 == 0xffffffffffffffff) {
      std::_Xlength_error("string too long");
      pcVar1 = (code *)swi(3);
      uVar5 = (*pcVar1)();
      return uVar5;
    }
    if (local_c0 < uVar7) {
      FUN_180006770(local_d8,uVar7,local_c8);
    }
    else if (uVar7 == 0) {
      local_c8 = 0;
      pppppuVar6 = local_d8;
      if (0xf < local_c0) {
        pppppuVar6 = (undefined8 *****)local_d8[0];
      }
      *(undefined1 *)pppppuVar6 = 0;
    }
    if (uVar7 != 0) {
      pppppuVar6 = local_d8;
      if (0xf < local_c0) {
        pppppuVar6 = (undefined8 *****)local_d8[0];
      }
      *(undefined1 *)((longlong)pppppuVar6 + local_c8) = 0x2e;
      pppppuVar6 = local_d8;
      if (0xf < local_c0) {
        pppppuVar6 = (undefined8 *****)local_d8[0];
      }
      local_c8 = uVar7;
      *(undefined1 *)(uVar7 + (longlong)pppppuVar6) = 0;
    }
  }
  uVar7 = uVar5;
  uVar9 = uVar5;
  if (0 < *(int *)(param_2 + 0x68)) {
    do {
      local_f8 = *param_3;
      uStack_f4 = param_3[1];
      uStack_f0 = param_3[2];
      uStack_ec = param_3[3];
      uVar4 = FUN_1801a2cd0(local_78,local_d8,
                            *(undefined8 *)
                             (*(longlong *)(*(longlong *)(param_2 + 0x70) + 8 + uVar7) + 0x18));
      cVar2 = FUN_1801b2a70(param_1,uVar4,&local_f8);
      if (0xf < local_60) {
        operator_delete(local_78[0]);
      }
      if (cVar2 == '\0') goto LAB_1801b2945;
      local_f8 = *param_3;
      uStack_f4 = param_3[1];
      uStack_f0 = param_3[2];
      uStack_ec = param_3[3];
      cVar2 = FUN_1801b2990(param_1,*(undefined8 *)(*(longlong *)(param_2 + 0x70) + 8 + uVar7),
                            &local_f8);
      if (cVar2 == '\0') goto LAB_1801b2945;
      uVar8 = (int)uVar9 + 1;
      uVar7 = uVar7 + 8;
      uVar9 = (ulonglong)uVar8;
    } while ((int)uVar8 < *(int *)(param_2 + 0x68));
  }
  uVar7 = uVar5;
  uVar9 = uVar5;
  if (0 < *(int *)(param_2 + 0x80)) {
    do {
      local_f8 = *param_3;
      uStack_f4 = param_3[1];
      uStack_f0 = param_3[2];
      uStack_ec = param_3[3];
      uVar4 = FUN_1801a2cd0(local_78,local_d8,
                            *(undefined8 *)
                             (*(longlong *)(uVar9 + 8 + *(longlong *)(param_2 + 0x88)) + 0x18));
      cVar2 = FUN_1801b2a70(param_1,uVar4,&local_f8);
      if (0xf < local_60) {
        operator_delete(local_78[0]);
      }
      if (cVar2 == '\0') goto LAB_1801b2945;
      uVar8 = (int)uVar7 + 1;
      uVar7 = (ulonglong)uVar8;
      uVar9 = uVar9 + 8;
    } while ((int)uVar8 < *(int *)(param_2 + 0x80));
  }
  uVar7 = uVar5;
  uVar9 = uVar5;
  if (0 < *(int *)(param_2 + 0xb0)) {
    do {
      local_f8 = *param_3;
      uStack_f4 = param_3[1];
      uStack_f0 = param_3[2];
      uStack_ec = param_3[3];
      uVar4 = FUN_1801a2cd0(local_78,local_d8,
                            *(undefined8 *)
                             (*(longlong *)(*(longlong *)(param_2 + 0xb8) + 8 + uVar7) + 0x18));
      cVar2 = FUN_1801b2a70(param_1,uVar4,&local_f8);
      if (0xf < local_60) {
        operator_delete(local_78[0]);
      }
      if (cVar2 == '\0') goto LAB_1801b2945;
      local_f8 = *param_3;
      uStack_f4 = param_3[1];
      uStack_f0 = param_3[2];
      uStack_ec = param_3[3];
      cVar2 = FUN_1801b2320(param_1,*(undefined8 *)(*(longlong *)(param_2 + 0xb8) + 8 + uVar7),
                            &local_f8);
      if (cVar2 == '\0') goto LAB_1801b2945;
      uVar8 = (int)uVar9 + 1;
      uVar7 = uVar7 + 8;
      uVar9 = (ulonglong)uVar8;
    } while ((int)uVar8 < *(int *)(param_2 + 0xb0));
  }
  uVar7 = uVar5;
  if (0 < *(int *)(param_2 + 0x98)) {
    do {
      local_f8 = *param_3;
      uStack_f4 = param_3[1];
      uStack_f0 = param_3[2];
      uStack_ec = param_3[3];
      uVar4 = FUN_1801a2cd0(local_78,local_d8,
                            *(undefined8 *)
                             (*(longlong *)(uVar5 + 8 + *(longlong *)(param_2 + 0xa0)) + 0x18));
      cVar2 = FUN_1801b2a70(param_1,uVar4,&local_f8);
      if (0xf < local_60) {
        operator_delete(local_78[0]);
      }
      if (cVar2 == '\0') goto LAB_1801b2945;
      uVar8 = (int)uVar7 + 1;
      uVar5 = uVar5 + 8;
      uVar7 = (ulonglong)uVar8;
    } while ((int)uVar8 < *(int *)(param_2 + 0x98));
  }
  uVar5 = 1;
LAB_1801b294b:
  if (0xf < local_c0) {
    operator_delete(local_d8[0]);
  }
  return uVar5;
LAB_1801b2945:
  uVar5 = 0;
  goto LAB_1801b294b;
}

