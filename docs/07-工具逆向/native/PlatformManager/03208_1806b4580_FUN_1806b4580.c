
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806b4580(undefined8 param_1,undefined8 *param_2,undefined8 *param_3)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  char cVar4;
  uint uVar5;
  undefined4 uVar6;
  undefined8 uVar7;
  undefined1 *puVar8;
  undefined1 *puVar9;
  ulonglong uVar10;
  undefined1 auStack_e8 [32];
  undefined4 uStack_c8;
  undefined1 *puStack_c0;
  undefined1 *puStack_b8;
  undefined4 uStack_b0;
  undefined4 uStack_a8;
  undefined4 uStack_a4;
  undefined8 *puStack_a0;
  undefined8 *puStack_98;
  undefined8 uStack_90;
  undefined1 uStack_88;
  undefined7 uStack_87;
  ulonglong uStack_78;
  ulonglong uStack_70;
  undefined1 uStack_68;
  undefined7 uStack_67;
  ulonglong uStack_58;
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  uStack_90 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_e8;
  uStack_a8 = 2;
  puStack_a0 = param_2;
  puStack_98 = param_3;
  (**(code **)(*(longlong *)*param_2 + 0x78))((longlong *)*param_2,&uStack_68,&uStack_a8);
  uStack_a4 = 2;
  (**(code **)(*(longlong *)*param_3 + 0x78))((longlong *)*param_3,&uStack_88,&uStack_a4);
  puVar9 = &uStack_88;
  if (0xf < uStack_70) {
    puVar9 = (undefined1 *)CONCAT71(uStack_87,uStack_88);
  }
  puVar8 = &uStack_68;
  if (0xf < uStack_50) {
    puVar8 = (undefined1 *)CONCAT71(uStack_67,uStack_68);
  }
  uVar10 = uStack_78;
  if (uStack_58 < uStack_78) {
    uVar10 = uStack_58;
  }
  if (uVar10 == 0) {
    uVar5 = 0;
  }
  else {
    uVar5 = func_0x00018074660a(puVar8,puVar9);
  }
  if (uVar5 == 0) {
    if (uStack_58 < uStack_78) {
      uVar5 = 0xffffffff;
    }
    else {
      uVar5 = (uint)(uStack_58 != uStack_78);
    }
  }
  if (uVar5 == 0) {
    plVar3 = (longlong *)*param_3;
    uVar7 = *param_2;
    uVar6 = (**(code **)(*plVar3 + 0x58))(plVar3);
    uVar6 = FUN_1806b6d80(uVar7,uVar6,plVar3);
    cVar4 = FUN_18057a5b0(2);
    if (cVar4 != '\0') {
      puVar9 = &uStack_88;
      if (0xf < uStack_70) {
        puVar9 = (undefined1 *)CONCAT71(uStack_87,uStack_88);
      }
      puVar8 = &uStack_68;
      if (0xf < uStack_50) {
        puVar8 = (undefined1 *)CONCAT71(uStack_67,uStack_68);
      }
      uVar7 = FUN_18057a310();
      uStack_c8 = 0x3c1;
      puStack_c0 = puVar8;
      puStack_b8 = puVar9;
      uStack_b0 = uVar6;
      FUN_18057a4b0(uVar7,2,&UNK_1807ed4c8,&UNK_1807ed528);
    }
    if (0xf < uStack_70) {
      __3_YAXPEAX_Z(CONCAT71(uStack_87,uStack_88));
    }
    uStack_70 = 0xf;
    uStack_78 = 0;
    uStack_88 = 0;
    if (0xf < uStack_50) {
      __3_YAXPEAX_Z(CONCAT71(uStack_67,uStack_68));
    }
    uStack_50 = 0xf;
    uStack_58 = 0;
    uStack_68 = 0;
    plVar3 = (longlong *)param_2[1];
    if (plVar3 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar3 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar3)(plVar3);
        LOCK();
        piVar2 = (int *)((longlong)plVar3 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar3 + 8))(plVar3);
        }
      }
    }
    plVar3 = (longlong *)param_3[1];
    if (plVar3 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar3 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar3)(plVar3);
        LOCK();
        piVar2 = (int *)((longlong)plVar3 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar3 + 8))(plVar3);
        }
      }
    }
  }
  else {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      puVar9 = &uStack_88;
      if (0xf < uStack_70) {
        puVar9 = (undefined1 *)CONCAT71(uStack_87,uStack_88);
      }
      puVar8 = &uStack_68;
      if (0xf < uStack_50) {
        puVar8 = (undefined1 *)CONCAT71(uStack_67,uStack_68);
      }
      uVar7 = FUN_18057a310();
      uStack_c8 = 0x3bd;
      puStack_c0 = puVar8;
      puStack_b8 = puVar9;
      FUN_18057a4b0(uVar7,4,&UNK_1807ed500,&UNK_1807ed528);
    }
    if (0xf < uStack_70) {
      __3_YAXPEAX_Z(CONCAT71(uStack_87,uStack_88));
    }
    uStack_70 = 0xf;
    uStack_78 = 0;
    uStack_88 = 0;
    if (0xf < uStack_50) {
      __3_YAXPEAX_Z(CONCAT71(uStack_67,uStack_68));
    }
    uStack_50 = 0xf;
    uStack_58 = 0;
    uStack_68 = 0;
    plVar3 = (longlong *)param_2[1];
    if (plVar3 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar3 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar3)(plVar3);
        LOCK();
        piVar2 = (int *)((longlong)plVar3 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar3 + 8))(plVar3);
        }
      }
    }
    plVar3 = (longlong *)param_3[1];
    if (plVar3 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar3 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar3)(plVar3);
        LOCK();
        piVar2 = (int *)((longlong)plVar3 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar3 + 8))(plVar3);
        }
      }
    }
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_e8);
  return;
}

