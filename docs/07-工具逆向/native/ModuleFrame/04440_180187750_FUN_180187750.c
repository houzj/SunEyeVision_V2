
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 * FUN_180187750(longlong param_1,undefined8 *param_2,char *param_3,int param_4)

{
  char cVar1;
  char *pcVar2;
  undefined8 uVar3;
  longlong lVar4;
  undefined8 uVar5;
  longlong lVar6;
  undefined8 *_Dst;
  undefined8 *puVar7;
  undefined4 *puVar8;
  uint uVar9;
  undefined1 auStack_d8 [32];
  int local_b8;
  uint local_b4;
  undefined8 local_b0;
  undefined8 local_a8;
  undefined1 local_a0;
  undefined7 uStack_9f;
  undefined8 local_90;
  ulonglong local_88;
  void *local_80 [3];
  ulonglong local_68;
  undefined1 local_60;
  undefined7 uStack_5f;
  undefined8 local_50;
  ulonglong local_48;
  ulonglong local_40;
  
  local_a8 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_d8;
  local_b4 = 0;
  local_b8 = param_4;
  cVar1 = FUN_18018c1d0(param_1,param_3);
  uVar3 = uRam00000001802b1590;
  if (cVar1 == '\0') {
    *param_2 = _DAT_1802b1588;
    param_2[1] = uVar3;
  }
  else {
    pcVar2 = param_3;
    if (0xf < *(ulonglong *)(param_3 + 0x18)) {
      pcVar2 = *(char **)param_3;
    }
    if (*pcVar2 == '.') {
      uVar3 = FUN_18008d0b0(param_3,&local_a0,1);
      uVar3 = FUN_180177f80(*(undefined8 *)(param_1 + 8),uVar3);
      if (0xf < local_88) {
        operator_delete((void *)CONCAT71(uStack_9f,local_a0));
      }
      local_88 = 0xf;
      local_90 = 0;
      local_a0 = 0;
    }
    else {
      uVar3 = FUN_180177f80(*(undefined8 *)(param_1 + 8),param_3);
    }
    lVar4 = FUN_18015d1c0(uVar3,0x2e,0xffffffffffffffff);
    if (lVar4 == -1) {
      lVar6 = FUN_1800019f0();
      local_b0 = uVar3;
    }
    else {
      uVar5 = FUN_18008d0b0(uVar3,&local_60,0,lVar4);
      lVar6 = FUN_180177f80(*(undefined8 *)(param_1 + 8),uVar5);
      if (0xf < local_48) {
        operator_delete((void *)CONCAT71(uStack_5f,local_60));
      }
      local_48 = 0xf;
      local_50 = 0;
      local_60 = 0;
      uVar5 = FUN_18008d0b0(uVar3,local_80,lVar4 + 1,0xffffffffffffffff);
      local_b0 = FUN_180177f80(*(undefined8 *)(param_1 + 8),uVar5);
      if (0xf < local_68) {
        operator_delete(local_80[0]);
      }
    }
    uVar5 = FUN_180108270(local_80,uVar3,".placeholder.proto");
    lVar4 = FUN_180187b10(param_1,uVar5);
    if (0xf < local_68) {
      operator_delete(local_80[0]);
    }
    *(longlong *)(lVar4 + 8) = lVar6;
    if (local_b8 == 1) {
      *(undefined4 *)(lVar4 + 0x58) = 1;
      _Dst = (undefined8 *)FUN_180177d50(*(undefined8 *)(param_1 + 8),0x38);
      *(undefined8 **)(lVar4 + 0x60) = _Dst;
      _Dst[3] = 0;
      _Dst[4] = 0;
      _Dst[5] = 0;
      _Dst[6] = 0;
      _Dst[1] = uVar3;
      *_Dst = local_b0;
      _Dst[2] = lVar4;
      uVar3 = FUN_1801c6e70();
      _Dst[4] = uVar3;
      *(undefined1 *)(_Dst + 5) = 1;
      if (0xf < *(ulonglong *)(param_3 + 0x18)) {
        param_3 = *(char **)param_3;
      }
      *(bool *)((longlong)_Dst + 0x29) = *param_3 != '.';
      *(undefined4 *)((longlong)_Dst + 0x2c) = 1;
      puVar7 = (undefined8 *)FUN_180177d50(*(undefined8 *)(param_1 + 8),0x28);
      _Dst[6] = puVar7;
      *puVar7 = 0;
      puVar7[1] = 0;
      puVar7[2] = 0;
      puVar7[3] = 0;
      puVar7[4] = 0;
      local_88 = 0xf;
      local_90 = 0;
      local_a0 = 0;
      FUN_180006300(&local_a0,"PLACEHOLDER_VALUE",0x11);
      uVar3 = FUN_180177f80(*(undefined8 *)(param_1 + 8),&local_a0);
      *puVar7 = uVar3;
      if (0xf < local_88) {
        operator_delete((void *)CONCAT71(uStack_9f,local_a0));
      }
      if (*(longlong *)(lVar6 + 0x10) == 0) {
        uVar3 = *puVar7;
        uVar9 = local_b4;
      }
      else {
        uVar3 = FUN_180108270(local_80,lVar6,".PLACEHOLDER_VALUE");
        uVar9 = 1;
        local_b4 = 1;
        uVar3 = FUN_180177f80(*(undefined8 *)(param_1 + 8),uVar3);
      }
      puVar7[1] = uVar3;
      if (((uVar9 & 1) != 0) && (0xf < local_68)) {
        operator_delete(local_80[0]);
      }
      *(undefined4 *)(puVar7 + 2) = 0;
      puVar7[3] = _Dst;
      uVar3 = FUN_1801c6ea0();
      puVar7[4] = uVar3;
      *(undefined4 *)param_2 = 4;
    }
    else {
      *(undefined4 *)(lVar4 + 0x48) = 1;
      _Dst = (undefined8 *)FUN_180177d50(*(undefined8 *)(param_1 + 8));
      *(undefined8 **)(lVar4 + 0x50) = _Dst;
      memset(_Dst,0,0xa8);
      _Dst[1] = uVar3;
      *_Dst = local_b0;
      _Dst[2] = lVar4;
      uVar3 = FUN_1801c6f30();
      _Dst[4] = uVar3;
      *(undefined1 *)(_Dst + 5) = 1;
      if (0xf < *(ulonglong *)(param_3 + 0x18)) {
        param_3 = *(char **)param_3;
      }
      *(bool *)((longlong)_Dst + 0x29) = *param_3 != '.';
      if (local_b8 == 2) {
        *(undefined4 *)(_Dst + 0xd) = 1;
        puVar8 = (undefined4 *)FUN_180177d50(*(undefined8 *)(param_1 + 8),8);
        _Dst[0xe] = puVar8;
        *puVar8 = 1;
        *(undefined4 *)(_Dst[0xe] + 4) = 0x20000000;
      }
      *(undefined4 *)param_2 = 1;
    }
    param_2[1] = _Dst;
  }
  return param_2;
}

