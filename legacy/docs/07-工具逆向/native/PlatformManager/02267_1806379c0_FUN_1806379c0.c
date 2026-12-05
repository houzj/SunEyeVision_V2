
int FUN_1806379c0(undefined8 param_1,longlong param_2,int param_3,longlong param_4,longlong param_5,
                 longlong *param_6)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  longlong lVar4;
  
  if (((param_2 != 0) && (3 < param_3)) && (param_4 != 0)) {
    cVar1 = FUN_18057a5b0(0);
    if (cVar1 != '\0') {
      uVar3 = FUN_18057a310();
      FUN_18057a4b0(uVar3,0,&UNK_1807e3530,&UNK_1807e3560,0x1e8e);
    }
    FUN_1806b0d40();
    iVar2 = FUN_1806b4990();
    if (iVar2 == 0) {
      _snprintf(param_4,param_5 + -1,&UNK_1807d7774);
    }
    else {
      _snprintf(param_4,param_5 + -1,&UNK_1807d7c04,iVar2);
    }
    lVar4 = -1;
    do {
      lVar4 = lVar4 + 1;
    } while (*(char *)(param_4 + lVar4) != '\0');
    *param_6 = lVar4;
    cVar1 = FUN_18057a5b0(0);
    if (cVar1 != '\0') {
      uVar3 = FUN_18057a310();
      FUN_18057a4b0(uVar3,0,&UNK_1807e3638,&UNK_1807e3560,0x1e93);
    }
    return iVar2;
  }
  cVar1 = FUN_18057a5b0(4);
  if (cVar1 != '\0') {
    uVar3 = FUN_18057a310();
    FUN_18057a4b0(uVar3,4,&UNK_1807cc748,&UNK_1807e3560,0x1e8d,&UNK_1807e3248);
  }
  return -0x1fffffff;
}

