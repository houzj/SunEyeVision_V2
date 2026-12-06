
undefined8 FUN_1806a1bf0(longlong *param_1,int *param_2)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  undefined4 uVar4;
  int *piVar5;
  undefined4 uVar6;
  
  uVar4 = 0;
  piVar5 = param_2;
  iVar2 = (**(code **)(*param_1 + 0x18))(param_1,1,2,2,0,param_2);
  uVar6 = (undefined4)((ulonglong)piVar5 >> 0x20);
  if (iVar2 != 0) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18057a310();
      FUN_18057a4b0(uVar3,4,&UNK_1807eb1e8,&UNK_1807eb218,CONCAT44(uVar4,0x1c6),
                    CONCAT44(uVar6,iVar2));
    }
    *param_2 = -0x1ffff900;
    return 0;
  }
  if (*param_2 != 0) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18057a310();
      FUN_18057a4b0(uVar3,4,&UNK_1807eb260,&UNK_1807eb218,CONCAT44(uVar4,0x1cd),
                    CONCAT44(uVar6,*param_2));
    }
  }
  return 0;
}

