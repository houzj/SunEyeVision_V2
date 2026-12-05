
undefined8 FUN_1805a64f0(longlong param_1)

{
  char cVar1;
  undefined8 uVar2;
  
  if (*(int *)(param_1 + 0xe8) == 1) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar2 = FUN_18057a310();
      FUN_18057a4b0(uVar2,4,&UNK_1807cdaa0,&UNK_1807cda78,0xc5);
    }
    return 0xe0000007;
  }
  return 0;
}

