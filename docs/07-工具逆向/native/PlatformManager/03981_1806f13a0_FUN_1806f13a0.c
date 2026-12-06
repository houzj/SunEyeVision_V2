
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806f13a0(longlong param_1,longlong *param_2)

{
  char cVar1;
  int iVar2;
  int iVar3;
  longlong *plVar4;
  longlong lVar5;
  longlong *plVar6;
  undefined8 uVar7;
  uint uVar8;
  int iVar9;
  undefined1 auStack_98 [32];
  undefined1 *puStack_78;
  undefined8 uStack_68;
  undefined1 uStack_60;
  undefined7 uStack_5f;
  undefined8 uStack_50;
  ulonglong uStack_48;
  ulonglong uStack_40;
  
  uStack_68 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  plVar4 = (longlong *)(**(code **)(*param_2 + 0xa8))(param_2);
  iVar9 = 0;
  if (*(int *)(param_1 + 0x40) == 3) {
    iVar2 = (**(code **)(*plVar4 + 0x28))(plVar4);
  }
  else {
    cVar1 = (**(code **)(*plVar4 + 0x20))(plVar4,param_2,param_1);
    iVar2 = 0;
    if (cVar1 != '\0') {
      iVar2 = 1;
    }
  }
  switch(*(undefined4 *)(param_1 + 0x3c)) {
  case 1:
  case 6:
  case 0x10:
    break;
  case 2:
  case 7:
  case 0xf:
    break;
  case 3:
    if (*(int *)(param_1 + 0x40) == 3) {
      if (0 < iVar2) {
        do {
          uVar7 = (**(code **)(*plVar4 + 0x150))(plVar4,param_2,param_1,iVar9);
          func_0x0001806f88f0(uVar7);
          iVar9 = iVar9 + 1;
        } while (iVar9 < iVar2);
      }
    }
    else {
      uVar7 = (**(code **)(*plVar4 + 0x88))(plVar4,param_2,param_1);
      func_0x0001806f88f0(uVar7);
    }
    break;
  case 4:
    if (*(int *)(param_1 + 0x40) == 3) {
      if (0 < iVar2) {
        do {
          uVar7 = (**(code **)(*plVar4 + 0x160))(plVar4,param_2,param_1,iVar9);
          func_0x0001806f88f0(uVar7);
          iVar9 = iVar9 + 1;
        } while (iVar9 < iVar2);
      }
    }
    else {
      uVar7 = (**(code **)(*plVar4 + 0x98))(plVar4,param_2,param_1);
      func_0x0001806f88f0(uVar7);
    }
    break;
  case 5:
    if (*(int *)(param_1 + 0x40) == 3) {
      if (0 < iVar2) {
        do {
          uVar8 = (**(code **)(*plVar4 + 0x148))(plVar4,param_2,param_1,iVar9);
          if ((-1 < (int)uVar8) && (0x7f < uVar8)) {
            func_0x0001806f88b0(uVar8);
          }
          iVar9 = iVar9 + 1;
        } while (iVar9 < iVar2);
      }
      break;
    }
    uVar8 = (**(code **)(*plVar4 + 0x80))(plVar4,param_2,param_1);
    if (((int)uVar8 < 0) || (uVar8 < 0x80)) break;
    goto code_r0x0001806f14bd;
  case 8:
    break;
  case 9:
  case 0xc:
    if (0 < iVar2) {
      do {
        uStack_48 = 0xf;
        uStack_50 = 0;
        uStack_60 = 0;
        if (*(int *)(param_1 + 0x40) == 3) {
          puStack_78 = &uStack_60;
          lVar5 = (**(code **)(*plVar4 + 0x1a0))(plVar4,param_2,param_1,iVar9);
        }
        else {
          lVar5 = (**(code **)(*plVar4 + 0xd8))(plVar4,param_2,param_1,&uStack_60);
        }
        if (0x7f < (uint)*(ulonglong *)(lVar5 + 0x10)) {
          func_0x0001806f88b0(*(ulonglong *)(lVar5 + 0x10) & 0xffffffff);
        }
        if (0xf < uStack_48) {
          func_0x000180745cac(CONCAT71(uStack_5f,uStack_60));
        }
        iVar9 = iVar9 + 1;
      } while (iVar9 < iVar2);
    }
    break;
  case 10:
    if (*(int *)(param_1 + 0x40) == 3) {
      if (0 < iVar2) {
        do {
          plVar6 = (longlong *)(**(code **)(*plVar4 + 0x198))(plVar4,param_2,param_1,iVar9);
          (**(code **)(*plVar6 + 0x58))(plVar6);
          iVar9 = iVar9 + 1;
        } while (iVar9 < iVar2);
      }
    }
    else {
      plVar4 = (longlong *)(**(code **)(*plVar4 + 0xd0))(plVar4,param_2,param_1,0);
      (**(code **)(*plVar4 + 0x58))(plVar4);
    }
    break;
  case 0xb:
    if (*(int *)(param_1 + 0x40) == 3) {
      if (0 < iVar2) {
        do {
          uVar7 = (**(code **)(*plVar4 + 0x198))(plVar4,param_2,param_1,iVar9);
          FUN_1806f19f0(uVar7);
          iVar9 = iVar9 + 1;
        } while (iVar9 < iVar2);
      }
    }
    else {
      uVar7 = (**(code **)(*plVar4 + 0xd0))(plVar4,param_2,param_1,0);
      FUN_1806f19f0(uVar7);
    }
    break;
  case 0xd:
    if (*(int *)(param_1 + 0x40) == 3) {
      if (0 < iVar2) {
        do {
          uVar8 = (**(code **)(*plVar4 + 0x158))(plVar4,param_2,param_1,iVar9);
          if (0x7f < uVar8) {
            func_0x0001806f88b0(uVar8);
          }
          iVar9 = iVar9 + 1;
        } while (iVar9 < iVar2);
      }
      break;
    }
    uVar8 = (**(code **)(*plVar4 + 0x90))(plVar4,param_2,param_1);
    goto joined_r0x0001806f159e;
  case 0xe:
    if (*(int *)(param_1 + 0x40) == 3) {
      if (0 < iVar2) {
        do {
          lVar5 = (**(code **)(*plVar4 + 0x188))(plVar4,param_2,param_1,iVar9);
          if ((-1 < (int)*(uint *)(lVar5 + 0x10)) && (0x7f < *(uint *)(lVar5 + 0x10))) {
            func_0x0001806f88b0();
          }
          iVar9 = iVar9 + 1;
        } while (iVar9 < iVar2);
      }
      break;
    }
    lVar5 = (**(code **)(*plVar4 + 0xc0))(plVar4,param_2,param_1);
    uVar8 = *(uint *)(lVar5 + 0x10);
    if ((int)uVar8 < 0) break;
    goto joined_r0x0001806f159e;
  case 0x11:
    if (*(int *)(param_1 + 0x40) == 3) {
      if (0 < iVar2) {
        do {
          iVar3 = (**(code **)(*plVar4 + 0x148))(plVar4,param_2,param_1,iVar9);
          if (0x7f < (uint)(iVar3 >> 0x1f ^ iVar3 * 2)) {
            func_0x0001806f88b0();
          }
          iVar9 = iVar9 + 1;
        } while (iVar9 < iVar2);
      }
      break;
    }
    iVar9 = (**(code **)(*plVar4 + 0x80))(plVar4,param_2,param_1);
    uVar8 = iVar9 >> 0x1f ^ iVar9 * 2;
joined_r0x0001806f159e:
    if (0x7f < uVar8) {
code_r0x0001806f14bd:
      func_0x0001806f88b0(uVar8);
    }
    break;
  case 0x12:
    if (*(int *)(param_1 + 0x40) == 3) {
      if (0 < iVar2) {
        do {
          lVar5 = (**(code **)(*plVar4 + 0x150))(plVar4,param_2,param_1,iVar9);
          func_0x0001806f88f0(lVar5 >> 0x3f ^ lVar5 * 2);
          iVar9 = iVar9 + 1;
        } while (iVar9 < iVar2);
      }
    }
    else {
      lVar5 = (**(code **)(*plVar4 + 0x88))(plVar4,param_2,param_1);
      func_0x0001806f88f0(lVar5 >> 0x3f ^ lVar5 * 2);
    }
  }
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_98);
  return;
}

