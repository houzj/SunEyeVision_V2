
int FUN_180153610(undefined8 param_1,undefined8 param_2,int param_3,undefined8 param_4,
                 undefined8 param_5,longlong param_6,int param_7,undefined4 param_8,
                 undefined4 param_9)

{
  undefined4 uVar1;
  int iVar2;
  uint uVar3;
  int iVar4;
  int iVar5;
  int iVar6;
  uint uVar7;
  int iVar8;
  int iVar9;
  
  iVar2 = 0;
  if ((((param_3 != 1) || (param_6 == 0)) || (param_7 == 0)) ||
     (iVar2 = FUN_1801533f4(param_2,param_6,&param_7,param_8), iVar2 == 0)) {
    uVar1 = param_9;
    uVar7 = param_7 >> 0x1f & 0x1ffff;
    uVar3 = param_7 + uVar7;
    iVar4 = (uVar3 & 0x1ffff) - uVar7;
    iVar6 = (int)uVar3 >> 0x11;
    if (iVar4 == 0) {
      iVar8 = 1;
      if (1 < iVar6) {
        iVar8 = iVar6;
      }
    }
    else {
      iVar8 = iVar6 + 1;
    }
    if (param_7 == 0x20000) {
      iVar4 = 0x20000;
    }
    iVar9 = 0;
    iVar6 = 0;
    if (0 < iVar8) {
      do {
        iVar2 = 0x20000;
        if (iVar6 == iVar8 + -1) {
          iVar2 = iVar4;
        }
        iVar5 = FUN_180153588(param_1,param_4,param_5,iVar9 + param_6,iVar2,iVar8,iVar6,uVar1);
        if (iVar5 != 0) {
          return iVar5;
        }
        iVar6 = iVar6 + 1;
        iVar9 = iVar9 + iVar2;
        iVar2 = 0;
      } while (iVar6 < iVar8);
    }
  }
  return iVar2;
}

