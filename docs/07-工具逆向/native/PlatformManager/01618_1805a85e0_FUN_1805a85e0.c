
undefined8 FUN_1805a85e0(longlong param_1,int param_2)

{
  char cVar1;
  undefined8 uVar2;
  
  if (param_2 == 0) {
    cVar1 = FUN_18057a5b0(2);
    if (cVar1 != '\0') {
      uVar2 = FUN_18057a310();
      FUN_18057a4b0(uVar2,2,&UNK_1807ce200,&UNK_1807ce1d8,0x197);
    }
  }
  else {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar2 = FUN_18057a310();
      FUN_18057a4b0(uVar2,4,&UNK_1807ce188,&UNK_1807ce1d8,0x19b,param_2);
    }
  }
  *(int *)(param_1 + 0x7c) = param_2;
  if (*(longlong *)(param_1 + 0x68) != 0) {
    SetEvent();
  }
  return 0;
}

