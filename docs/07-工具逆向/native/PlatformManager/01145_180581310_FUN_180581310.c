
undefined4 FUN_180581310(undefined8 param_1,undefined4 *param_2)

{
  undefined8 uVar1;
  char cVar2;
  int iVar3;
  
  iVar3 = GetLastError();
  cVar2 = FUN_18057a5b0(4);
  if (cVar2 != '\0') {
    uVar1 = FUN_18057a310();
    FUN_18057a4b0(uVar1,4,&UNK_1807c9f50,&UNK_1807c9f30,0xefa,iVar3);
  }
  if (iVar3 == 0x70) {
    cVar2 = FUN_18057a5b0(2);
    if (cVar2 != '\0') {
      uVar1 = FUN_18057a310();
      FUN_18057a4b0(uVar1,2,&UNK_1807c9f68,&UNK_1807c9f30,0xefd);
    }
    *param_2 = 0xe000020c;
    return 1;
  }
  if (iVar3 == 0x20) {
    cVar2 = FUN_18057a5b0(2);
    if (cVar2 != '\0') {
      uVar1 = FUN_18057a310();
      FUN_18057a4b0(uVar1,2,&UNK_1807c9f90,&UNK_1807c9f30,0xf03);
    }
    *param_2 = 0xe000020a;
    return 1;
  }
  return 0;
}

