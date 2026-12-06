
ulonglong FUN_18015d7c0(longlong param_1,longlong param_2)

{
  int iVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  
  uVar3 = 0;
  if (param_2 != 0) {
    uVar3 = 0xffffffffffffffff;
    do {
      uVar3 = uVar3 + 1;
    } while (*(char *)(param_2 + uVar3) != '\0');
  }
  uVar2 = FUN_18015e740(param_1,*(undefined8 *)(param_1 + 0x58),uVar3 & 0xffffffff,2);
  if ((((int)uVar2 == 0) && ((int)uVar3 != 0)) &&
     (iVar1 = (**(code **)(param_1 + 0x10))
                        (*(undefined8 *)(param_1 + 0x38),*(undefined8 *)(param_1 + 0x58),param_2,
                         uVar3 & 0xffffffff), uVar2 = uVar2 & 0xffffffff, iVar1 != (int)uVar3)) {
    uVar2 = 0xffffffff;
  }
  return uVar2;
}

