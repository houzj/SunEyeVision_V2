
undefined8 FUN_1806a6390(undefined8 param_1,char param_2)

{
  char cVar1;
  undefined8 uVar2;
  
  if (param_2 == '\0') {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar2 = FUN_18057a310();
      FUN_18057a4b0(uVar2,4,&UNK_1807eb580,&UNK_1807ebd78,0x3f);
    }
    return 0xe0000718;
  }
  return 0;
}

