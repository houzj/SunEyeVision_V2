
int FUN_1806aab30(longlong param_1,longlong param_2,ulonglong param_3)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  ulonglong uVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  
  if (param_3 < *(ulonglong *)(param_1 + 0x38)) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18057a310();
      FUN_18057a4b0(uVar3,4,&UNK_1807ec3d0,&UNK_1807ec268,0x11c,param_3,
                    *(undefined8 *)(param_1 + 0x38));
    }
    return -0x1fffffee;
  }
  if (param_2 != 0) {
    cVar1 = FUN_18057a5b0(2);
    if (cVar1 != '\0') {
      uVar3 = FUN_18057a310();
      FUN_18057a4b0(uVar3,2,&UNK_1807ec390,&UNK_1807ec268,0x127,*(undefined8 *)(param_1 + 0x38));
    }
    uVar5 = *(ulonglong *)(param_1 + 0x30);
    uVar4 = *(ulonglong *)(param_1 + 0x38) / uVar5;
    uVar6 = 0;
    uVar7 = uVar6;
    if (uVar4 != 0) {
      do {
        iVar2 = FUN_1806aa990(param_1,uVar7 + param_2,uVar5);
        if (iVar2 != 0) {
          cVar1 = FUN_18057a5b0(4);
          if (cVar1 == '\0') {
            return iVar2;
          }
          uVar3 = FUN_18057a310();
          FUN_18057a4b0(uVar3,4,&UNK_1807ec3b0,&UNK_1807ec268,0x132);
          return iVar2;
        }
        uVar5 = *(ulonglong *)(param_1 + 0x30);
        uVar6 = uVar6 + 1;
        uVar7 = uVar6 * uVar5;
      } while (uVar6 < uVar4);
    }
    if ((*(ulonglong *)(param_1 + 0x38) == uVar7) ||
       (iVar2 = FUN_1806aa990(param_1,uVar7 + param_2), iVar2 == 0)) {
      cVar1 = FUN_18057a5b0(2);
      if (cVar1 != '\0') {
        uVar3 = FUN_18057a310();
        FUN_18057a4b0(uVar3,2,&UNK_1807ec378,&UNK_1807ec268,0x142);
      }
      iVar2 = 0;
    }
    else {
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        uVar3 = FUN_18057a310();
        FUN_18057a4b0(uVar3,4,&UNK_1807ec358,&UNK_1807ec268,0x13e);
      }
    }
    return iVar2;
  }
  cVar1 = FUN_18057a5b0(4);
  if (cVar1 != '\0') {
    uVar3 = FUN_18057a310();
    FUN_18057a4b0(uVar3,4,&UNK_1807ec400,&UNK_1807ec268,0x122);
  }
  return -0x1fffffff;
}

