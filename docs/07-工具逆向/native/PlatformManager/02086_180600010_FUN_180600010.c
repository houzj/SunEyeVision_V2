
void FUN_180600010(undefined8 param_1)

{
  char cVar1;
  undefined8 uVar2;
  undefined8 auStackX_10 [3];
  undefined8 in_stack_ffffffffffffffe8;
  undefined4 uVar3;
  
  uVar3 = (undefined4)((ulonglong)in_stack_ffffffffffffffe8 >> 0x20);
  cVar1 = FUN_18057a5b0();
  if (cVar1 != '\0') {
    uVar2 = FUN_18057a310();
    FUN_18057a4b0(uVar2,1,&UNK_1807dd840,&UNK_1807dd870,CONCAT44(uVar3,0x55f));
  }
  uVar3 = 0;
  auStackX_10[0] = 0;
  FUN_180600c50(param_1,0xfa7,0,0,0,auStackX_10);
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar2 = FUN_18057a310();
    FUN_18057a4b0(uVar2,2,&UNK_1807dd810,&UNK_1807dd870,CONCAT44(uVar3,0x58a));
  }
  return;
}

