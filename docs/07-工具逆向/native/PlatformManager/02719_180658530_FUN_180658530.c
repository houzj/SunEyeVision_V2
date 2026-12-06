
undefined8 FUN_180658530(longlong param_1,int param_2)

{
  char cVar1;
  undefined8 uVar2;
  
  if (param_2 < 0) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar2 = FUN_18057a310();
      FUN_18057a4b0(uVar2,4,&UNK_1807e58e8,&UNK_1807e58d0,0x30,param_2);
      return 0;
    }
  }
  else {
    *(int *)(param_1 + 0x50) = param_2;
  }
  return 0;
}

