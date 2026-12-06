
undefined4 FUN_1805fe7c0(longlong param_1)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined8 auStackX_8 [4];
  undefined8 in_stack_ffffffffffffffe8;
  undefined4 uVar4;
  
  uVar2 = (undefined4)((ulonglong)in_stack_ffffffffffffffe8 >> 0x20);
  cVar1 = FUN_18057a5b0();
  if (cVar1 != '\0') {
    uVar3 = FUN_18057a310();
    FUN_18057a4b0(uVar3,2,&UNK_1807dd4d8,&UNK_1807dd4f8,CONCAT44(uVar2,0x33a));
  }
  uVar4 = 0;
  auStackX_8[0] = 0;
  *(undefined1 *)(param_1 + 0x7f950) = 0;
  uVar2 = FUN_180600c50(param_1,0xfa4,0,0,0,auStackX_8);
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_18057a310();
    FUN_18057a4b0(uVar3,2,&UNK_1807dd590,&UNK_1807dd4f8,CONCAT44(uVar4,0x362));
  }
  return uVar2;
}

