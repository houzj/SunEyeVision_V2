
undefined4 FUN_1805fe4b0(undefined8 param_1)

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
    FUN_18057a4b0(uVar3,2,&UNK_1807dd478,&UNK_1807dd4b0,CONCAT44(uVar2,0x2c0));
  }
  uVar4 = 0;
  auStackX_10[0] = 0;
  uVar2 = FUN_180600c50(param_1,0xfad,0,0,0,auStackX_10);
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_18057a310();
    FUN_18057a4b0(uVar3,2,&UNK_1807dd448,&UNK_1807dd4b0,CONCAT44(uVar4,0x2e7));
  }
  return uVar2;
}

