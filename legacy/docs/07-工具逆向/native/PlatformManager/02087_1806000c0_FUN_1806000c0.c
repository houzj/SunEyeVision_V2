
undefined4 FUN_1806000c0(undefined8 param_1)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined8 auStackX_10 [3];
  undefined8 in_stack_ffffffffffffffe8;
  undefined4 uVar4;
  
  uVar2 = (undefined4)((ulonglong)in_stack_ffffffffffffffe8 >> 0x20);
  cVar1 = FUN_18057a5b0();
  if (cVar1 != '\0') {
    uVar3 = FUN_18057a310();
    FUN_18057a4b0(uVar3,2,&UNK_1807dd8c0,&UNK_1807dd7e8,CONCAT44(uVar2,0x591));
  }
  uVar4 = 0;
  auStackX_10[0] = 0;
  uVar2 = FUN_180600c50(param_1,0xfae,0,0,0,auStackX_10);
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_18057a310();
    FUN_18057a4b0(uVar3,2,&UNK_1807dd890,&UNK_1807dd7e8,CONCAT44(uVar4,0x5b7));
  }
  return uVar2;
}

