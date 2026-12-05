
int FUN_180737710(longlong param_1)

{
  int iVar1;
  int iVar2;
  uint uVar3;
  int iVar4;
  ulonglong uVar5;
  longlong lVar6;
  ulonglong uVar7;
  longlong lVar8;
  ulonglong uVar9;
  ulonglong uVar10;
  ulonglong uStackX_8;
  int iStackX_10;
  undefined4 uStackX_14;
  int aiStackX_18 [2];
  ulonglong uStackX_20;
  ulonglong auStack_58 [3];
  
  uVar7 = 0;
  iVar4 = 0;
  uVar5 = FUN_180738420(param_1,*(undefined8 *)(param_1 + 0x58));
  iVar1 = 0;
  if (uVar5 == 0) {
    uVar5 = FUN_1807362a0();
    iVar1 = func_0x00018073b8f0(param_1,*(undefined8 *)(param_1 + 0x58),uVar5,0);
    if (iVar1 != 0) {
      iVar4 = -1;
    }
    iVar1 = FUN_180738700(param_1,*(undefined8 *)(param_1 + 0x58),&uStackX_8);
    if (iVar1 != 0) {
      iVar4 = -1;
    }
    iVar1 = FUN_180738950(param_1,*(undefined8 *)(param_1 + 0x58),aiStackX_18);
    if (iVar1 != 0) {
      iVar4 = -1;
    }
    iVar1 = FUN_180738950(param_1,*(undefined8 *)(param_1 + 0x58),&iStackX_10);
    if (iVar1 != 0) {
      iVar4 = -1;
    }
    iVar1 = FUN_180738950(param_1,*(undefined8 *)(param_1 + 0x58),&uStackX_8);
    if (iVar1 == 0) {
      uVar10 = uStackX_8 & 0xffffffff;
    }
    else {
      iVar4 = -1;
      uVar10 = uVar7;
    }
    uStackX_20 = 0;
    iVar1 = FUN_180738950(param_1,*(undefined8 *)(param_1 + 0x58),&uStackX_8);
    if (iVar1 == 0) {
      uVar9 = uStackX_8 & 0xffffffff;
      uStackX_20 = uVar9;
    }
    else {
      iVar4 = -1;
      uVar9 = uVar7;
    }
    if (((uVar9 != uVar10) || (iStackX_10 != 0)) || (aiStackX_18[0] != 0)) {
      iVar4 = -0x67;
    }
    iVar1 = FUN_180738700(param_1,*(undefined8 *)(param_1 + 0x58),&uStackX_8);
    if (iVar1 == 0) {
      uVar10 = uStackX_8 & 0xffffffff;
    }
    else {
      iVar4 = -1;
      uVar10 = uVar7;
    }
    iVar1 = FUN_180738700(param_1,*(undefined8 *)(param_1 + 0x58),&uStackX_8);
    if (iVar1 == 0) {
      uVar7 = uStackX_8 & 0xffffffff;
    }
    else {
      iVar4 = -1;
    }
    iVar2 = FUN_180738950(param_1,*(undefined8 *)(param_1 + 0x58),&uStackX_8);
    iVar1 = (int)uStackX_8;
  }
  else {
    iVar2 = func_0x00018073b8f0(param_1,*(undefined8 *)(param_1 + 0x58),uVar5,0);
    iVar4 = 0;
    if (iVar2 != 0) {
      iVar4 = -1;
    }
    iVar2 = FUN_180738700(param_1,*(undefined8 *)(param_1 + 0x58),&uStackX_8);
    if (iVar2 != 0) {
      iVar4 = -1;
    }
    iVar2 = FUN_1807387d0(param_1,*(undefined8 *)(param_1 + 0x58),&uStackX_8);
    if (iVar2 != 0) {
      iVar4 = -1;
    }
    iVar2 = FUN_180738950(param_1,*(undefined8 *)(param_1 + 0x58),&uStackX_8);
    if (iVar2 != 0) {
      iVar4 = -1;
    }
    iVar2 = FUN_180738950(param_1,*(undefined8 *)(param_1 + 0x58),&uStackX_8);
    if (iVar2 != 0) {
      iVar4 = -1;
    }
    iVar2 = FUN_180738700(param_1,*(undefined8 *)(param_1 + 0x58),aiStackX_18);
    if (iVar2 != 0) {
      iVar4 = -1;
    }
    iVar2 = FUN_180738700(param_1,*(undefined8 *)(param_1 + 0x58),&iStackX_10);
    if (iVar2 != 0) {
      iVar4 = -1;
    }
    iVar2 = FUN_1807387d0(param_1,*(undefined8 *)(param_1 + 0x58),auStack_58);
    if (iVar2 != 0) {
      iVar4 = -1;
    }
    iVar2 = FUN_1807387d0(param_1,*(undefined8 *)(param_1 + 0x58),&uStackX_8);
    if (iVar2 != 0) {
      iVar4 = -1;
    }
    uStackX_20 = uStackX_8;
    if (((uStackX_8 != auStack_58[0]) || (iStackX_10 != 0)) || (aiStackX_18[0] != 0)) {
      iVar4 = -0x67;
    }
    iVar2 = FUN_1807387d0(param_1,*(undefined8 *)(param_1 + 0x58),&uStackX_8);
    if (iVar2 != 0) {
      iVar4 = -1;
    }
    iVar2 = FUN_1807387d0(param_1,*(undefined8 *)(param_1 + 0x58),&iStackX_10);
    uVar7 = CONCAT44(uStackX_14,iStackX_10);
    uVar10 = uStackX_8;
  }
  if (iVar2 != 0) {
    iVar4 = -1;
  }
  if ((uVar5 < uVar7 + uVar10) || (iVar4 != 0)) {
    (**(code **)(param_1 + 0x28))(*(undefined8 *)(param_1 + 0x38),*(undefined8 *)(param_1 + 0x58));
    iVar1 = -1;
  }
  else {
    if (iVar1 != 0) {
      lVar6 = malloc(iVar1 + 1);
      *(longlong *)(param_1 + 0x10160) = lVar6;
      if (lVar6 != 0) {
        uVar3 = (**(code **)(param_1 + 8))
                          (*(undefined8 *)(param_1 + 0x38),*(undefined8 *)(param_1 + 0x58),lVar6,
                           iVar1);
        *(undefined1 *)((ulonglong)uVar3 + *(longlong *)(param_1 + 0x10160)) = 0;
      }
    }
    lVar8 = (uVar5 - uVar7) - uVar10;
    *(longlong *)(param_1 + 0x10150) = lVar8;
    lVar6 = malloc(0xff0);
    uVar7 = uVar7 + lVar8;
    uStackX_8 = uVar7;
    iVar4 = func_0x00018073b8f0(param_1,*(undefined8 *)(param_1 + 0x58),uVar7,0);
    iVar1 = 0;
    if (iVar4 != 0) {
      iVar1 = -1;
    }
    while ((uVar10 != 0 && (uVar7 = uStackX_8, iVar1 == 0))) {
      uVar7 = 0xff0;
      if (uVar10 < 0xff0) {
        uVar7 = uVar10;
      }
      uVar3 = (**(code **)(param_1 + 8))
                        (*(undefined8 *)(param_1 + 0x38),*(undefined8 *)(param_1 + 0x58),lVar6,
                         uVar7 & 0xffffffff);
      if (uVar3 == uVar7) {
        iVar1 = FUN_180738070(param_1 + 0x60,lVar6,uVar7 & 0xffffffff);
      }
      else {
        iVar1 = -1;
      }
      uVar10 = uVar10 - uVar7;
      uVar7 = uStackX_8;
    }
    if (lVar6 != 0) {
      free(lVar6);
    }
    *(longlong *)(param_1 + 0x10148) = lVar8;
    *(ulonglong *)(param_1 + 0x10158) = uStackX_20;
    iVar4 = func_0x00018073b8f0(param_1,*(undefined8 *)(param_1 + 0x58),uVar7,0);
    if (iVar4 != 0) {
      iVar1 = -1;
    }
  }
  return iVar1;
}

