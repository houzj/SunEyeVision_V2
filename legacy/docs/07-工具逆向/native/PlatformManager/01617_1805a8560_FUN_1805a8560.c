
undefined8 FUN_1805a8560(longlong param_1,undefined4 param_2,undefined8 param_3)

{
  char cVar1;
  undefined8 uVar2;
  
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar2 = FUN_18057a310();
    FUN_18057a4b0(uVar2,2,&UNK_1807ce068,&UNK_1807ce040,0x16e,param_2);
  }
  *(undefined4 *)(param_1 + 0x78) = param_2;
  *(undefined8 *)(param_1 + 0x110) = param_3;
  if (*(longlong *)(param_1 + 0x60) != 0) {
    SetEvent();
  }
  return 0;
}

