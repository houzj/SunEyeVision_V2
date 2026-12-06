
int FUN_1805909a0(undefined8 param_1,longlong param_2)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  
  if (param_2 == 0) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18057a310();
      FUN_18057a4b0(uVar3,4,&UNK_1807cb310,&UNK_1807cb328,0xec);
    }
    return -0x1fffffff;
  }
  FUN_180740a00(param_2);
  iVar2 = FUN_180590af0();
  if (iVar2 != 0) {
    cVar1 = FUN_18057a5b0(3);
    if (cVar1 != '\0') {
      uVar3 = FUN_18057a310();
      FUN_18057a4b0(uVar3,3,&UNK_1807cb378,&UNK_1807cb328,0xf3);
    }
    return iVar2;
  }
  return 0;
}

