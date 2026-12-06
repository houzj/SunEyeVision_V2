
undefined4 FUN_180596170(longlong param_1,undefined4 param_2)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  
  if (*(longlong *)(param_1 + 0x130) != 0) {
    iVar2 = WaitForSingleObject();
    if (iVar2 == 0) {
      return *(undefined4 *)(param_1 + 0x138);
    }
  }
  cVar1 = FUN_18057a5b0(4);
  if (cVar1 != '\0') {
    uVar3 = FUN_18057a310();
    FUN_18057a4b0(uVar3,4,&UNK_1807cc390,&UNK_1807cc3b0,0x271,param_2);
  }
  return 0xe0000009;
}

