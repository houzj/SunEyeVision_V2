
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 * FUN_1800a9c80(void)

{
  ulonglong uVar1;
  ushort *puVar2;
  undefined8 *puVar3;
  ushort *puVar4;
  ushort *puVar5;
  uint uVar6;
  uint uVar7;
  uint uVar8;
  ulonglong uVar9;
  uint uVar10;
  undefined1 auStack_98 [32];
  longlong local_78;
  ushort *local_68;
  undefined8 local_60;
  undefined8 *local_58;
  ushort local_48;
  undefined6 uStack_46;
  ulonglong local_38;
  ulonglong local_30;
  ulonglong local_28;
  
  local_60 = 0xfffffffffffffffe;
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  local_58 = &DAT_1802b3d10;
  DAT_1802b3d10 = 0;
  DAT_1802b3d28 = (ushort *)0x0;
  _DAT_1802b3d30 = 0;
  DAT_1802b3d28 = (ushort *)FUN_180070560();
  DAT_1802b3d50 = 7;
  _DAT_1802b3d48 = 0;
  DAT_1802b3d38._0_2_ = 0;
  DAT_1802b3d58 = 1;
  local_30 = 7;
  local_38 = 0;
  local_48 = 0;
  FUN_18003f2e0(&local_48,L"frame_log_n",0xb);
  puVar2 = (ushort *)FUN_1800ab0c0(&DAT_1802b3d28,&local_48);
  uVar7 = 1;
  uVar10 = 0xffffffff;
  uVar6 = 0;
  if (puVar2 == DAT_1802b3d28) {
LAB_1800a9dc4:
    local_68 = &local_48;
    local_78 = FUN_1800ab6c0(&DAT_1802b3d28);
    FUN_1800ab720(&DAT_1802b3d28,&local_68,puVar2,local_78 + 0x20);
    puVar2 = local_68;
  }
  else {
    puVar4 = puVar2 + 0x10;
    uVar1 = *(ulonglong *)(puVar2 + 0x18);
    if (7 < *(ulonglong *)(puVar2 + 0x1c)) {
      puVar4 = *(ushort **)puVar4;
    }
    puVar5 = &local_48;
    if (7 < local_30) {
      puVar5 = (ushort *)CONCAT62(uStack_46,local_48);
    }
    uVar9 = uVar1;
    if (local_38 < uVar1) {
      uVar9 = local_38;
    }
    for (; uVar8 = uVar6, uVar9 != 0; uVar9 = uVar9 - 1) {
      if (*puVar5 != *puVar4) {
        uVar8 = uVar7;
        if (*puVar5 < *puVar4) {
          uVar8 = uVar10;
        }
        break;
      }
      puVar5 = puVar5 + 1;
      puVar4 = puVar4 + 1;
    }
    if (uVar8 == 0) {
      if (local_38 < uVar1) {
        uVar8 = 0xffffffff;
      }
      else {
        uVar8 = (uint)(local_38 != uVar1);
      }
    }
    if ((int)uVar8 < 0) goto LAB_1800a9dc4;
  }
  puVar2[0x20] = 6;
  puVar2[0x21] = 0;
  if (7 < local_30) {
    operator_delete((void *)CONCAT62(uStack_46,local_48));
  }
  local_30 = 7;
  local_38 = 0;
  local_48 = 0;
  FUN_18003f2e0(&local_48,L"frame_log_e",0xb);
  puVar2 = (ushort *)FUN_1800ab0c0(&DAT_1802b3d28,&local_48);
  if (puVar2 == DAT_1802b3d28) {
LAB_1800a9ed4:
    local_68 = &local_48;
    local_78 = FUN_1800ab6c0(&DAT_1802b3d28);
    FUN_1800ab720(&DAT_1802b3d28,&local_68,puVar2,local_78 + 0x20);
    puVar2 = local_68;
  }
  else {
    puVar4 = puVar2 + 0x10;
    uVar1 = *(ulonglong *)(puVar2 + 0x18);
    if (7 < *(ulonglong *)(puVar2 + 0x1c)) {
      puVar4 = *(ushort **)puVar4;
    }
    puVar5 = &local_48;
    if (7 < local_30) {
      puVar5 = (ushort *)CONCAT62(uStack_46,local_48);
    }
    uVar9 = uVar1;
    if (local_38 < uVar1) {
      uVar9 = local_38;
    }
    for (; uVar8 = uVar6, uVar9 != 0; uVar9 = uVar9 - 1) {
      if (*puVar5 != *puVar4) {
        uVar8 = uVar7;
        if (*puVar5 < *puVar4) {
          uVar8 = uVar10;
        }
        break;
      }
      puVar5 = puVar5 + 1;
      puVar4 = puVar4 + 1;
    }
    if (uVar8 == 0) {
      if (local_38 < uVar1) {
        uVar8 = 0xffffffff;
      }
      else {
        uVar8 = (uint)(local_38 != uVar1);
      }
    }
    if ((int)uVar8 < 0) goto LAB_1800a9ed4;
  }
  puVar2[0x20] = 4;
  puVar2[0x21] = 0;
  if (7 < local_30) {
    operator_delete((void *)CONCAT62(uStack_46,local_48));
  }
  local_30 = 7;
  local_38 = 0;
  local_48 = 0;
  FUN_18003f2e0(&local_48,L"frame_log_w",0xb);
  puVar2 = (ushort *)FUN_1800ab0c0(&DAT_1802b3d28,&local_48);
  if (puVar2 == DAT_1802b3d28) {
LAB_1800a9fe4:
    local_68 = &local_48;
    local_78 = FUN_1800ab6c0(&DAT_1802b3d28);
    FUN_1800ab720(&DAT_1802b3d28,&local_68,puVar2,local_78 + 0x20);
    puVar2 = local_68;
  }
  else {
    puVar4 = puVar2 + 0x10;
    uVar1 = *(ulonglong *)(puVar2 + 0x18);
    if (7 < *(ulonglong *)(puVar2 + 0x1c)) {
      puVar4 = *(ushort **)puVar4;
    }
    puVar5 = &local_48;
    if (7 < local_30) {
      puVar5 = (ushort *)CONCAT62(uStack_46,local_48);
    }
    uVar9 = uVar1;
    if (local_38 < uVar1) {
      uVar9 = local_38;
    }
    for (; uVar8 = uVar6, uVar9 != 0; uVar9 = uVar9 - 1) {
      if (*puVar5 != *puVar4) {
        uVar8 = uVar7;
        if (*puVar5 < *puVar4) {
          uVar8 = uVar10;
        }
        break;
      }
      puVar5 = puVar5 + 1;
      puVar4 = puVar4 + 1;
    }
    if (uVar8 == 0) {
      if (local_38 < uVar1) {
        uVar8 = 0xffffffff;
      }
      else {
        uVar8 = (uint)(local_38 != uVar1);
      }
    }
    if ((int)uVar8 < 0) goto LAB_1800a9fe4;
  }
  puVar2[0x20] = 3;
  puVar2[0x21] = 0;
  if (7 < local_30) {
    operator_delete((void *)CONCAT62(uStack_46,local_48));
  }
  local_30 = 7;
  local_38 = 0;
  local_48 = 0;
  FUN_18003f2e0(&local_48,L"frame_log_i",0xb);
  puVar2 = (ushort *)FUN_1800ab0c0(&DAT_1802b3d28,&local_48);
  if (puVar2 == DAT_1802b3d28) {
LAB_1800aa0f4:
    local_68 = &local_48;
    local_78 = FUN_1800ab6c0(&DAT_1802b3d28);
    FUN_1800ab720(&DAT_1802b3d28,&local_68,puVar2,local_78 + 0x20);
    puVar2 = local_68;
  }
  else {
    puVar4 = puVar2 + 0x10;
    uVar1 = *(ulonglong *)(puVar2 + 0x18);
    if (7 < *(ulonglong *)(puVar2 + 0x1c)) {
      puVar4 = *(ushort **)puVar4;
    }
    puVar5 = &local_48;
    if (7 < local_30) {
      puVar5 = (ushort *)CONCAT62(uStack_46,local_48);
    }
    uVar9 = uVar1;
    if (local_38 < uVar1) {
      uVar9 = local_38;
    }
    for (; uVar8 = uVar6, uVar9 != 0; uVar9 = uVar9 - 1) {
      if (*puVar5 != *puVar4) {
        uVar8 = uVar7;
        if (*puVar5 < *puVar4) {
          uVar8 = uVar10;
        }
        break;
      }
      puVar5 = puVar5 + 1;
      puVar4 = puVar4 + 1;
    }
    if (uVar8 == 0) {
      if (local_38 < uVar1) {
        uVar8 = 0xffffffff;
      }
      else {
        uVar8 = (uint)(local_38 != uVar1);
      }
    }
    if ((int)uVar8 < 0) goto LAB_1800aa0f4;
  }
  puVar2[0x20] = 2;
  puVar2[0x21] = 0;
  if (7 < local_30) {
    operator_delete((void *)CONCAT62(uStack_46,local_48));
  }
  local_30 = 7;
  local_38 = 0;
  local_48 = 0;
  FUN_18003f2e0(&local_48,L"frame_log_d",0xb);
  puVar2 = (ushort *)FUN_1800ab0c0(&DAT_1802b3d28,&local_48);
  if (puVar2 == DAT_1802b3d28) {
LAB_1800aa204:
    local_68 = &local_48;
    local_78 = FUN_1800ab6c0(&DAT_1802b3d28);
    FUN_1800ab720(&DAT_1802b3d28,&local_68,puVar2,local_78 + 0x20);
    puVar2 = local_68;
  }
  else {
    puVar4 = puVar2 + 0x10;
    uVar1 = *(ulonglong *)(puVar2 + 0x18);
    if (7 < *(ulonglong *)(puVar2 + 0x1c)) {
      puVar4 = *(ushort **)puVar4;
    }
    puVar5 = &local_48;
    if (7 < local_30) {
      puVar5 = (ushort *)CONCAT62(uStack_46,local_48);
    }
    uVar9 = uVar1;
    if (local_38 < uVar1) {
      uVar9 = local_38;
    }
    for (; uVar8 = uVar6, uVar9 != 0; uVar9 = uVar9 - 1) {
      if (*puVar5 != *puVar4) {
        uVar8 = uVar7;
        if (*puVar5 < *puVar4) {
          uVar8 = uVar10;
        }
        break;
      }
      puVar5 = puVar5 + 1;
      puVar4 = puVar4 + 1;
    }
    if (uVar8 == 0) {
      if (local_38 < uVar1) {
        uVar8 = 0xffffffff;
      }
      else {
        uVar8 = (uint)(local_38 != uVar1);
      }
    }
    if ((int)uVar8 < 0) goto LAB_1800aa204;
  }
  puVar2[0x20] = 1;
  puVar2[0x21] = 0;
  if (7 < local_30) {
    operator_delete((void *)CONCAT62(uStack_46,local_48));
  }
  local_30 = 7;
  local_38 = 0;
  local_48 = 0;
  FUN_18003f2e0(&local_48,L"frame_log_t",0xb);
  puVar2 = (ushort *)FUN_1800ab0c0(&DAT_1802b3d28,&local_48);
  if (puVar2 != DAT_1802b3d28) {
    puVar4 = puVar2 + 0x10;
    uVar1 = *(ulonglong *)(puVar2 + 0x18);
    if (7 < *(ulonglong *)(puVar2 + 0x1c)) {
      puVar4 = *(ushort **)puVar4;
    }
    puVar5 = &local_48;
    if (7 < local_30) {
      puVar5 = (ushort *)CONCAT62(uStack_46,local_48);
    }
    uVar9 = uVar1;
    if (local_38 < uVar1) {
      uVar9 = local_38;
    }
    for (; uVar9 != 0; uVar9 = uVar9 - 1) {
      if (*puVar5 != *puVar4) {
        uVar6 = uVar7;
        if (*puVar5 < *puVar4) {
          uVar6 = 0xffffffff;
        }
        break;
      }
      puVar5 = puVar5 + 1;
      puVar4 = puVar4 + 1;
    }
    if (uVar6 == 0) {
      if (local_38 < uVar1) {
        uVar6 = 0xffffffff;
      }
      else {
        uVar6 = (uint)(local_38 != uVar1);
      }
    }
    if (-1 < (int)uVar6) goto LAB_1800aa33a;
  }
  local_68 = &local_48;
  local_78 = FUN_1800ab6c0(&DAT_1802b3d28);
  FUN_1800ab720(&DAT_1802b3d28,&local_68,puVar2,local_78 + 0x20);
  puVar2 = local_68;
LAB_1800aa33a:
  puVar2[0x20] = 0;
  puVar2[0x21] = 0;
  if (7 < local_30) {
    operator_delete((void *)CONCAT62(uStack_46,local_48));
  }
  puVar3 = (undefined8 *)FUN_18008f4e0(&local_48);
  if (puVar3 != &DAT_1802b3d38) {
    if (7 < DAT_1802b3d50) {
      operator_delete((void *)CONCAT62(DAT_1802b3d38._2_6_,(undefined2)DAT_1802b3d38));
    }
    DAT_1802b3d50 = 7;
    _DAT_1802b3d48 = 0;
    DAT_1802b3d38._0_2_ = 0;
    FUN_18003ee10(&DAT_1802b3d38,puVar3);
  }
  if (7 < local_30) {
    operator_delete((void *)CONCAT62(uStack_46,local_48));
  }
  return &DAT_1802b3d10;
}

