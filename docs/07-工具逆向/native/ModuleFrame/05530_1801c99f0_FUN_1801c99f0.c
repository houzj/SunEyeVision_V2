
undefined8 * FUN_1801c99f0(longlong param_1,longlong param_2)

{
  undefined1 auVar1 [16];
  int iVar2;
  longlong lVar3;
  longlong *plVar4;
  undefined8 *puVar5;
  longlong lVar6;
  __uint64 _Var7;
  int *piVar8;
  void *pvVar9;
  undefined8 *puVar10;
  undefined8 **ppuVar11;
  int **ppiVar12;
  int iVar13;
  uint uVar14;
  int iVar15;
  uint uVar16;
  undefined8 *puVar17;
  ulonglong uVar18;
  undefined8 *puVar19;
  int *piVar20;
  ulonglong uVar21;
  longlong local_res10;
  undefined8 *local_res18;
  int *local_res20;
  uint *local_68;
  undefined8 *local_60;
  
  local_res10 = param_2;
  if ((*(char *)(param_1 + 0x10) != '\0') &&
     (lVar6 = *(longlong *)(*(longlong *)(param_2 + 0x10) + 0x10), lVar3 = FUN_180191c90(),
     lVar6 == lVar3)) {
    plVar4 = (longlong *)FUN_18016dce0();
    puVar5 = (undefined8 *)(**(code **)(*plVar4 + 8))(plVar4,local_res10);
    return puVar5;
  }
  plVar4 = (longlong *)FUN_1801c93a0(*(undefined8 *)(param_1 + 0x18),&local_res10);
  if (*plVar4 != 0) {
    return *(undefined8 **)(*plVar4 + 0x40);
  }
  local_68 = operator_new(0x50);
  puVar5 = (undefined8 *)0x0;
  if (local_68 == (uint *)0x0) {
    local_68 = (uint *)0x0;
  }
  else {
    local_68[0xc] = 0;
    local_68[0xd] = 0;
    local_68[0xe] = 0;
    local_68[0xf] = 0;
    local_68[0x10] = 0;
    local_68[0x11] = 0;
    local_68[0x12] = 0;
    local_68[0x13] = 0;
  }
  *plVar4 = (longlong)local_68;
  *(longlong *)(local_68 + 10) = local_res10;
  lVar6 = *(longlong *)(param_1 + 8);
  if (lVar6 == 0) {
    lVar6 = *(longlong *)(*(longlong *)(local_res10 + 0x10) + 0x10);
  }
  *(longlong *)(local_68 + 8) = lVar6;
  *(longlong *)(local_68 + 6) = param_1;
  auVar1._8_8_ = 0;
  auVar1._0_8_ = (longlong)(*(int *)(local_res10 + 0x2c) + *(int *)(local_res10 + 0x38));
  _Var7 = SUB168(ZEXT816(4) * auVar1,0);
  if (SUB168(ZEXT816(4) * auVar1,8) != 0) {
    _Var7 = 0xffffffffffffffff;
  }
  piVar8 = operator_new(_Var7);
  local_res20 = piVar8;
  if (piVar8 != *(int **)(local_68 + 0xc)) {
    operator_delete__(*(int **)(local_68 + 0xc));
    *(int **)(local_68 + 0xc) = piVar8;
  }
  uVar14 = 0x18;
  if (*(int *)(*(longlong *)(local_res10 + 0x10) + 0x7c) == 3) {
    local_68[1] = 0xffffffff;
  }
  else {
    local_68[1] = 0x18;
    iVar2 = *(int *)(local_res10 + 0x2c) + 0x1f;
    iVar2 = ((int)(iVar2 + (iVar2 >> 0x1f & 0x1fU)) >> 5) * 4 + 0x1f;
    uVar14 = (iVar2 >> 0x1f & 7U) + iVar2 & 0xfffffff8;
  }
  if (*(int *)(*(longlong *)(local_res10 + 0x10) + 0x7c) == 3) {
    local_68[5] = uVar14;
    uVar14 = ((int)(uVar14 + 8) >> 0x1f & 7U) + uVar14 + 8 & 0xfffffff8;
  }
  else {
    local_68[5] = 0xffffffff;
  }
  if (0 < *(int *)(local_res10 + 0x38)) {
    local_68[2] = uVar14;
    iVar2 = *(int *)(local_res10 + 0x38) * 4 + 7 + uVar14;
    uVar14 = (iVar2 >> 0x1f & 7U) + iVar2 & 0xfffffff8;
  }
  if (*(int *)(local_res10 + 0x68) < 1) {
    local_68[4] = 0xffffffff;
  }
  else {
    local_68[4] = uVar14;
    uVar14 = ((int)(uVar14 + 0x1f) >> 0x1f & 7U) + uVar14 + 0x1f & 0xfffffff8;
  }
  lVar6 = local_res10;
  puVar10 = puVar5;
  puVar17 = puVar5;
  piVar20 = piVar8;
  if (0 < *(int *)(local_res10 + 0x2c)) {
    do {
      if (*(longlong *)(*(longlong *)(lVar6 + 0x30) + 0x58 + (longlong)puVar17) == 0) {
        iVar2 = FUN_1801c9810((longlong)(int)puVar10 * 0x90 + *(longlong *)(lVar6 + 0x30));
        local_res18 = (undefined8 *)CONCAT44(local_res18._4_4_,iVar2);
        ppuVar11 = &local_res18;
        if (7 < iVar2) {
          ppuVar11 = (undefined8 **)&DAT_180216a00;
        }
        iVar15 = *(int *)ppuVar11;
        iVar15 = ((int)(iVar15 + -1 + uVar14) / iVar15) * iVar15;
        *piVar8 = iVar15;
        uVar14 = iVar15 + iVar2;
        lVar6 = local_res10;
      }
      uVar16 = (int)puVar10 + 1;
      piVar8 = piVar8 + 1;
      puVar10 = (undefined8 *)(ulonglong)uVar16;
      puVar17 = puVar17 + 0x12;
      piVar20 = local_res20;
    } while ((int)uVar16 < *(int *)(lVar6 + 0x2c));
  }
  puVar10 = puVar5;
  puVar17 = puVar5;
  if (0 < *(int *)(lVar6 + 0x38)) {
    do {
      uVar14 = ((int)(uVar14 + 7) >> 0x1f & 7U) + uVar14 + 7 & 0xfffffff8;
      piVar20[(longlong)*(int *)(lVar6 + 0x2c) + (longlong)puVar10] = uVar14;
      uVar14 = uVar14 + 8;
      uVar16 = (int)puVar17 + 1;
      lVar6 = local_res10;
      puVar10 = (undefined8 *)((longlong)puVar10 + 1);
      puVar17 = (undefined8 *)(ulonglong)uVar16;
    } while ((int)uVar16 < *(int *)(local_res10 + 0x38));
  }
  uVar14 = uVar14 + 7 + ((int)(uVar14 + 7) >> 0x1f & 7U) & 0xfffffff8;
  local_68[3] = uVar14;
  iVar2 = uVar14 + 0xf;
  uVar14 = iVar2 + (iVar2 >> 0x1f & 7U) & 0xfffffff8;
  *local_68 = uVar14;
  local_60 = operator_new((longlong)(int)uVar14);
  local_res18 = local_60;
  memset(local_60,0,(longlong)(int)uVar14);
  *(undefined8 **)(local_68 + 0x10) = local_60;
  if (local_60 == (undefined8 *)0x0) {
    local_60 = (undefined8 *)0x0;
  }
  else {
    *local_60 = google::protobuf::DynamicMessage::vftable;
    local_60[1] = local_68;
    *(undefined4 *)(local_60 + 2) = 0;
    FUN_1801ca120(local_60);
  }
  piVar8 = local_res20;
  if (*(int *)(local_res10 + 0x38) < 1) {
    pvVar9 = operator_new(0x58);
    puVar10 = puVar5;
    if (pvVar9 != (void *)0x0) {
      puVar10 = (undefined8 *)
                FUN_180196040(pvVar9,*(undefined8 *)(local_68 + 10),*(undefined8 *)(local_68 + 0x10)
                              ,*(undefined8 *)(local_68 + 0xc),local_68[1],local_68[3],local_68[4],
                              *(undefined8 *)(local_68 + 8),param_1,*local_68,0xffffffff,local_68[5]
                             );
    }
    puVar5 = *(undefined8 **)(local_68 + 0xe);
    if (puVar10 == puVar5) goto LAB_1801c9f4b;
    if (puVar5 != (undefined8 *)0x0) {
      (**(code **)*puVar5)(puVar5,1);
    }
  }
  else {
    local_res18 = (undefined8 *)((ulonglong)local_res18 & 0xffffffff00000000);
    lVar6 = local_res10;
    puVar17 = puVar5;
    puVar19 = puVar5;
    do {
      iVar2 = (int)puVar17;
      uVar18 = 0;
      lVar3 = *(longlong *)(lVar6 + 0x40) + (longlong)puVar19;
      uVar21 = uVar18;
      if (0 < *(int *)(lVar3 + 0x1c)) {
        do {
          lVar6 = *(longlong *)(uVar21 + *(longlong *)(lVar3 + 0x20));
          iVar2 = FUN_1801ca030(lVar6);
          local_res20 = (int *)CONCAT44(local_res20._4_4_,iVar2);
          ppiVar12 = &local_res20;
          if (7 < iVar2) {
            ppiVar12 = (int **)&DAT_180216a00;
          }
          iVar15 = *(int *)ppiVar12;
          iVar15 = (((int)puVar5 + -1 + iVar15) / iVar15) * iVar15;
          if (*(char *)(lVar6 + 0x44) == '\0') {
            iVar13 = (int)((lVar6 - *(longlong *)(*(longlong *)(lVar6 + 0x50) + 0x30)) / 0x90);
          }
          else {
            if (*(longlong *)(lVar6 + 0x60) == 0) {
              lVar3 = *(longlong *)(*(longlong *)(lVar6 + 0x30) + 0x88);
            }
            else {
              lVar3 = *(longlong *)(*(longlong *)(lVar6 + 0x60) + 0x80);
            }
            iVar13 = (int)((lVar6 - lVar3) / 0x90);
          }
          piVar8[iVar13] = iVar15;
          puVar5 = (undefined8 *)(ulonglong)(uint)(iVar15 + iVar2);
          uVar14 = (int)uVar18 + 1;
          uVar18 = (ulonglong)uVar14;
          lVar3 = *(longlong *)(local_res10 + 0x40) + (longlong)puVar19;
          uVar21 = uVar21 + 8;
        } while ((int)uVar14 < *(int *)(lVar3 + 0x1c));
        iVar2 = (int)local_res18;
        lVar6 = local_res10;
      }
      puVar10 = (undefined8 *)0x0;
      uVar14 = iVar2 + 1;
      puVar17 = (undefined8 *)(ulonglong)uVar14;
      local_res18 = (undefined8 *)CONCAT44(local_res18._4_4_,uVar14);
      puVar19 = puVar19 + 6;
    } while ((int)uVar14 < *(int *)(lVar6 + 0x38));
    pvVar9 = operator_new((longlong)(int)puVar5);
    *(void **)(local_68 + 0x12) = pvVar9;
    FUN_1801c94d0(*(undefined8 *)(local_68 + 10),*(undefined8 *)(local_68 + 0xc),pvVar9);
    pvVar9 = operator_new(0x58);
    if (pvVar9 != (void *)0x0) {
      puVar10 = (undefined8 *)
                FUN_1801960d0(pvVar9,*(undefined8 *)(local_68 + 10),*(undefined8 *)(local_68 + 0x10)
                              ,*(undefined8 *)(local_68 + 0xc),local_68[1],local_68[3],local_68[4],
                              *(undefined8 *)(local_68 + 0x12),local_68[2],
                              *(undefined8 *)(local_68 + 8),param_1,*local_68,0xffffffff,local_68[5]
                             );
    }
    puVar5 = *(undefined8 **)(local_68 + 0xe);
    if (puVar10 == puVar5) goto LAB_1801c9f4b;
    if (puVar5 != (undefined8 *)0x0) {
      (**(code **)*puVar5)(puVar5,1);
    }
  }
  *(undefined8 **)(local_68 + 0xe) = puVar10;
LAB_1801c9f4b:
  FUN_1801c96a0(local_60);
  return local_60;
}

