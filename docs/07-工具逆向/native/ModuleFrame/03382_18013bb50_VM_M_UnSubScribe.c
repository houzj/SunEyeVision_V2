
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

longlong VM_M_UnSubScribe(int param_1,char *param_2)

{
  ulonglong uVar1;
  undefined1 *puVar2;
  longlong lVar3;
  char cVar4;
  uint uVar5;
  uint uVar6;
  ulonglong uVar7;
  undefined8 uVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  undefined1 *puVar11;
  undefined8 *puVar12;
  longlong lVar13;
  undefined8 *puVar14;
  ulonglong _Size;
  ulonglong uVar15;
  longlong lVar16;
  undefined8 *puVar17;
  undefined1 auStack_b8 [32];
  undefined4 local_98;
  undefined8 *local_90;
  char *local_88;
  undefined8 *local_78;
  undefined8 *local_70;
  undefined1 local_68;
  undefined7 uStack_67;
  ulonglong local_58;
  ulonglong local_50;
  ulonglong local_48;
  
                    /* 0x13bb50  239  VM_M_UnSubScribe */
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_b8;
  if (param_2 == (char *)0x0) {
    return 0xe0000001;
  }
  lVar13 = -1;
  uVar7 = 0xffffffffffffffff;
  do {
    uVar7 = uVar7 + 1;
  } while (param_2[uVar7] != '\0');
  if (0x80 < uVar7) {
    return 0xe0000001;
  }
  cVar4 = FUN_18001dbc0(2);
  if (cVar4 != '\0') {
    uVar8 = FUN_18001db50();
    local_90 = (undefined8 *)CONCAT44(local_90._4_4_,param_1);
    local_98 = 0x32b;
    local_88 = param_2;
    FUN_180015b40(uVar8,2,"[%s@%d] VM_M_UnSubScribe(moduleId=%d, inputName=%s)","VM_M_UnSubScribe");
  }
  lVar16 = 0;
  local_50 = 0xf;
  local_58 = 0;
  local_68 = 0;
  uVar6 = 0;
  cVar4 = *param_2;
  lVar3 = lVar16;
  while (cVar4 != '\0') {
    lVar13 = lVar13 + 1;
    lVar3 = lVar13;
    cVar4 = param_2[lVar13];
  }
  FUN_180006300(&local_68,param_2,lVar3);
  if ((DAT_1802b3cd8 & 1) == 0) {
    DAT_1802b3cd8 = DAT_1802b3cd8 | 1;
    FUN_1800fb080();
    atexit(FUN_180202fd0);
  }
  FUN_1801e5810(&DAT_1802b3d00);
  uVar15 = local_50;
  uVar7 = local_58;
  puVar10 = (undefined8 *)DAT_1802b3ce8[1];
  local_78 = DAT_1802b3ce8;
  if (*(char *)((longlong)DAT_1802b3ce8[1] + 0x19) == '\0') {
    do {
      if (*(int *)(puVar10 + 4) < param_1) {
        puVar9 = (undefined8 *)puVar10[2];
      }
      else {
        puVar9 = (undefined8 *)*puVar10;
        local_78 = puVar10;
      }
      puVar10 = puVar9;
    } while (*(char *)((longlong)puVar9 + 0x19) == '\0');
    if ((local_78 == DAT_1802b3ce8) || (param_1 < *(int *)(local_78 + 4))) goto LAB_18013bc85;
  }
  else {
LAB_18013bc85:
    local_78 = DAT_1802b3ce8;
  }
  if ((local_78 == DAT_1802b3ce8) ||
     (local_78 = (undefined8 *)local_78[5], local_78 == (undefined8 *)0x0)) {
    FUN_1801e5770(&DAT_1802b3d00);
    lVar16 = 0xe000031b;
    goto LAB_18013be7f;
  }
  puVar2 = (undefined1 *)CONCAT71(uStack_67,local_68);
  puVar10 = (undefined8 *)*local_78;
  cVar4 = *(char *)((longlong)puVar10[1] + 0x19);
  puVar9 = local_78;
  puVar17 = puVar10;
  puVar12 = (undefined8 *)puVar10[1];
  while (local_78 = puVar9, cVar4 == '\0') {
    uVar1 = puVar12[6];
    puVar9 = puVar12 + 4;
    puVar11 = &local_68;
    if (0xf < uVar15) {
      puVar11 = puVar2;
    }
    if (0xf < (ulonglong)puVar12[7]) {
      puVar9 = (undefined8 *)*puVar9;
    }
    _Size = uVar7;
    if (uVar1 < uVar7) {
      _Size = uVar1;
    }
    uVar5 = uVar6;
    if (_Size != 0) {
      uVar5 = memcmp(puVar9,puVar11,_Size);
    }
    if (uVar5 == 0) {
      if (uVar7 <= uVar1) {
        uVar5 = (uint)(uVar1 != uVar7);
        goto LAB_18013bd29;
      }
LAB_18013bd35:
      puVar14 = (undefined8 *)puVar12[2];
    }
    else {
LAB_18013bd29:
      if ((int)uVar5 < 0) goto LAB_18013bd35;
      puVar14 = (undefined8 *)*puVar12;
      puVar17 = puVar12;
    }
    puVar2 = (undefined1 *)CONCAT71(uStack_67,local_68);
    puVar9 = local_78;
    puVar12 = puVar14;
    cVar4 = *(char *)((longlong)puVar14 + 0x19);
  }
  if (puVar17 == puVar10) {
LAB_18013bd9d:
    local_78 = puVar10;
  }
  else {
    uVar1 = puVar17[6];
    puVar12 = puVar17 + 4;
    if (0xf < (ulonglong)puVar17[7]) {
      puVar12 = (undefined8 *)*puVar12;
    }
    puVar11 = &local_68;
    if (0xf < uVar15) {
      puVar11 = puVar2;
    }
    uVar15 = uVar1;
    if (uVar7 < uVar1) {
      uVar15 = uVar7;
    }
    if (uVar15 != 0) {
      uVar6 = memcmp(puVar11,puVar12,uVar15);
    }
    if (uVar6 == 0) {
      if (uVar7 < uVar1) goto LAB_18013bd9d;
      uVar6 = (uint)(uVar7 != uVar1);
    }
    local_78 = puVar17;
    if ((int)uVar6 < 0) goto LAB_18013bd9d;
  }
  if (local_78 == puVar10) {
    lVar16 = 0xe000031b;
    FUN_1801e5770(&DAT_1802b3d00);
  }
  else {
    FUN_18007e780(puVar9,&local_78,&local_68);
    puVar10 = local_78;
    while (puVar10 != local_70) {
      if (*(char *)((longlong)puVar10 + 0x19) == '\0') {
        puVar17 = (undefined8 *)puVar10[2];
        if (*(char *)((longlong)puVar17 + 0x19) == '\0') {
          cVar4 = *(char *)((longlong)*puVar17 + 0x19);
          puVar10 = puVar17;
          puVar17 = (undefined8 *)*puVar17;
          while (cVar4 == '\0') {
            cVar4 = *(char *)((longlong)*puVar17 + 0x19);
            puVar10 = puVar17;
            puVar17 = (undefined8 *)*puVar17;
          }
        }
        else {
          cVar4 = *(char *)((longlong)puVar10[1] + 0x19);
          puVar12 = (undefined8 *)puVar10[1];
          puVar17 = puVar10;
          while ((puVar10 = puVar12, cVar4 == '\0' && (puVar17 == (undefined8 *)puVar10[2]))) {
            cVar4 = *(char *)((longlong)puVar10[1] + 0x19);
            puVar12 = (undefined8 *)puVar10[1];
            puVar17 = puVar10;
          }
        }
      }
    }
    FUN_18006ec20(puVar9,&local_78);
    FUN_1801e5770(&DAT_1802b3d00);
  }
LAB_18013be7f:
  if (0xf < local_50) {
    operator_delete((void *)CONCAT71(uStack_67,local_68));
  }
  cVar4 = FUN_18001dbc0(2);
  if (cVar4 == '\0') {
    return lVar16;
  }
  puVar10 = (undefined8 *)FUN_18008f870(&local_68,lVar16);
  if (0xf < (ulonglong)puVar10[3]) {
    puVar10 = (undefined8 *)*puVar10;
  }
  uVar8 = FUN_18001db50();
  local_98 = 0x32f;
  local_90 = puVar10;
  FUN_180015b40(uVar8,2,"[%s@%d] return code: %s","VM_M_UnSubScribe");
  if (0xf < local_50) {
    operator_delete((void *)CONCAT71(uStack_67,local_68));
    return lVar16;
  }
  return lVar16;
}

