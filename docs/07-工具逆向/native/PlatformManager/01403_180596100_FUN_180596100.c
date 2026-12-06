
void FUN_180596100(longlong param_1,undefined4 param_2)

{
  undefined8 uVar1;
  char cVar2;
  
  cVar2 = FUN_18057a5b0(2);
  if (cVar2 != '\0') {
    uVar1 = FUN_18057a310();
    FUN_18057a4b0(uVar1,2,&UNK_1807cc348,&UNK_1807cc368,0x268);
  }
  if (*(longlong *)(param_1 + 0x130) != 0) {
    SetEvent();
  }
  *(undefined4 *)(param_1 + 0x138) = param_2;
  return;
}

