
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1801d1420(longlong param_1,undefined8 param_2,undefined8 *param_3)

{
  undefined8 *puVar1;
  ulonglong uVar2;
  bool bVar3;
  char cVar4;
  uint uVar5;
  undefined8 uVar6;
  undefined8 *puVar7;
  undefined1 *puVar8;
  undefined1 *_Buf2;
  uint uVar9;
  ulonglong uVar10;
  ulonglong _Size;
  ulonglong uVar11;
  undefined1 auStack_c8 [32];
  uint local_a8;
  longlong local_a0;
  undefined8 local_98;
  undefined8 local_90;
  undefined8 *local_88;
  undefined1 local_80;
  undefined7 uStack_7f;
  ulonglong local_70;
  ulonglong local_68;
  undefined1 local_60;
  undefined7 uStack_5f;
  ulonglong local_50;
  ulonglong local_48;
  ulonglong local_40;
  
  local_90 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_c8;
  uVar9 = 0;
  local_a8 = 0;
  puVar1 = (undefined8 *)(param_1 + 0x30);
  local_a0 = param_1;
  local_98 = param_2;
  local_88 = param_3;
  do {
    local_48 = 0xf;
    local_50 = 0;
    local_60 = 0;
    FUN_180006300(&local_60,&DAT_18022fbac,1);
    uVar11 = local_50;
    uVar9 = uVar9 | 1;
    puVar8 = &local_60;
    if (0xf < local_48) {
      puVar8 = (undefined1 *)CONCAT71(uStack_5f,local_60);
    }
    uVar2 = *(ulonglong *)(param_1 + 0x40);
    puVar7 = puVar1;
    if (0xf < *(ulonglong *)(param_1 + 0x48)) {
      puVar7 = (undefined8 *)*puVar1;
    }
    uVar10 = local_50;
    if (uVar2 < local_50) {
      uVar10 = uVar2;
    }
    local_a8 = uVar9;
    if (uVar10 == 0) {
      uVar5 = 0;
    }
    else {
      uVar5 = memcmp(puVar7,puVar8,uVar10);
    }
    if (uVar5 == 0) {
      if (uVar2 < uVar11) {
        uVar5 = 0xffffffff;
      }
      else {
        uVar5 = (uint)(uVar2 != uVar11);
      }
    }
    if (uVar5 == 0) {
      puVar8 = (undefined1 *)CONCAT71(uStack_7f,local_80);
      uVar11 = local_68;
LAB_1801d15a3:
      bVar3 = false;
    }
    else {
      local_68 = 0xf;
      local_70 = 0;
      local_80 = 0;
      FUN_180006300(&local_80,&DAT_18020ca8c,1);
      uVar11 = local_68;
      uVar2 = local_70;
      uVar9 = 3;
      puVar8 = (undefined1 *)CONCAT71(uStack_7f,local_80);
      _Buf2 = &local_80;
      if (0xf < local_68) {
        _Buf2 = puVar8;
      }
      uVar10 = *(ulonglong *)(param_1 + 0x40);
      puVar7 = puVar1;
      if (0xf < *(ulonglong *)(param_1 + 0x48)) {
        puVar7 = (undefined8 *)*puVar1;
      }
      _Size = local_70;
      if (uVar10 < local_70) {
        _Size = uVar10;
      }
      if (_Size == 0) {
        uVar5 = 0;
      }
      else {
        uVar5 = memcmp(puVar7,_Buf2,_Size);
      }
      if (uVar5 == 0) {
        if (uVar10 < uVar2) {
          uVar5 = 0xffffffff;
        }
        else {
          uVar5 = (uint)(uVar10 != uVar2);
        }
      }
      if (uVar5 == 0) goto LAB_1801d15a3;
      bVar3 = true;
    }
    if ((uVar9 & 2) != 0) {
      uVar9 = uVar9 & 0xfffffffd;
      if (0xf < uVar11) {
        operator_delete(puVar8);
      }
      local_68 = 0xf;
      local_70 = 0;
      local_80 = 0;
    }
    if (((uVar9 & 1) != 0) && (uVar9 = uVar9 & 0xfffffffe, 0xf < local_48)) {
      operator_delete((void *)CONCAT71(uStack_5f,local_60));
    }
    if (!bVar3) {
      cVar4 = FUN_1801ce6e0(local_a0,param_3);
      if (cVar4 != '\0') {
        if (0xf < (ulonglong)param_3[3]) {
          operator_delete((void *)*param_3);
        }
        uVar6 = 1;
        goto LAB_1801d1638;
      }
      goto LAB_1801d1627;
    }
    cVar4 = FUN_1801cf320(local_a0,local_98);
    if (cVar4 == '\0') {
LAB_1801d1627:
      if (0xf < (ulonglong)param_3[3]) {
        operator_delete((void *)*param_3);
      }
      uVar6 = 0;
LAB_1801d1638:
      param_3[3] = 0xf;
      param_3[2] = 0;
      *(undefined1 *)param_3 = 0;
      return uVar6;
    }
  } while( true );
}

