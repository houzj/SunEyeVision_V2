
int FUN_1805d74f0(undefined8 param_1,longlong param_2,longlong param_3,longlong param_4,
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
    FUN_18057a4b0(uVar5,2,&UNK_1807d5f60,&UNK_1807d5e08,0x58a);
  }
  if ((((param_4 == 0) || (param_2 == 0)) || (param_3 == 0)) || (param_5 == 0)) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar5 = FUN_18057a310();
      FUN_18057a4b0(uVar5,4,&UNK_1807d5f38,&UNK_1807d5e08,0x58e);
    }
    iVar4 = -0x1fffffff;
  }
  else {
    uVar2 = atoi(param_3);
    uVar3 = atoi(param_5);
    iVar4 = FUN_1805df940(param_1,uVar2,uVar3);
    if (iVar4 == 0) {
      iVar4 = FUN_1805d72a0(param_1,uVar2,uVar3);
      if (iVar4 == 0) {
        cVar1 = FUN_18057a5b0(2);
        if (cVar1 != '\0') {
          uVar5 = FUN_18057a310();
          FUN_18057a4b0(uVar5,2,&UNK_1807d6018,&UNK_1807d5e08,0x5a4);
        }
        iVar4 = 0;
      }
      else {
        cVar1 = FUN_18057a5b0(4);
        if (cVar1 != '\0') {
          uVar5 = FUN_18057a310();
          FUN_18057a4b0(uVar5,4,&UNK_1807d5ec8,&UNK_1807d5e08,0x5a0);
        }
      }
    }
    else {
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        uVar5 = FUN_18057a310();
        FUN_18057a4b0(uVar5,4,&UNK_1807d5ef8,&UNK_1807d5e08,0x599,iVar4);
      }
    }
  }
  return iVar4;
}

