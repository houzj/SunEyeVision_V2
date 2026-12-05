
int FUN_1805d78e0(undefined8 param_1,undefined8 param_2,longlong param_3,undefined8 param_4,
                 longlong param_5)

{
  char cVar1;
  undefined4 uVar2;
  undefined4 uVar3;
  int iVar4;
  undefined8 uVar5;
  
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar5 = FUN_18057a310();
    FUN_18057a4b0(uVar5,2,&UNK_1807d60b8,&UNK_1807d5f80,0x5c5);
  }
  if ((param_3 != 0) && (param_5 != 0)) {
    uVar2 = atoi(param_3);
    uVar3 = atoi(param_5);
    iVar4 = FUN_1805dfb50(param_1,uVar2,uVar3);
    if (iVar4 != 0) {
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        uVar5 = FUN_18057a310();
        FUN_18057a4b0(uVar5,4,&UNK_1807d6058,&UNK_1807d5f80,0x5d5,uVar2,uVar3,iVar4);
      }
    }
    FUN_1805d76b0(param_1,uVar2,uVar3);
    cVar1 = FUN_18057a5b0(2);
    if (cVar1 != '\0') {
      uVar5 = FUN_18057a310();
      FUN_18057a4b0(uVar5,2,&UNK_1807d6038,&UNK_1807d5f80,0x5da);
    }
    return iVar4;
  }
  cVar1 = FUN_18057a5b0(4);
  if (cVar1 != '\0') {
    uVar5 = FUN_18057a310();
    FUN_18057a4b0(uVar5,4,&UNK_1807d6090,&UNK_1807d5f80,0x5ca);
  }
  return -0x1fffffff;
}

