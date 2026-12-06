
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_18019fb30(longlong param_1,longlong *param_2)

{
  char cVar1;
  int iVar2;
  int iVar3;
  int iVar4;
  int iVar5;
  longlong *plVar6;
  longlong lVar7;
  longlong *plVar8;
  undefined8 uVar9;
  uint uVar10;
  int iVar11;
  int iVar12;
  undefined1 auStack_98 [32];
  undefined1 *local_78;
  undefined8 local_68;
  undefined1 local_60;
  undefined7 uStack_5f;
  undefined8 local_50;
  ulonglong local_48;
  ulonglong local_40;
  
  local_68 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  plVar6 = (longlong *)(**(code **)(*param_2 + 0xa8))(param_2);
  iVar11 = 0;
  iVar12 = 1;
  if (*(int *)(param_1 + 0x40) == 3) {
    iVar2 = (**(code **)(*plVar6 + 0x28))(plVar6);
  }
  else {
    cVar1 = (**(code **)(*plVar6 + 0x20))(plVar6,param_2,param_1);
    iVar2 = 0;
    if (cVar1 != '\0') {
      iVar2 = iVar12;
    }
  }
  iVar4 = 0;
  iVar5 = iVar11;
  switch(*(undefined4 *)(param_1 + 0x3c)) {
  case 1:
  case 6:
  case 0x10:
    iVar5 = iVar2 * 8;
    break;
  case 2:
  case 7:
  case 0xf:
    iVar5 = iVar2 * 4;
    break;
  case 3:
    if (*(int *)(param_1 + 0x40) == 3) {
      iVar12 = iVar11;
      iVar5 = iVar4;
      if (0 < iVar2) {
        do {
          uVar9 = (**(code **)(*plVar6 + 0x150))(plVar6,param_2,param_1,iVar11);
          iVar5 = FUN_1801a6fd0(uVar9);
          iVar5 = iVar12 + iVar5;
          iVar11 = iVar11 + 1;
          iVar12 = iVar5;
        } while (iVar11 < iVar2);
      }
    }
    else {
      uVar9 = (**(code **)(*plVar6 + 0x88))(plVar6,param_2,param_1);
      iVar5 = FUN_1801a6fd0(uVar9);
    }
    break;
  case 4:
    if (*(int *)(param_1 + 0x40) == 3) {
      iVar12 = iVar11;
      iVar5 = iVar4;
      if (0 < iVar2) {
        do {
          uVar9 = (**(code **)(*plVar6 + 0x160))(plVar6,param_2,param_1,iVar11);
          iVar5 = FUN_1801a6fd0(uVar9);
          iVar12 = iVar12 + iVar5;
          iVar11 = iVar11 + 1;
          iVar5 = iVar12;
        } while (iVar11 < iVar2);
      }
    }
    else {
      uVar9 = (**(code **)(*plVar6 + 0x98))(plVar6,param_2,param_1);
      iVar5 = FUN_1801a6fd0(uVar9);
    }
    break;
  case 5:
    if (*(int *)(param_1 + 0x40) == 3) {
      if (iVar2 < 1) {
        return 0;
      }
      do {
        uVar10 = (**(code **)(*plVar6 + 0x148))(plVar6,param_2,param_1,iVar11);
        if ((int)uVar10 < 0) {
          iVar4 = 10;
        }
        else {
          iVar4 = iVar12;
          if (0x7f < uVar10) {
            iVar4 = FUN_1801a6f90(uVar10);
          }
        }
        iVar5 = iVar5 + iVar4;
        iVar11 = iVar11 + 1;
      } while (iVar11 < iVar2);
      return iVar5;
    }
    uVar10 = (**(code **)(*plVar6 + 0x80))(plVar6,param_2,param_1);
    goto joined_r0x00018019ffc9;
  case 8:
    iVar5 = iVar2;
    break;
  case 9:
  case 0xc:
    iVar12 = iVar11;
    iVar5 = iVar4;
    if (0 < iVar2) {
      do {
        local_48 = 0xf;
        local_50 = 0;
        local_60 = 0;
        if (*(int *)(param_1 + 0x40) == 3) {
          local_78 = &local_60;
          lVar7 = (**(code **)(*plVar6 + 0x1a0))(plVar6,param_2,param_1,iVar12);
        }
        else {
          lVar7 = (**(code **)(*plVar6 + 0xd8))(plVar6,param_2,param_1,&local_60);
        }
        if ((uint)*(ulonglong *)(lVar7 + 0x10) < 0x80) {
          iVar5 = 1;
        }
        else {
          iVar5 = FUN_1801a6f90(*(ulonglong *)(lVar7 + 0x10) & 0xffffffff);
        }
        iVar11 = iVar11 + iVar5 + (int)*(undefined8 *)(lVar7 + 0x10);
        if (0xf < local_48) {
          operator_delete((void *)CONCAT71(uStack_5f,local_60));
        }
        iVar12 = iVar12 + 1;
        iVar5 = iVar11;
      } while (iVar12 < iVar2);
    }
    break;
  case 10:
    if (*(int *)(param_1 + 0x40) == 3) {
      iVar12 = iVar11;
      iVar5 = iVar4;
      if (0 < iVar2) {
        do {
          plVar8 = (longlong *)(**(code **)(*plVar6 + 0x198))(plVar6,param_2,param_1,iVar11);
          iVar5 = (**(code **)(*plVar8 + 0x58))(plVar8);
          iVar12 = iVar12 + iVar5;
          iVar11 = iVar11 + 1;
          iVar5 = iVar12;
        } while (iVar11 < iVar2);
      }
    }
    else {
      plVar6 = (longlong *)(**(code **)(*plVar6 + 0xd0))(plVar6,param_2,param_1,0);
      iVar5 = (**(code **)(*plVar6 + 0x58))(plVar6);
    }
    break;
  case 0xb:
    if (*(int *)(param_1 + 0x40) == 3) {
      iVar12 = iVar11;
      iVar5 = iVar4;
      if (0 < iVar2) {
        do {
          uVar9 = (**(code **)(*plVar6 + 0x198))(plVar6,param_2,param_1,iVar11);
          iVar5 = FUN_1801a0180(uVar9);
          iVar12 = iVar12 + iVar5;
          iVar11 = iVar11 + 1;
          iVar5 = iVar12;
        } while (iVar11 < iVar2);
      }
    }
    else {
      uVar9 = (**(code **)(*plVar6 + 0xd0))(plVar6,param_2,param_1,0);
      iVar5 = FUN_1801a0180(uVar9);
    }
    break;
  case 0xd:
    if (*(int *)(param_1 + 0x40) == 3) {
      if (iVar2 < 1) {
        return 0;
      }
      do {
        uVar10 = (**(code **)(*plVar6 + 0x158))(plVar6,param_2,param_1,iVar11);
        iVar4 = iVar12;
        if (0x7f < uVar10) {
          iVar4 = FUN_1801a6f90(uVar10);
        }
        iVar5 = iVar5 + iVar4;
        iVar11 = iVar11 + 1;
      } while (iVar11 < iVar2);
      return iVar5;
    }
    uVar10 = (**(code **)(*plVar6 + 0x90))(plVar6,param_2,param_1);
    if (uVar10 < 0x80) {
      return 1;
    }
    goto LAB_18019fc4d;
  case 0xe:
    if (*(int *)(param_1 + 0x40) == 3) {
      if (iVar2 < 1) {
        return 0;
      }
      do {
        lVar7 = (**(code **)(*plVar6 + 0x188))(plVar6,param_2,param_1,iVar11);
        if ((int)*(uint *)(lVar7 + 0x10) < 0) {
          iVar4 = 10;
        }
        else {
          iVar4 = iVar12;
          if (0x7f < *(uint *)(lVar7 + 0x10)) {
            iVar4 = FUN_1801a6f90();
          }
        }
        iVar5 = iVar5 + iVar4;
        iVar11 = iVar11 + 1;
      } while (iVar11 < iVar2);
      return iVar5;
    }
    lVar7 = (**(code **)(*plVar6 + 0xc0))(plVar6,param_2,param_1);
    uVar10 = *(uint *)(lVar7 + 0x10);
joined_r0x00018019ffc9:
    if ((int)uVar10 < 0) {
      iVar5 = 10;
    }
    else {
joined_r0x00018019fd2e:
      if (uVar10 < 0x80) {
        iVar5 = 1;
      }
      else {
LAB_18019fc4d:
        iVar5 = FUN_1801a6f90(uVar10);
      }
    }
    break;
  case 0x11:
    if (*(int *)(param_1 + 0x40) == 3) {
      if (iVar2 < 1) {
        return 0;
      }
      do {
        iVar3 = (**(code **)(*plVar6 + 0x148))(plVar6,param_2,param_1,iVar11);
        iVar4 = iVar12;
        if (0x7f < (uint)(iVar3 >> 0x1f ^ iVar3 * 2)) {
          iVar4 = FUN_1801a6f90();
        }
        iVar5 = iVar5 + iVar4;
        iVar11 = iVar11 + 1;
      } while (iVar11 < iVar2);
      return iVar5;
    }
    iVar11 = (**(code **)(*plVar6 + 0x80))(plVar6,param_2,param_1);
    uVar10 = iVar11 >> 0x1f ^ iVar11 * 2;
    goto joined_r0x00018019fd2e;
  case 0x12:
    if (*(int *)(param_1 + 0x40) == 3) {
      iVar12 = iVar11;
      iVar5 = iVar4;
      if (0 < iVar2) {
        do {
          lVar7 = (**(code **)(*plVar6 + 0x150))(plVar6,param_2,param_1,iVar11);
          iVar5 = FUN_1801a6fd0(lVar7 >> 0x3f ^ lVar7 * 2);
          iVar12 = iVar12 + iVar5;
          iVar11 = iVar11 + 1;
          iVar5 = iVar12;
        } while (iVar11 < iVar2);
      }
    }
    else {
      lVar7 = (**(code **)(*plVar6 + 0x88))(plVar6,param_2,param_1);
      iVar5 = FUN_1801a6fd0(lVar7 >> 0x3f ^ lVar7 * 2);
    }
  }
  return iVar5;
}

