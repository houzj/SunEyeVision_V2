
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x00018003d4d1) */

undefined8 * FUN_18003cf70(undefined8 *param_1,short *param_2)

{
  code *pcVar1;
  bool bVar2;
  int iVar3;
  longlong lVar4;
  ulonglong uVar5;
  undefined8 *puVar6;
  ushort *puVar7;
  ushort *puVar8;
  ulonglong uVar9;
  ushort *puVar10;
  ulonglong uVar11;
  uint uVar12;
  ushort *puVar13;
  ulonglong uVar14;
  uint uVar15;
  uint uVar16;
  undefined1 auStack_b8 [32];
  undefined4 local_98;
  undefined8 local_90;
  ushort local_88;
  undefined6 uStack_86;
  ulonglong local_78;
  ulonglong local_70;
  void *local_68 [3];
  ulonglong local_50;
  ulonglong local_48;
  
  local_90 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_b8;
  uVar14 = 0;
  uVar15 = 0;
  local_98 = 0;
  local_70 = 7;
  local_78 = 0;
  local_88 = 0;
  uVar5 = uVar14;
  if (*param_2 != 0) {
    uVar5 = 0xffffffffffffffff;
    do {
      uVar5 = uVar5 + 1;
    } while (param_2[uVar5] != 0);
  }
  FUN_18003f2e0(&local_88,param_2,uVar5);
  lVar4 = FUN_18003e450(&local_88,&DAT_18021dc30,0,2);
  uVar16 = 1;
  uVar11 = uVar14;
  uVar5 = uVar14;
  if (((lVar4 != 0) ||
      ((lVar4 = FUN_18003e450(&local_88,&DAT_18021da10,2,1), uVar9 = local_78, lVar4 != -1 &&
       (uVar11 = lVar4 + 1, uVar11 != 0xffffffffffffffff)))) &&
     (uVar9 = local_78, uVar11 < local_78)) {
    do {
      puVar7 = &local_88;
      if (7 < local_70) {
        puVar7 = (ushort *)CONCAT62(uStack_86,local_88);
      }
      if (puVar7[uVar11] == 0x5c) {
        puVar7 = &local_88;
        if (7 < local_70) {
          puVar7 = (ushort *)CONCAT62(uStack_86,local_88);
        }
        puVar7[uVar11] = 0x2f;
        uVar9 = local_78;
      }
      uVar11 = uVar11 + 1;
    } while (uVar11 < uVar9);
  }
  while (uVar5 = FUN_18003e450(&local_88,&DAT_18021dc38,uVar5,2), uVar11 = uVar14,
        uVar5 != 0xffffffffffffffff) {
    if (uVar9 < uVar5) {
      std::_Xout_of_range("invalid string position");
      pcVar1 = (code *)swi(3);
      puVar6 = (undefined8 *)(*pcVar1)();
      return puVar6;
    }
    if (uVar9 - uVar5 < 2) {
      puVar7 = &local_88;
      if (7 < local_70) {
        puVar7 = (ushort *)CONCAT62(uStack_86,local_88);
      }
      local_78 = uVar5;
      puVar7[uVar5] = 0;
      uVar9 = local_78;
    }
    else {
      puVar7 = &local_88;
      if (7 < local_70) {
        puVar7 = (ushort *)CONCAT62(uStack_86,local_88);
      }
      uVar9 = uVar9 - 1;
      if (uVar9 - uVar5 != 0) {
        memmove(puVar7 + uVar5,puVar7 + uVar5 + 1,(uVar9 - uVar5) * 2);
      }
      puVar7 = &local_88;
      if (7 < local_70) {
        puVar7 = (ushort *)CONCAT62(uStack_86,local_88);
      }
      local_78 = uVar9;
      puVar7[uVar9] = 0;
      uVar9 = local_78;
    }
  }
  while (uVar11 = FUN_18003e450(&local_88,&DAT_18021dc40,uVar11,3), uVar11 != 0xffffffffffffffff) {
    if (uVar9 < uVar11) {
      std::_Xout_of_range("invalid string position");
      pcVar1 = (code *)swi(3);
      puVar6 = (undefined8 *)(*pcVar1)();
      return puVar6;
    }
    if (uVar9 - uVar11 < 3) {
      puVar7 = &local_88;
      if (7 < local_70) {
        puVar7 = (ushort *)CONCAT62(uStack_86,local_88);
      }
      local_78 = uVar11;
      puVar7[uVar11] = 0;
      uVar9 = local_78;
    }
    else {
      puVar7 = &local_88;
      if (7 < local_70) {
        puVar7 = (ushort *)CONCAT62(uStack_86,local_88);
      }
      uVar9 = uVar9 - 2;
      if (uVar9 - uVar11 != 0) {
        memmove(puVar7 + uVar11,puVar7 + uVar11 + 2,(uVar9 - uVar11) * 2);
      }
      puVar7 = &local_88;
      if (7 < local_70) {
        puVar7 = (ushort *)CONCAT62(uStack_86,local_88);
      }
      local_78 = uVar9;
      puVar7[uVar9] = 0;
      uVar9 = local_78;
    }
  }
  puVar7 = (ushort *)FUN_18003ee80(&local_88,local_68,0,2);
  uVar5 = *(ulonglong *)(puVar7 + 8);
  if (7 < *(ulonglong *)(puVar7 + 0xc)) {
    puVar7 = *(ushort **)puVar7;
  }
  uVar11 = 2;
  if (uVar5 < 2) {
    uVar11 = uVar5;
  }
  uVar9 = uVar14;
  if (uVar11 != 0) {
    puVar8 = &DAT_18021dc48;
    do {
      if (*puVar7 != *puVar8) {
        uVar9 = 1;
        if (*puVar7 < *puVar8) {
          uVar9 = 0xffffffff;
        }
        break;
      }
      puVar7 = puVar7 + 1;
      puVar8 = puVar8 + 1;
      uVar11 = uVar11 - 1;
    } while (uVar11 != 0);
  }
  uVar12 = (uint)uVar9;
  if (uVar12 == 0) {
    if (uVar5 < 2) {
      uVar12 = 0xffffffff;
    }
    else {
      uVar12 = (uint)(uVar5 != 2);
    }
  }
  if (7 < local_50) {
    operator_delete(local_68[0]);
  }
  if (uVar12 == 0) {
    if (local_78 < 3) {
      local_78 = 0;
      puVar7 = &local_88;
      if (7 < local_70) {
        puVar7 = (ushort *)CONCAT62(uStack_86,local_88);
      }
      *puVar7 = 0;
    }
    else {
      puVar7 = (ushort *)CONCAT62(uStack_86,local_88);
      puVar8 = &local_88;
      if (7 < local_70) {
        puVar8 = puVar7;
      }
      uVar5 = local_78 - 2;
      if (uVar5 != 0) {
        memmove(puVar8,puVar8 + 2,uVar5 * 2);
        puVar7 = (ushort *)CONCAT62(uStack_86,local_88);
      }
      local_78 = uVar5;
      puVar8 = &local_88;
      if (7 < local_70) {
        puVar8 = puVar7;
      }
      puVar8[uVar5] = 0;
    }
  }
  puVar7 = (ushort *)CONCAT62(uStack_86,local_88);
  puVar8 = &local_88;
  if (7 < local_70) {
    puVar8 = puVar7;
  }
  uVar5 = 2;
  if (local_78 < 2) {
    uVar5 = local_78;
  }
  puVar10 = &DAT_18021dc50;
  if (uVar5 != 0) {
    puVar13 = &DAT_18021dc50;
    do {
      if (*puVar8 != *puVar13) {
        uVar15 = uVar16;
        if (*puVar8 < *puVar13) {
          uVar15 = 0xffffffff;
        }
        break;
      }
      puVar8 = puVar8 + 1;
      puVar13 = puVar13 + 1;
      uVar5 = uVar5 - 1;
    } while (uVar5 != 0);
  }
  if (uVar15 == 0) {
    if (local_78 < 2) {
      uVar15 = 0xffffffff;
    }
    else {
      uVar15 = (uint)(local_78 != 2);
    }
  }
  if (uVar15 == 0) {
LAB_18003d6ae:
    FUN_18003ee80(&local_88,param_1,0,local_78 - 1);
    if (local_70 < 8) {
      return param_1;
    }
    operator_delete((void *)CONCAT62(uStack_86,local_88));
    return param_1;
  }
  if (local_78 == 4) {
    puVar8 = &local_88;
    if (7 < local_70) {
      puVar8 = puVar7;
    }
    iVar3 = isalpha((uint)*puVar8);
    puVar7 = (ushort *)CONCAT62(uStack_86,local_88);
    if (iVar3 != 0) {
      puVar8 = &local_88;
      if (7 < local_70) {
        puVar8 = puVar7;
      }
      if (puVar8[1] == 0x3a) {
        puVar8 = &local_88;
        if (7 < local_70) {
          puVar8 = puVar7;
        }
        if (puVar8[2] == 0x2f) {
          puVar8 = &local_88;
          if (7 < local_70) {
            puVar8 = puVar7;
          }
          if (puVar8[3] == 0x2e) goto LAB_18003d6ae;
        }
      }
    }
  }
  uVar15 = 0;
  if (local_78 < 2) {
LAB_18003d470:
    bVar2 = false;
  }
  else {
    puVar7 = (ushort *)FUN_18003ee80(&local_88,local_68,local_78 - 2,2);
    uVar14 = 2;
    uVar5 = *(ulonglong *)(puVar7 + 8);
    if (7 < *(ulonglong *)(puVar7 + 0xc)) {
      puVar7 = *(ushort **)puVar7;
    }
    uVar11 = 2;
    if (uVar5 < 2) {
      uVar11 = uVar5;
    }
    for (; uVar12 = uVar15, uVar11 != 0; uVar11 = uVar11 - 1) {
      if (*puVar7 != *puVar10) {
        uVar12 = uVar16;
        if (*puVar7 < *puVar10) {
          uVar12 = 0xffffffff;
        }
        break;
      }
      puVar7 = puVar7 + 1;
      puVar10 = puVar10 + 1;
    }
    if (uVar12 == 0) {
      if (uVar5 < 2) {
        uVar12 = 0xffffffff;
      }
      else {
        uVar12 = (uint)(uVar5 != 2);
      }
    }
    puVar7 = (ushort *)CONCAT62(uStack_86,local_88);
    if (uVar12 != 0) goto LAB_18003d470;
    bVar2 = true;
  }
  if ((uVar14 != 0) && (7 < local_50)) {
    operator_delete(local_68[0]);
    puVar7 = (ushort *)CONCAT62(uStack_86,local_88);
  }
  if (bVar2) {
    uVar5 = local_78 - 2;
    if (local_78 < uVar5) {
      std::_Xout_of_range("invalid string position");
      pcVar1 = (code *)swi(3);
      puVar6 = (undefined8 *)(*pcVar1)();
      return puVar6;
    }
    local_78 = uVar5;
    puVar8 = &local_88;
    if (7 < local_70) {
      puVar8 = puVar7;
    }
    puVar8[uVar5] = 0;
    puVar7 = (ushort *)CONCAT62(uStack_86,local_88);
  }
  puVar8 = &local_88;
  if (7 < local_70) {
    puVar8 = puVar7;
  }
  uVar5 = (ulonglong)(local_78 != 0);
  if (uVar5 != 0) {
    puVar10 = &DAT_18021dc58;
    do {
      if (*puVar8 != *puVar10) {
        uVar15 = uVar16;
        if (*puVar8 < *puVar10) {
          uVar15 = 0xffffffff;
        }
        break;
      }
      puVar8 = puVar8 + 1;
      puVar10 = puVar10 + 1;
      uVar5 = uVar5 - 1;
    } while (uVar5 != 0);
  }
  if (uVar15 == 0) {
    if (local_78 == 0) {
      uVar15 = 0xffffffff;
    }
    else {
      uVar15 = (uint)(local_78 != 1);
    }
  }
  if (uVar15 == 0) {
LAB_18003d660:
    param_1[3] = 7;
    param_1[2] = 0;
    *(undefined2 *)param_1 = 0;
    if (local_70 < 8) {
      if (local_78 + 1 != 0) {
        memmove(param_1,&local_88,(local_78 + 1) * 2);
      }
    }
    else {
      *param_1 = CONCAT62(uStack_86,local_88);
    }
    param_1[2] = local_78;
    param_1[3] = local_70;
  }
  else {
    if (local_78 == 3) {
      puVar8 = &local_88;
      if (7 < local_70) {
        puVar8 = puVar7;
      }
      iVar3 = isalpha((uint)*puVar8);
      puVar7 = (ushort *)CONCAT62(uStack_86,local_88);
      if (iVar3 != 0) {
        puVar8 = &local_88;
        if (7 < local_70) {
          puVar8 = puVar7;
        }
        if (puVar8[1] == 0x3a) {
          puVar8 = &local_88;
          if (7 < local_70) {
            puVar8 = puVar7;
          }
          if (puVar8[2] == 0x2f) goto LAB_18003d660;
        }
      }
    }
    if (local_78 != 0) {
      puVar8 = &local_88;
      if (7 < local_70) {
        puVar8 = puVar7;
      }
      if (puVar8[local_78 - 1] == 0x2f) {
        uVar5 = local_78 - 1;
        if (local_78 < uVar5) {
          std::_Xout_of_range("invalid string position");
          pcVar1 = (code *)swi(3);
          puVar6 = (undefined8 *)(*pcVar1)();
          return puVar6;
        }
        puVar8 = &local_88;
        if (7 < local_70) {
          puVar8 = puVar7;
        }
        local_78 = uVar5;
        puVar8[uVar5] = 0;
      }
    }
    param_1[3] = 7;
    param_1[2] = 0;
    *(undefined2 *)param_1 = 0;
    if (local_70 < 8) {
      if (local_78 + 1 != 0) {
        memmove(param_1,&local_88,(local_78 + 1) * 2);
      }
    }
    else {
      *param_1 = CONCAT62(uStack_86,local_88);
    }
    param_1[2] = local_78;
    param_1[3] = local_70;
  }
  return param_1;
}

