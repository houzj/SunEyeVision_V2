
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1801d4940(longlong param_1)

{
  bool bVar1;
  ulonglong uVar2;
  char cVar3;
  uint uVar4;
  uint uVar5;
  undefined8 *puVar6;
  undefined1 *_Buf2;
  undefined1 *puVar7;
  uint uVar8;
  uint uVar9;
  undefined8 uVar10;
  undefined8 *_Buf1;
  ulonglong _Size;
  ulonglong uVar11;
  ulonglong uVar12;
  undefined1 auStack_e8 [32];
  uint local_c8;
  undefined8 local_c0;
  undefined1 local_b8;
  undefined7 uStack_b7;
  ulonglong local_a8;
  ulonglong local_a0;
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
  
  local_c0 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_e8;
  local_c8 = 0;
  local_40 = 0xf;
  local_48 = 0;
  local_58 = 0;
  local_a0 = 0xf;
  local_a8 = 0;
  local_b8 = 0;
  FUN_180006300(&local_b8,&DAT_18022ed60,1);
  uVar12 = local_a0;
  uVar2 = local_a8;
  _Buf1 = (undefined8 *)(param_1 + 0x30);
  puVar7 = (undefined1 *)CONCAT71(uStack_b7,local_b8);
  _Buf2 = &local_b8;
  if (0xf < local_a0) {
    _Buf2 = puVar7;
  }
  uVar11 = *(ulonglong *)(param_1 + 0x40);
  puVar6 = _Buf1;
  if (0xf < *(ulonglong *)(param_1 + 0x48)) {
    puVar6 = (undefined8 *)*_Buf1;
  }
  _Size = local_a8;
  if (uVar11 < local_a8) {
    _Size = uVar11;
  }
  uVar5 = 0;
  uVar8 = uVar5;
  if (_Size != 0) {
    uVar8 = memcmp(puVar6,_Buf2,_Size);
  }
  if (uVar8 == 0) {
    if (uVar11 < uVar2) {
      uVar8 = 0xffffffff;
    }
    else {
      uVar8 = (uint)(uVar11 != uVar2);
    }
  }
  if (uVar8 == 0) {
    FUN_1801d8080(param_1 + 0x28);
    puVar7 = (undefined1 *)CONCAT71(uStack_b7,local_b8);
    uVar12 = local_a0;
  }
  if (0xf < uVar12) {
    operator_delete(puVar7);
  }
  if (uVar8 != 0) {
    cVar3 = FUN_1801d1350(param_1,&local_58);
joined_r0x0001801d4ab2:
    if (cVar3 != '\0') {
      local_80 = 0xf;
      local_88 = 0;
      local_98 = 0;
      FUN_180006300(&local_98,&DAT_180230714,1);
      uVar2 = local_88;
      uVar8 = 1;
      local_c8 = 1;
      puVar7 = &local_98;
      if (0xf < local_80) {
        puVar7 = (undefined1 *)CONCAT71(uStack_97,local_98);
      }
      uVar12 = *(ulonglong *)(param_1 + 0x40);
      puVar6 = _Buf1;
      if (0xf < *(ulonglong *)(param_1 + 0x48)) {
        puVar6 = (undefined8 *)*_Buf1;
      }
      uVar11 = local_88;
      if (uVar12 < local_88) {
        uVar11 = uVar12;
      }
      uVar9 = uVar5;
      if (uVar11 != 0) {
        uVar9 = memcmp(puVar6,puVar7,uVar11);
      }
      if (uVar9 == 0) {
        if (uVar12 < uVar2) {
          uVar9 = 0xffffffff;
        }
        else {
          uVar9 = (uint)(uVar12 != uVar2);
        }
      }
      if (uVar9 == 0) {
        FUN_1801d8080(param_1 + 0x28);
        local_a0 = 0xf;
        local_a8 = 0;
        local_b8 = 0;
        FUN_180006300(&local_b8,&DAT_180217868,1);
        uVar2 = local_a8;
        uVar8 = 3;
        local_c8 = 3;
        puVar7 = &local_b8;
        if (0xf < local_a0) {
          puVar7 = (undefined1 *)CONCAT71(uStack_b7,local_b8);
        }
        uVar12 = *(ulonglong *)(param_1 + 0x40);
        puVar6 = _Buf1;
        if (0xf < *(ulonglong *)(param_1 + 0x48)) {
          puVar6 = (undefined8 *)*_Buf1;
        }
        uVar11 = local_a8;
        if (uVar12 < local_a8) {
          uVar11 = uVar12;
        }
        uVar9 = uVar5;
        if (uVar11 != 0) {
          uVar9 = memcmp(puVar6,puVar7,uVar11);
        }
        if (uVar9 == 0) {
          if (uVar12 < uVar2) {
            uVar9 = 0xffffffff;
          }
          else {
            uVar9 = (uint)(uVar12 != uVar2);
          }
        }
        if (uVar9 == 0) goto LAB_1801d4c68;
        local_60 = 0xf;
        local_68 = 0;
        local_78 = 0;
        FUN_180006300(&local_78,&DAT_18022fb78,1);
        uVar2 = local_68;
        uVar8 = 7;
        puVar7 = &local_78;
        if (0xf < local_60) {
          puVar7 = (undefined1 *)CONCAT71(uStack_77,local_78);
        }
        uVar12 = *(ulonglong *)(param_1 + 0x40);
        puVar6 = _Buf1;
        if (0xf < *(ulonglong *)(param_1 + 0x48)) {
          puVar6 = (undefined8 *)*_Buf1;
        }
        uVar11 = local_68;
        if (uVar12 < local_68) {
          uVar11 = uVar12;
        }
        uVar9 = uVar5;
        if (uVar11 != 0) {
          uVar9 = memcmp(puVar6,puVar7,uVar11);
        }
        if (uVar9 == 0) {
          if (uVar12 < uVar2) {
            uVar9 = 0xffffffff;
          }
          else {
            uVar9 = (uint)(uVar12 != uVar2);
          }
        }
        if (uVar9 == 0) goto LAB_1801d4c68;
        bVar1 = true;
      }
      else {
LAB_1801d4c68:
        bVar1 = false;
      }
      if ((uVar8 & 4) != 0) {
        uVar8 = uVar8 & 0xfffffffb;
        if (0xf < local_60) {
          operator_delete((void *)CONCAT71(uStack_77,local_78));
        }
        local_60 = 0xf;
        local_68 = 0;
        local_78 = 0;
      }
      if ((uVar8 & 2) != 0) {
        uVar8 = uVar8 & 0xfffffffd;
        if (0xf < local_a0) {
          operator_delete((void *)CONCAT71(uStack_b7,local_b8));
        }
        local_a0 = 0xf;
        local_a8 = 0;
        local_b8 = 0;
      }
      if (((uVar8 & 1) != 0) && (uVar8 = uVar8 & 0xfffffffe, 0xf < local_80)) {
        operator_delete((void *)CONCAT71(uStack_97,local_98));
      }
      if (bVar1) {
        cVar3 = FUN_1801d50f0();
      }
      else {
        cVar3 = FUN_1801d4ea0(param_1);
      }
      if (cVar3 != '\0') {
        local_80 = 0xf;
        local_88 = 0;
        local_98 = 0;
        FUN_180006300(&local_98,&DAT_1802394dc,1);
        uVar2 = local_88;
        uVar9 = uVar8 | 8;
        puVar7 = &local_98;
        if (0xf < local_80) {
          puVar7 = (undefined1 *)CONCAT71(uStack_97,local_98);
        }
        uVar12 = *(ulonglong *)(param_1 + 0x40);
        puVar6 = _Buf1;
        if (0xf < *(ulonglong *)(param_1 + 0x48)) {
          puVar6 = (undefined8 *)*_Buf1;
        }
        uVar11 = local_88;
        if (uVar12 < local_88) {
          uVar11 = uVar12;
        }
        uVar4 = uVar5;
        local_c8 = uVar9;
        if (uVar11 != 0) {
          uVar4 = memcmp(puVar6,puVar7,uVar11);
        }
        if (uVar4 == 0) {
          if (uVar12 < uVar2) {
            uVar4 = 0xffffffff;
          }
          else {
            uVar4 = (uint)(uVar12 != uVar2);
          }
        }
        if (uVar4 == 0) {
LAB_1801d4e0a:
          FUN_1801d8080(param_1 + 0x28);
        }
        else {
          local_a0 = 0xf;
          local_a8 = 0;
          local_b8 = 0;
          FUN_180006300(&local_b8,&DAT_18022549c,1);
          uVar2 = local_a8;
          uVar9 = uVar8 | 0x18;
          puVar7 = &local_b8;
          if (0xf < local_a0) {
            puVar7 = (undefined1 *)CONCAT71(uStack_b7,local_b8);
          }
          uVar12 = *(ulonglong *)(param_1 + 0x40);
          if (0xf < *(ulonglong *)(param_1 + 0x48)) {
            _Buf1 = (undefined8 *)*_Buf1;
          }
          uVar11 = local_a8;
          if (uVar12 < local_a8) {
            uVar11 = uVar12;
          }
          local_c8 = uVar9;
          if (uVar11 != 0) {
            uVar5 = memcmp(_Buf1,puVar7,uVar11);
          }
          if (uVar5 == 0) {
            if (uVar12 < uVar2) {
              uVar5 = 0xffffffff;
            }
            else {
              uVar5 = (uint)(uVar12 != uVar2);
            }
          }
          if (uVar5 == 0) goto LAB_1801d4e0a;
        }
        if ((uVar9 & 0x10) != 0) {
          uVar9 = uVar9 & 0xffffffef;
          if (0xf < local_a0) {
            operator_delete((void *)CONCAT71(uStack_b7,local_b8));
          }
          local_a0 = 0xf;
          local_a8 = 0;
          local_b8 = 0;
        }
        if (((uVar9 & 8) != 0) && (0xf < local_80)) {
          operator_delete((void *)CONCAT71(uStack_97,local_98));
        }
        uVar10 = 1;
        goto LAB_1801d4e57;
      }
    }
  }
  else {
    cVar3 = FUN_1801d1130();
    if (cVar3 != '\0') {
      local_80 = 0xf;
      local_88 = 0;
      local_98 = 0;
      FUN_180006300(&local_98,&DAT_18020cb94,1);
      cVar3 = FUN_1801ce6e0(param_1,&local_98);
      if (0xf < local_80) {
        operator_delete((void *)CONCAT71(uStack_97,local_98));
      }
      goto joined_r0x0001801d4ab2;
    }
  }
  uVar10 = 0;
LAB_1801d4e57:
  if (0xf < local_40) {
    operator_delete((void *)CONCAT71(uStack_57,local_58));
  }
  return uVar10;
}

