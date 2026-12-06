
undefined8 FUN_1800efb90(longlong *param_1,undefined4 param_2)

{
  longlong *plVar1;
  int *piVar2;
  char cVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  code *pcVar7;
  undefined8 *puVar8;
  int iVar9;
  undefined4 uVar10;
  longlong *plVar11;
  longlong lVar12;
  undefined8 uVar13;
  longlong lVar14;
  longlong lVar15;
  undefined4 *puVar16;
  longlong *plVar17;
  longlong *plVar18;
  longlong lVar19;
  longlong *plVar20;
  longlong *local_res8;
  undefined4 local_res10 [2];
  undefined1 local_res18;
  longlong *local_res20;
  undefined4 **ppuVar21;
  longlong *local_b8;
  longlong local_b0;
  longlong *local_a8;
  longlong *local_a0;
  longlong *local_98;
  longlong *local_90;
  undefined4 *local_88;
  longlong *local_80;
  undefined4 *local_78;
  undefined8 local_70;
  longlong *local_68 [2];
  longlong *local_58 [3];
  
  local_70 = 0xfffffffffffffffe;
  plVar20 = param_1 + 0x32;
  local_res8 = param_1;
  local_res10[0] = param_2;
  local_98 = plVar20;
  iVar9 = _Mtx_lock(plVar20);
  if (iVar9 != 0) {
    std::_Throw_C_error(iVar9);
  }
  local_b0 = 0;
  plVar11 = (longlong *)FUN_18001f150();
  plVar18 = param_1 + 0x19;
  plVar17 = (longlong *)*plVar18;
  local_b8 = plVar11;
  FUN_18009ac40(plVar18,&local_80,local_res10);
  lVar19 = 0;
  if (local_80 != plVar17) {
    FUN_18009ac40(plVar18,&local_res20,local_res10);
    if (local_res20 == plVar17) {
      local_88 = local_res10;
      lVar19 = *plVar17;
      ppuVar21 = &local_88;
      lVar12 = FUN_1800f3910();
      if (param_1[0x1a] == 0x666666666666665) {
        std::_Xlength_error("list<T> too long");
        pcVar7 = (code *)swi(3);
        uVar13 = (*pcVar7)();
        return uVar13;
      }
      param_1[0x1a] = param_1[0x1a] + 1;
      *(longlong *)(lVar19 + 8) = lVar12;
      **(longlong **)(lVar12 + 8) = lVar12;
      FUN_1800f1cc0(plVar18,local_68,*(longlong *)*plVar18 + 0x10,*(longlong *)*plVar18,ppuVar21);
      local_res20 = local_68[0];
    }
    local_res18 = 0;
    FUN_1800f1970(&local_b8,local_res20 + 3,0);
    FUN_1800f0a20(plVar18,local_res10);
    lVar19 = local_b0;
    plVar11 = local_b8;
  }
  plVar18 = param_1 + 0x11;
  plVar17 = (longlong *)*plVar18;
  local_a8 = plVar18;
  FUN_18009ac40(plVar18,&local_90,local_res10);
  if (local_90 != plVar17) {
    FUN_18009ac40(plVar18,&local_a0,local_res10);
    if (local_a0 == plVar17) {
      local_78 = local_res10;
      lVar12 = *plVar17;
      ppuVar21 = &local_78;
      lVar14 = FUN_1800f38a0();
      if (param_1[0x12] == 0x666666666666665) {
        std::_Xlength_error("list<T> too long");
        pcVar7 = (code *)swi(3);
        uVar13 = (*pcVar7)();
        return uVar13;
      }
      param_1[0x12] = param_1[0x12] + 1;
      *(longlong *)(lVar12 + 8) = lVar14;
      **(longlong **)(lVar14 + 8) = lVar14;
      FUN_1800f1e30(plVar18,local_58,*(longlong *)*plVar18 + 0x10,*(longlong *)*plVar18,ppuVar21);
      local_a0 = local_58[0];
    }
    puVar4 = (undefined8 *)local_a0[3];
    puVar5 = (undefined8 *)*puVar4;
    while (puVar5 != puVar4) {
      lVar14 = puVar5[9];
      for (lVar12 = puVar5[8]; lVar12 != lVar14; lVar12 = lVar12 + 0x10) {
        lVar15 = FUN_18001f260();
        if (lVar19 == 0x7fffffffffffffe) {
          std::_Xlength_error("list<T> too long");
          pcVar7 = (code *)swi(3);
          uVar13 = (*pcVar7)();
          return uVar13;
        }
        lVar19 = lVar19 + 1;
        plVar11[1] = lVar15;
        **(longlong **)(lVar15 + 8) = lVar15;
        local_b0 = lVar19;
      }
      plVar18 = local_a8;
      if (*(char *)((longlong)puVar5 + 0x19) == '\0') {
        puVar6 = (undefined8 *)puVar5[2];
        if (*(char *)((longlong)puVar6 + 0x19) == '\0') {
          cVar3 = *(char *)((longlong)*puVar6 + 0x19);
          puVar5 = puVar6;
          puVar6 = (undefined8 *)*puVar6;
          while (cVar3 == '\0') {
            cVar3 = *(char *)((longlong)*puVar6 + 0x19);
            puVar5 = puVar6;
            puVar6 = (undefined8 *)*puVar6;
          }
        }
        else {
          cVar3 = *(char *)((longlong)puVar5[1] + 0x19);
          puVar8 = (undefined8 *)puVar5[1];
          puVar6 = puVar5;
          while ((puVar5 = puVar8, cVar3 == '\0' && (puVar6 == (undefined8 *)puVar5[2]))) {
            cVar3 = *(char *)((longlong)puVar5[1] + 0x19);
            puVar8 = (undefined8 *)puVar5[1];
            puVar6 = puVar5;
          }
        }
      }
    }
    FUN_1800f0be0(plVar18,local_res10);
  }
  plVar18 = local_res8;
  FUN_18009ac40(local_res8 + 0x21,&local_res8,local_res10);
  plVar17 = local_res8;
  if (local_res8 == (longlong *)plVar18[0x21]) {
    puVar16 = (undefined4 *)FUN_1800f0cf0(plVar18 + 0x21,local_res10);
    uVar10 = FUN_1800f0200(plVar18,local_res10[0]);
    *puVar16 = uVar10;
    FUN_18009ac40(plVar18 + 0x21,&local_a8,local_res10);
    local_res8 = local_a8;
    plVar17 = local_a8;
  }
  else if ((ulonglong)(longlong)(int)local_res8[3] <= (ulonglong)local_res8[5]) {
    plVar18 = *(longlong **)local_res8[4];
    *(longlong *)plVar18[1] = *plVar18;
    *(longlong *)(*plVar18 + 8) = plVar18[1];
    local_res8[5] = local_res8[5] + -1;
    FUN_18001ee90(plVar18 + 2);
    operator_delete((void *)plVar18[2]);
    operator_delete(plVar18);
  }
  lVar19 = plVar17[4];
  lVar12 = FUN_1800f2870();
  if (plVar17[5] != 0x7fffffffffffffe) {
    plVar17[5] = plVar17[5] + 1;
    *(longlong *)(lVar19 + 8) = lVar12;
    **(longlong **)(lVar12 + 8) = lVar12;
    plVar18 = (longlong *)*local_b8;
    *local_b8 = (longlong)local_b8;
    local_b8[1] = (longlong)local_b8;
    plVar17 = local_b8;
    if (plVar18 != local_b8) {
      do {
        plVar11 = (longlong *)*plVar18;
        plVar20 = (longlong *)plVar18[3];
        if (plVar20 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar20 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          plVar17 = local_b8;
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar20)(plVar20);
            LOCK();
            piVar2 = (int *)((longlong)plVar20 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            plVar17 = local_b8;
            if (*piVar2 == 0) {
              (**(code **)(*plVar20 + 8))(plVar20);
              plVar17 = local_b8;
            }
          }
        }
        operator_delete(plVar18);
        plVar18 = plVar11;
        plVar20 = local_98;
      } while (plVar11 != plVar17);
    }
    operator_delete(plVar17);
    iVar9 = _Mtx_unlock(plVar20);
    if (iVar9 != 0) {
      std::_Throw_C_error(iVar9);
    }
    return 0;
  }
  std::_Xlength_error("list<T> too long");
  pcVar7 = (code *)swi(3);
  uVar13 = (*pcVar7)();
  return uVar13;
}

