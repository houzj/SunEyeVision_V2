
int FUN_18015d300(longlong param_1)

{
  int iVar1;
  int iVar2;
  uint uVar3;
  int iVar4;
  ulonglong uVar5;
  void *pvVar6;
  ulonglong uVar7;
  longlong lVar8;
  ulonglong uVar9;
  ulonglong uVar10;
  ulonglong local_res8;
  int local_res10;
  undefined4 uStackX_14;
  int local_res18 [2];
  ulonglong local_res20;
  ulonglong local_58 [3];
  
  uVar7 = 0;
  iVar4 = 0;
  uVar5 = FUN_18015e200(param_1,*(undefined8 *)(param_1 + 0x58));
  iVar1 = 0;
  if (uVar5 == 0) {
    uVar5 = FUN_18015e080();
    iVar1 = FUN_180163bf0(param_1,*(undefined8 *)(param_1 + 0x58),uVar5,0);
    if (iVar1 != 0) {
      iVar4 = -1;
    }
    iVar1 = FUN_18015e470(param_1,*(undefined8 *)(param_1 + 0x58),&local_res8);
    if (iVar1 != 0) {
      iVar4 = -1;
    }
    iVar1 = FUN_18015e6c0(param_1,*(undefined8 *)(param_1 + 0x58),local_res18);
    if (iVar1 != 0) {
      iVar4 = -1;
    }
    iVar1 = FUN_18015e6c0(param_1,*(undefined8 *)(param_1 + 0x58),&local_res10);
    if (iVar1 != 0) {
      iVar4 = -1;
    }
    iVar1 = FUN_18015e6c0(param_1,*(undefined8 *)(param_1 + 0x58),&local_res8);
    if (iVar1 == 0) {
      uVar10 = local_res8 & 0xffffffff;
    }
    else {
      iVar4 = -1;
      uVar10 = uVar7;
    }
    local_res20 = 0;
    iVar1 = FUN_18015e6c0(param_1,*(undefined8 *)(param_1 + 0x58),&local_res8);
    if (iVar1 == 0) {
      uVar9 = local_res8 & 0xffffffff;
      local_res20 = uVar9;
    }
    else {
      iVar4 = -1;
      uVar9 = uVar7;
    }
    if (((uVar9 != uVar10) || (local_res10 != 0)) || (local_res18[0] != 0)) {
      iVar4 = -0x67;
    }
    iVar1 = FUN_18015e470(param_1,*(undefined8 *)(param_1 + 0x58),&local_res8);
    if (iVar1 == 0) {
      uVar10 = local_res8 & 0xffffffff;
    }
    else {
      iVar4 = -1;
      uVar10 = uVar7;
    }
    iVar1 = FUN_18015e470(param_1,*(undefined8 *)(param_1 + 0x58),&local_res8);
    if (iVar1 == 0) {
      uVar7 = local_res8 & 0xffffffff;
    }
    else {
      iVar4 = -1;
    }
    iVar2 = FUN_18015e6c0(param_1,*(undefined8 *)(param_1 + 0x58),&local_res8);
    iVar1 = (int)local_res8;
  }
  else {
    iVar2 = FUN_180163bf0(param_1,*(undefined8 *)(param_1 + 0x58),uVar5,0);
    iVar4 = 0;
    if (iVar2 != 0) {
      iVar4 = -1;
    }
    iVar2 = FUN_18015e470(param_1,*(undefined8 *)(param_1 + 0x58),&local_res8);
    if (iVar2 != 0) {
      iVar4 = -1;
    }
    iVar2 = FUN_18015e540(param_1,*(undefined8 *)(param_1 + 0x58),&local_res8);
    if (iVar2 != 0) {
      iVar4 = -1;
    }
    iVar2 = FUN_18015e6c0(param_1,*(undefined8 *)(param_1 + 0x58),&local_res8);
    if (iVar2 != 0) {
      iVar4 = -1;
    }
    iVar2 = FUN_18015e6c0(param_1,*(undefined8 *)(param_1 + 0x58),&local_res8);
    if (iVar2 != 0) {
      iVar4 = -1;
    }
    iVar2 = FUN_18015e470(param_1,*(undefined8 *)(param_1 + 0x58),local_res18);
    if (iVar2 != 0) {
      iVar4 = -1;
    }
    iVar2 = FUN_18015e470(param_1,*(undefined8 *)(param_1 + 0x58),&local_res10);
    if (iVar2 != 0) {
      iVar4 = -1;
    }
    iVar2 = FUN_18015e540(param_1,*(undefined8 *)(param_1 + 0x58),local_58);
    if (iVar2 != 0) {
      iVar4 = -1;
    }
    iVar2 = FUN_18015e540(param_1,*(undefined8 *)(param_1 + 0x58),&local_res8);
    if (iVar2 != 0) {
      iVar4 = -1;
    }
    local_res20 = local_res8;
    if (((local_res8 != local_58[0]) || (local_res10 != 0)) || (local_res18[0] != 0)) {
      iVar4 = -0x67;
    }
    iVar2 = FUN_18015e540(param_1,*(undefined8 *)(param_1 + 0x58),&local_res8);
    if (iVar2 != 0) {
      iVar4 = -1;
    }
    iVar2 = FUN_18015e540(param_1,*(undefined8 *)(param_1 + 0x58),&local_res10);
    uVar7 = CONCAT44(uStackX_14,local_res10);
    uVar10 = local_res8;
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
      pvVar6 = malloc((ulonglong)(iVar1 + 1));
      *(void **)(param_1 + 0x10160) = pvVar6;
      if (pvVar6 != (void *)0x0) {
        uVar3 = (**(code **)(param_1 + 8))
                          (*(undefined8 *)(param_1 + 0x38),*(undefined8 *)(param_1 + 0x58),pvVar6,
                           iVar1);
        *(undefined1 *)((ulonglong)uVar3 + *(longlong *)(param_1 + 0x10160)) = 0;
      }
    }
    lVar8 = (uVar5 - uVar7) - uVar10;
    *(longlong *)(param_1 + 0x10150) = lVar8;
    pvVar6 = malloc(0xff0);
    uVar7 = uVar7 + lVar8;
    local_res8 = uVar7;
    iVar4 = FUN_180163bf0(param_1,*(undefined8 *)(param_1 + 0x58),uVar7,0);
    iVar1 = 0;
    if (iVar4 != 0) {
      iVar1 = -1;
    }
    while ((uVar10 != 0 && (uVar7 = local_res8, iVar1 == 0))) {
      uVar7 = 0xff0;
      if (uVar10 < 0xff0) {
        uVar7 = uVar10;
      }
      uVar3 = (**(code **)(param_1 + 8))
                        (*(undefined8 *)(param_1 + 0x38),*(undefined8 *)(param_1 + 0x58),pvVar6,
                         uVar7 & 0xffffffff);
      if (uVar3 == uVar7) {
        iVar1 = FUN_18015dc60(param_1 + 0x60,pvVar6,uVar7 & 0xffffffff);
      }
      else {
        iVar1 = -1;
      }
      uVar10 = uVar10 - uVar7;
      uVar7 = local_res8;
    }
    if (pvVar6 != (void *)0x0) {
      free(pvVar6);
    }
    *(longlong *)(param_1 + 0x10148) = lVar8;
    *(ulonglong *)(param_1 + 0x10158) = local_res20;
    iVar4 = FUN_180163bf0(param_1,*(undefined8 *)(param_1 + 0x58),uVar7,0);
    if (iVar4 != 0) {
      iVar1 = -1;
    }
  }
  return iVar1;
}

