
undefined8
FUN_1800fddd0(longlong *param_1,int param_2,undefined8 param_3,undefined8 param_4,undefined8 param_5
             ,undefined8 param_6)

{
  longlong *plVar1;
  char cVar2;
  undefined8 *puVar3;
  longlong *plVar4;
  longlong *plVar5;
  int *piVar6;
  HANDLE pvVar7;
  longlong lVar8;
  longlong *plVar9;
  longlong **pplVar10;
  undefined8 uVar11;
  undefined8 uVar12;
  undefined8 *puVar13;
  int *piVar14;
  undefined8 *puVar15;
  undefined8 *puVar16;
  longlong *plVar17;
  undefined4 uVar18;
  int *local_res8;
  int local_res10 [2];
  undefined8 *local_88;
  undefined8 local_80;
  int *local_78;
  undefined8 local_70;
  longlong *plStack_68;
  longlong *local_60;
  undefined8 local_58;
  longlong *local_48;
  undefined1 local_40 [8];
  longlong *local_38;
  
  local_80 = 0xfffffffffffffffe;
  local_res10[0] = param_2;
  piVar6 = operator_new(0x50);
  piVar14 = (int *)0x0;
  local_78 = piVar6;
  if (piVar6 != (int *)0x0) {
    *piVar6 = local_res10[0];
    *(undefined8 *)(piVar6 + 2) = param_4;
    *(undefined8 *)(piVar6 + 4) = param_5;
    *(undefined8 *)(piVar6 + 6) = param_6;
    LOCK();
    piVar6[8] = 0;
    UNLOCK();
    piVar6[0x10] = 0xf;
    piVar6[0x11] = 0;
    piVar6[0xe] = 0;
    piVar6[0xf] = 0;
    *(undefined1 *)(piVar6 + 10) = 0;
    FUN_180006470(piVar6 + 10,param_3,0,0xffffffffffffffff);
    pvVar7 = CreateEventW((LPSECURITY_ATTRIBUTES)0x0,1,0,(LPCWSTR)0x0);
    *(HANDLE *)(piVar6 + 0x12) = pvVar7;
    piVar14 = piVar6;
  }
  local_70 = 0;
  plStack_68 = (longlong *)0x0;
  uVar18 = FUN_1800fefb0(&local_70,piVar14);
  puVar3 = (undefined8 *)*param_1;
  cVar2 = *(char *)((longlong)puVar3[1] + 0x19);
  puVar16 = puVar3;
  puVar15 = (undefined8 *)puVar3[1];
  while (cVar2 == '\0') {
    if (*(int *)(puVar15 + 4) < local_res10[0]) {
      puVar13 = (undefined8 *)puVar15[2];
      puVar15 = puVar16;
    }
    else {
      puVar13 = (undefined8 *)*puVar15;
    }
    puVar16 = puVar15;
    puVar15 = puVar13;
    cVar2 = *(char *)((longlong)puVar13 + 0x19);
  }
  if ((puVar16 == puVar3) || (local_res10[0] < *(int *)(puVar16 + 4))) {
    local_res8 = local_res10;
    lVar8 = FUN_180085750(param_1,local_res10[0],&local_res8);
    uVar18 = FUN_180085790(param_1,&local_88,puVar16,lVar8 + 0x20,lVar8);
    puVar16 = local_88;
  }
  if (plStack_68 != (longlong *)0x0) {
    LOCK();
    *(int *)(plStack_68 + 1) = (int)plStack_68[1] + 1;
    UNLOCK();
  }
  plVar17 = (longlong *)puVar16[6];
  puVar16[6] = plStack_68;
  puVar16[5] = local_70;
  local_48 = plVar17;
  if (plVar17 != (longlong *)0x0) {
    LOCK();
    plVar9 = plVar17 + 1;
    *(int *)plVar9 = (int)*plVar9 + -1;
    UNLOCK();
    if ((int)*plVar9 == 0) {
      uVar18 = (**(code **)*plVar17)(plVar17);
      LOCK();
      piVar14 = (int *)((longlong)plVar17 + 0xc);
      *piVar14 = *piVar14 + -1;
      UNLOCK();
      if (*piVar14 == 0) {
        uVar18 = (**(code **)(*local_48 + 8))();
      }
    }
  }
  local_58 = 0;
  plVar9 = (longlong *)FUN_18001f150(uVar18,0,0);
  local_60 = plVar9;
  pplVar10 = (longlong **)FUN_1800eb600(param_1 + 2,local_res10);
  plVar17 = plVar9;
  if (pplVar10 != &local_60) {
    FUN_18001ee90(pplVar10);
    plVar17 = *pplVar10;
    *pplVar10 = plVar9;
    pplVar10[1] = (longlong *)0x0;
    local_60 = plVar17;
  }
  plVar9 = (longlong *)*plVar17;
  *plVar17 = (longlong)plVar17;
  plVar17[1] = (longlong)plVar17;
  if (plVar9 != plVar17) {
    do {
      plVar4 = (longlong *)*plVar9;
      plVar5 = (longlong *)plVar9[3];
      if (plVar5 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar5 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        plVar17 = local_60;
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar5)(plVar5);
          LOCK();
          piVar14 = (int *)((longlong)plVar5 + 0xc);
          *piVar14 = *piVar14 + -1;
          UNLOCK();
          plVar17 = local_60;
          if (*piVar14 == 0) {
            (**(code **)(*plVar5 + 8))(plVar5);
            plVar17 = local_60;
          }
        }
      }
      operator_delete(plVar9);
      plVar9 = plVar4;
    } while (plVar4 != plVar17);
  }
  operator_delete(plVar17);
  uVar11 = FUN_18009afa0(local_40);
  uVar12 = FUN_1800854d0(param_1 + 4,local_res10);
  FUN_18001d870(uVar12,uVar11);
  if (local_38 != (longlong *)0x0) {
    LOCK();
    plVar17 = local_38 + 1;
    *(int *)plVar17 = (int)*plVar17 + -1;
    UNLOCK();
    if ((int)*plVar17 == 0) {
      (**(code **)*local_38)(local_38);
      LOCK();
      piVar14 = (int *)((longlong)local_38 + 0xc);
      *piVar14 = *piVar14 + -1;
      UNLOCK();
      if (*piVar14 == 0) {
        (**(code **)(*local_38 + 8))(local_38);
      }
    }
  }
  plVar17 = plStack_68;
  if (plStack_68 != (longlong *)0x0) {
    LOCK();
    plVar9 = plStack_68 + 1;
    *(int *)plVar9 = (int)*plVar9 + -1;
    UNLOCK();
    if ((int)*plVar9 == 0) {
      (**(code **)*plStack_68)(plStack_68);
      LOCK();
      piVar14 = (int *)((longlong)plVar17 + 0xc);
      *piVar14 = *piVar14 + -1;
      UNLOCK();
      if (*piVar14 == 0) {
        (**(code **)(*plStack_68 + 8))();
      }
    }
  }
  return 0;
}

