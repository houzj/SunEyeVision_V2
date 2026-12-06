
undefined8 FUN_1805974e0(longlong *param_1)

{
  char cVar1;
  undefined8 uVar2;
  undefined8 in_stack_ffffffffffffffe8;
  undefined4 uVar3;
  
  uVar3 = (undefined4)((ulonglong)in_stack_ffffffffffffffe8 >> 0x20);
  if (param_1 != (longlong *)0x0) {
    if ((*param_1 != 0) && (param_1[2] != 0)) {
      uVar2 = FUN_18059eb60();
      return uVar2;
    }
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar2 = FUN_18057a310();
      FUN_18057a4b0(uVar2,4,&UNK_1807cc578,&UNK_1807cc5a0,CONCAT44(uVar3,0x20));
    }
  }
  return 0xe0000001;
}

