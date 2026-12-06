
undefined8 FUN_1805a87b0(longlong param_1,undefined4 param_2)

{
  char cVar1;
  undefined8 uVar2;
  
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar2 = FUN_18057a310();
    FUN_18057a4b0(uVar2,2,&UNK_1807ce340,&UNK_1807ce260,0x1be,param_2);
  }
  *(undefined4 *)(param_1 + 0x80) = param_2;
  if (*(longlong *)(param_1 + 0x70) != 0) {
    SetEvent();
  }
  *(undefined1 *)(param_1 + 0xf8) = 1;
  return 0;
}

