
undefined4 FUN_1805a8830(longlong param_1,undefined4 param_2)

{
  char cVar1;
  int iVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  
  if (*(longlong *)(param_1 + 0x70) != 0) {
    iVar2 = WaitForSingleObject();
    if (iVar2 == 0) {
      return *(undefined4 *)(param_1 + 0x80);
    }
  }
  cVar1 = FUN_18057a5b0(4);
  if (cVar1 != '\0') {
    uVar3 = GetLastError();
    uVar4 = FUN_18057a310();
    FUN_18057a4b0(uVar4,4,&UNK_1807ce428,&UNK_1807ce310,0x1d7,param_2,uVar3);
  }
  return 0xe0000009;
}

