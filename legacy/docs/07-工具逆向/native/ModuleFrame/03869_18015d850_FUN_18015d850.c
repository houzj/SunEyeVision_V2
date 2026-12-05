
ulonglong FUN_18015d850(longlong param_1,longlong param_2,int param_3,undefined8 param_4)

{
  ulonglong uVar1;
  int iVar2;
  ulonglong uVar3;
  undefined4 uVar4;
  undefined8 uVar5;
  
  uVar3 = 0xffffffffffffffff;
  do {
    uVar3 = uVar3 + 1;
  } while (*(char *)(uVar3 + param_2) != '\0');
  uVar1 = FUN_18015e740(param_1,*(undefined8 *)(param_1 + 0x58),0x4034b50,4);
  if ((int)uVar1 == 0) {
    uVar4 = 0x2d;
    if (*(int *)(param_1 + 0x1010c) == 0) {
      uVar4 = 0x14;
    }
    uVar1 = FUN_18015e740(param_1,*(undefined8 *)(param_1 + 0x58),uVar4,2);
    if (((((int)uVar1 == 0) &&
         (uVar1 = FUN_18015e740(param_1,*(undefined8 *)(param_1 + 0x58),
                                *(undefined4 *)(param_1 + 0xf4),2), (int)uVar1 == 0)) &&
        (uVar1 = FUN_18015e740(param_1,*(undefined8 *)(param_1 + 0x58),
                               *(undefined4 *)(param_1 + 0xf8),2), (int)uVar1 == 0)) &&
       ((uVar1 = FUN_18015e740(param_1,*(undefined8 *)(param_1 + 0x58),
                               *(undefined4 *)(param_1 + 0x10100),4), (int)uVar1 == 0 &&
        (uVar1 = FUN_18015e740(param_1,*(undefined8 *)(param_1 + 0x58),0,4), (int)uVar1 == 0)))) {
      if (*(int *)(param_1 + 0x1010c) == 0) {
        uVar5 = 0;
      }
      else {
        uVar5 = 0xffffffff;
      }
      uVar1 = FUN_18015e740(param_1,*(undefined8 *)(param_1 + 0x58),uVar5,4);
      if ((int)uVar1 == 0) {
        if (*(int *)(param_1 + 0x1010c) == 0) {
          uVar5 = 0;
        }
        else {
          uVar5 = 0xffffffff;
        }
        uVar1 = FUN_18015e740(param_1,*(undefined8 *)(param_1 + 0x58),uVar5,4);
        if ((int)uVar1 == 0) {
          uVar1 = FUN_18015e740(param_1,*(undefined8 *)(param_1 + 0x58),uVar3 & 0xffffffff,2);
        }
      }
    }
  }
  iVar2 = param_3;
  if (*(int *)(param_1 + 0x1010c) != 0) {
    iVar2 = param_3 + 0x14;
  }
  if ((int)uVar1 == 0) {
    uVar1 = FUN_18015e740(param_1,*(undefined8 *)(param_1 + 0x58),iVar2,2);
    if ((int)uVar1 == 0) {
      if ((((int)uVar3 == 0) ||
          (iVar2 = (**(code **)(param_1 + 0x10))
                             (*(undefined8 *)(param_1 + 0x38),*(undefined8 *)(param_1 + 0x58),
                              param_2,uVar3 & 0xffffffff), iVar2 == (int)uVar3)) &&
         ((param_3 == 0 ||
          (iVar2 = (**(code **)(param_1 + 0x10))
                             (*(undefined8 *)(param_1 + 0x38),*(undefined8 *)(param_1 + 0x58),
                              param_4,param_3), iVar2 == param_3)))) {
        uVar1 = uVar1 & 0xffffffff;
        if (*(int *)(param_1 + 0x1010c) != 0) {
          uVar5 = FUN_180163c20(param_1,*(undefined8 *)(param_1 + 0x58));
          *(undefined8 *)(param_1 + 0x10110) = uVar5;
          FUN_18015e740(param_1,*(undefined8 *)(param_1 + 0x58),1);
          FUN_18015e740(param_1,*(undefined8 *)(param_1 + 0x58),0x10);
          FUN_18015e740(param_1,*(undefined8 *)(param_1 + 0x58),0,8);
          uVar1 = FUN_18015e740(param_1,*(undefined8 *)(param_1 + 0x58),0,8);
        }
      }
      else {
        uVar1 = 0xffffffff;
      }
    }
  }
  return uVar1;
}

