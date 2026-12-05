
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1801d4ea0(longlong param_1)

{
  ulonglong uVar1;
  bool bVar2;
  char cVar3;
  uint uVar4;
  void *pvVar5;
  undefined1 *puVar6;
  undefined1 *_Buf2;
  uint uVar7;
  undefined8 uVar8;
  ulonglong uVar9;
  ulonglong _Size;
  ulonglong uVar10;
  undefined1 auStack_c8 [32];
  uint local_a8;
  undefined8 local_a0;
  undefined1 local_98;
  undefined7 uStack_97;
  ulonglong local_88;
  ulonglong local_80;
  undefined1 local_78;
  undefined7 uStack_77;
  ulonglong local_68;
  ulonglong local_60;
  undefined1 local_58;
  undefined7 uStack_57;
  undefined8 local_48;
  ulonglong local_40;
  ulonglong local_38;
  
  local_a0 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_c8;
  uVar7 = 0;
  local_a8 = 0;
  local_40 = 0xf;
  local_48 = 0;
  local_58 = 0;
  cVar3 = FUN_1801d1670(param_1,&local_58);
  do {
    if (cVar3 == '\0') {
LAB_1801d50a8:
      uVar8 = 0;
LAB_1801d50aa:
      if (0xf < local_40) {
        operator_delete((void *)CONCAT71(uStack_57,local_58));
      }
      return uVar8;
    }
    local_60 = 0xf;
    local_68 = 0;
    local_78 = 0;
    FUN_180006300(&local_78,&DAT_18022fbac,1);
    uVar10 = local_68;
    uVar7 = uVar7 | 1;
    puVar6 = &local_78;
    if (0xf < local_60) {
      puVar6 = (undefined1 *)CONCAT71(uStack_77,local_78);
    }
    uVar1 = *(ulonglong *)(param_1 + 0x40);
    if (*(ulonglong *)(param_1 + 0x48) < 0x10) {
      pvVar5 = (void *)(param_1 + 0x30);
    }
    else {
      pvVar5 = *(void **)(param_1 + 0x30);
    }
    uVar9 = local_68;
    if (uVar1 < local_68) {
      uVar9 = uVar1;
    }
    local_a8 = uVar7;
    if (uVar9 == 0) {
      uVar4 = 0;
    }
    else {
      uVar4 = memcmp(pvVar5,puVar6,uVar9);
    }
    if (uVar4 == 0) {
      if (uVar1 < uVar10) {
        uVar4 = 0xffffffff;
      }
      else {
        uVar4 = (uint)(uVar1 != uVar10);
      }
    }
    if (uVar4 == 0) {
      puVar6 = (undefined1 *)CONCAT71(uStack_97,local_98);
      uVar10 = local_80;
LAB_1801d5037:
      bVar2 = false;
    }
    else {
      local_80 = 0xf;
      local_88 = 0;
      local_98 = 0;
      FUN_180006300(&local_98,&DAT_18020ca8c,1);
      uVar10 = local_80;
      uVar1 = local_88;
      uVar7 = 3;
      puVar6 = (undefined1 *)CONCAT71(uStack_97,local_98);
      _Buf2 = &local_98;
      if (0xf < local_80) {
        _Buf2 = puVar6;
      }
      uVar9 = *(ulonglong *)(param_1 + 0x40);
      if (*(ulonglong *)(param_1 + 0x48) < 0x10) {
        pvVar5 = (void *)(param_1 + 0x30);
      }
      else {
        pvVar5 = *(void **)(param_1 + 0x30);
      }
      _Size = local_88;
      if (uVar9 < local_88) {
        _Size = uVar9;
      }
      if (_Size == 0) {
        uVar4 = 0;
      }
      else {
        uVar4 = memcmp(pvVar5,_Buf2,_Size);
      }
      if (uVar4 == 0) {
        if (uVar9 < uVar1) {
          uVar4 = 0xffffffff;
        }
        else {
          uVar4 = (uint)(uVar9 != uVar1);
        }
      }
      if (uVar4 == 0) goto LAB_1801d5037;
      bVar2 = true;
    }
    if ((uVar7 & 2) != 0) {
      uVar7 = uVar7 & 0xfffffffd;
      if (0xf < uVar10) {
        operator_delete(puVar6);
      }
      local_80 = 0xf;
      local_88 = 0;
      local_98 = 0;
    }
    if (((uVar7 & 1) != 0) && (uVar7 = uVar7 & 0xfffffffe, 0xf < local_60)) {
      operator_delete((void *)CONCAT71(uStack_77,local_78));
    }
    if (!bVar2) {
      cVar3 = FUN_1801ce6e0(param_1,&local_58);
      if (cVar3 != '\0') {
        uVar8 = 1;
        goto LAB_1801d50aa;
      }
      goto LAB_1801d50a8;
    }
    cVar3 = FUN_1801d4940();
  } while( true );
}

