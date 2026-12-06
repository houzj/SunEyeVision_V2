
int FUN_180738c20(longlong param_1,ulonglong param_2,undefined4 param_3)

{
  int iVar1;
  int iVar2;
  undefined8 uVar3;
  ulonglong uVar4;
  ulonglong uVar5;
  longlong lVar6;
  longlong lVar7;
  short sVar8;
  
  sVar8 = 0;
  if ((param_1 == 0) || (*(int *)(param_1 + 0x70) == 0)) {
    return -0x66;
  }
  *(undefined4 *)(param_1 + 0x80) = 0;
  iVar1 = 0;
  if ((*(int *)(param_1 + 0xf8) == 8) && (iVar1 = 0, *(int *)(param_1 + 0xfc) == 0)) {
    do {
      if (*(int *)(param_1 + 0x90) == 0) {
        FUN_180738340(param_1);
        *(undefined4 *)(param_1 + 0x90) = 0x10000;
        *(longlong *)(param_1 + 0x88) = param_1 + 0x100;
      }
      iVar2 = *(int *)(param_1 + 0x94);
      iVar1 = FUN_18073c830(param_1 + 0x78,4);
      *(int *)(param_1 + 0xd4) = *(int *)(param_1 + 0xd4) + (*(int *)(param_1 + 0x94) - iVar2);
    } while (iVar1 == 0);
    if (iVar1 == 1) {
      iVar1 = 0;
    }
  }
  if (((*(int *)(param_1 + 0xd4) != 0) && (iVar1 == 0)) &&
     (iVar2 = FUN_180738340(param_1), iVar2 == -1)) {
    iVar1 = -1;
  }
  if (*(int *)(param_1 + 0xf8) == 8) {
    if (*(int *)(param_1 + 0xfc) != 0) goto code_r0x000180738d3a;
    iVar2 = FUN_18073d190(param_1 + 0x78);
    *(undefined4 *)(param_1 + 0xd0) = 0;
    if (iVar1 == 0) {
      iVar1 = iVar2;
    }
  }
  if (*(int *)(param_1 + 0xfc) == 0) {
    param_3 = *(undefined4 *)(param_1 + 0x10104);
    param_2 = *(ulonglong *)(param_1 + 0x10120);
  }
code_r0x000180738d3a:
  uVar5 = (longlong)*(int *)(param_1 + 0x10140) + *(longlong *)(param_1 + 0x10118);
  if (((0xfffffffe < uVar5) || (0xfffffffe < param_2)) ||
     (0xfffffffe < *(ulonglong *)(param_1 + 0xd8))) {
    iVar2 = 2;
    FUN_180738a40(*(longlong *)(param_1 + 0xe0) + 4,0x2d,2);
    FUN_180738a40(*(longlong *)(param_1 + 0xe0) + 6,iVar2 + 0x2b);
  }
  FUN_180738a40(*(longlong *)(param_1 + 0xe0) + 0x10,param_3,4);
  uVar4 = 0xffffffff;
  if (uVar5 < 0xffffffff) {
    uVar4 = uVar5;
  }
  FUN_180738a40(*(longlong *)(param_1 + 0xe0) + 0x14,uVar4);
  if (*(int *)(param_1 + 0xc0) == 1) {
    FUN_180738a40(*(longlong *)(param_1 + 0xe0) + 0x24,1,2);
  }
  uVar4 = 0xffffffff;
  if (param_2 < 0xffffffff) {
    uVar4 = param_2;
  }
  FUN_180738a40(*(longlong *)(param_1 + 0xe0) + 0x18,uVar4,4);
  if (0xfffffffe < param_2) {
    sVar8 = 8;
  }
  if (0xfffffffe < uVar5) {
    sVar8 = sVar8 + 8;
  }
  if (0xfffffffe < *(ulonglong *)(param_1 + 0xd8)) {
    sVar8 = sVar8 + 8;
  }
  if (sVar8 != 0) {
    iVar2 = (int)sVar8;
    if (*(uint *)(param_1 + 0xf0) < iVar2 + 4U) {
      return -0x67;
    }
    lVar7 = (ulonglong)*(uint *)(param_1 + 0xec) + *(longlong *)(param_1 + 0xe0);
    FUN_180738a40(lVar7,1,2);
    FUN_180738a40(lVar7 + 2,sVar8);
    lVar7 = lVar7 + 4;
    if (0xfffffffe < param_2) {
      lVar6 = 8;
      FUN_180738a40(lVar7,param_2,8);
      lVar7 = lVar7 + lVar6;
    }
    if (0xfffffffe < uVar5) {
      lVar6 = 8;
      FUN_180738a40(lVar7,uVar5,8);
      lVar7 = lVar7 + lVar6;
    }
    if (0xfffffffe < *(ulonglong *)(param_1 + 0xd8)) {
      FUN_180738a40(lVar7,*(ulonglong *)(param_1 + 0xd8),8);
    }
    *(int *)(param_1 + 0xf0) = *(int *)(param_1 + 0xf0) + (-4 - iVar2);
    *(int *)(param_1 + 0xec) = *(int *)(param_1 + 0xec) + iVar2 + 4;
    *(int *)(param_1 + 0xe8) = *(int *)(param_1 + 0xe8) + iVar2 + 4;
    FUN_180738a40(*(longlong *)(param_1 + 0xe0) + 0x1e,*(undefined4 *)(param_1 + 0xe8),2);
  }
  if (iVar1 == 0) {
    iVar1 = FUN_180738070(param_1 + 0x60,*(undefined8 *)(param_1 + 0xe0),
                          *(undefined4 *)(param_1 + 0xec));
  }
  free(*(undefined8 *)(param_1 + 0xe0));
  if (iVar1 == 0) {
    uVar3 = FUN_18073b920(param_1,*(undefined8 *)(param_1 + 0x58));
    iVar1 = func_0x00018073b8f0(param_1,*(undefined8 *)(param_1 + 0x58),
                                *(longlong *)(param_1 + 0xd8) + 0xe,0);
    if (iVar1 == 0) {
      iVar1 = FUN_1807389d0(param_1,*(undefined8 *)(param_1 + 0x58),param_3,4);
    }
    else {
      iVar1 = -1;
    }
    if ((param_2 < 0xffffffff) && (uVar5 < 0xffffffff)) {
      if ((iVar1 == 0) &&
         (iVar1 = FUN_1807389d0(param_1,*(undefined8 *)(param_1 + 0x58),uVar5,4), iVar1 == 0)) {
        iVar1 = FUN_1807389d0(param_1,*(undefined8 *)(param_1 + 0x58),param_2,4);
      }
    }
    else if (*(longlong *)(param_1 + 0x10110) == 0) {
      iVar1 = -0x67;
    }
    else {
      iVar2 = func_0x00018073b8f0(param_1,*(undefined8 *)(param_1 + 0x58),
                                  *(longlong *)(param_1 + 0x10110) + 4,0);
      if (iVar2 == 0) {
        if ((iVar1 == 0) &&
           (iVar1 = FUN_1807389d0(param_1,*(undefined8 *)(param_1 + 0x58),param_2,8), iVar1 == 0)) {
          iVar1 = FUN_1807389d0(param_1,*(undefined8 *)(param_1 + 0x58),uVar5,8);
        }
      }
      else {
        iVar1 = -1;
      }
    }
    iVar2 = func_0x00018073b8f0(param_1,*(undefined8 *)(param_1 + 0x58),uVar3,0);
    if (iVar2 != 0) {
      iVar1 = -1;
    }
  }
  *(longlong *)(param_1 + 0x10158) = *(longlong *)(param_1 + 0x10158) + 1;
  *(undefined4 *)(param_1 + 0x70) = 0;
  return iVar1;
}

